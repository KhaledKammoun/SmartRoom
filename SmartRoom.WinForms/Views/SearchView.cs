using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmartRoom.Domain.Entities;
using SmartRoom.Domain.Enums;
using SmartRoom.Services;
using SmartRoom.Services.Models;
using SmartRoom.WinForms.UI;

namespace SmartRoom.WinForms.Views
{
    public partial class SearchView : UserControl
    {
        private readonly ReservationService _reservationService;
        private readonly EquipmentService _equipmentService;
        private readonly TeacherService _teacherService;
        private readonly List<Teacher> _teachers;
        private ReservationRequest _lastSearchRequest;
        private bool _roundingTime;
        private bool _bindingGrid;

        public SearchView()
        {
            InitializeComponent();

            _reservationService = new ReservationService();
            _equipmentService = new EquipmentService();
            _teacherService = new TeacherService();
            _teachers = _teacherService.GetAll()
                .OrderBy(teacher => teacher.LastName)
                .ThenBy(teacher => teacher.FirstName)
                .ToList();

            Theme.StyleGrid(dataGridViewRooms);
            Theme.StylePrimaryButton(buttonSearch);
            Theme.StylePrimaryButton(buttonReserve);
            buttonReserve.Enabled = false;

            SetDefaultSearchSlot();
            LoadEquipmentOptions();

            dateTimePickerStart.ValueChanged += timePicker_ValueChanged;
            dateTimePickerEnd.ValueChanged += timePicker_ValueChanged;
            dateTimePickerDate.ValueChanged += searchCriteriaChanged;
            dateTimePickerStart.ValueChanged += searchCriteriaChanged;
            dateTimePickerEnd.ValueChanged += searchCriteriaChanged;
            numericUpDownStudents.ValueChanged += searchCriteriaChanged;
            checkedListBoxEquipments.ItemCheck += checkedListBoxEquipments_ItemCheck;
            dataGridViewRooms.SelectionChanged += dataGridViewRooms_SelectionChanged;
            buttonSearch.Click += buttonSearch_Click;
            buttonReserve.Click += buttonReserve_Click;
        }

        public event Action<ReservationRequest> ReservationRequested;

        private void LoadEquipmentOptions()
        {
            List<Equipment> equipments = _equipmentService.GetAll()
                .OrderBy(equipment => equipment.Name)
                .ToList();
            foreach (Equipment equipment in equipments)
            {
                checkedListBoxEquipments.Items.Add(
                    new EquipmentOption(equipment.EquipmentId, equipment.Name),
                    false);
            }
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            TimeSpan start = dateTimePickerStart.Value.TimeOfDay;
            TimeSpan end = dateTimePickerEnd.Value.TimeOfDay;
            DateTime date = dateTimePickerDate.Value.Date;
            _lastSearchRequest = null;
            dataGridViewRooms.DataSource = new List<RoomSearchRow>();
            buttonReserve.Enabled = false;
            labelResults.Text = "Recherche des salles disponibles...";

            if (date < DateTime.Today)
            {
                Dialogs.Error("La date de recherche ne peut pas être dans le passé.");
                dateTimePickerDate.Focus();
                return;
            }

            if (end <= start)
            {
                Dialogs.Error("L'heure de fin doit être postérieure à l'heure de début.");
                dateTimePickerEnd.Focus();
                return;
            }

            if (start < TimeSpan.FromHours(8) || end > TimeSpan.FromHours(18))
            {
                Dialogs.Error("La recherche doit se situer entre 08:00 et 18:00.");
                return;
            }

            if (date == DateTime.Today && start <= DateTime.Now.TimeOfDay)
            {
                Dialogs.Error("Pour aujourd'hui, l'heure de début doit être ultérieure à l'heure actuelle.");
                dateTimePickerStart.Focus();
                return;
            }

            try
            {
                ReservationRequest searchRequest = BuildSearchRequest();
                List<Room> availableRooms = _reservationService.SearchAvailableRooms(
                    date,
                    start,
                    end,
                    Decimal.ToInt32(numericUpDownStudents.Value),
                    GetSelectedEquipmentIds());
                _bindingGrid = true;
                dataGridViewRooms.DataSource = availableRooms
                    .Select(CreateGridRow)
                    .ToList();
                dataGridViewRooms.ClearSelection();
                _bindingGrid = false;
                _lastSearchRequest = searchRequest;
                labelResults.Text = availableRooms.Count == 0
                    ? "Aucune salle disponible pour ces critères."
                    : string.Format("Salles disponibles : {0}", availableRooms.Count);
            }
            catch (Exception exception)
            {
                _bindingGrid = false;
                Dialogs.ShowBusinessError(exception);
            }
        }

        private static RoomSearchRow CreateGridRow(Room room)
        {
            return new RoomSearchRow
            {
                RoomId = room.RoomId,
                Name = room.Name,
                Building = room.Building,
                Capacity = room.Capacity,
                Type = room.TypeLabel,
                EquipmentNames = string.Join(
                    ", ",
                    room.Equipments.Select(equipment => equipment.Name).OrderBy(name => name))
            };
        }

        private void dataGridViewRooms_SelectionChanged(object sender, EventArgs e)
        {
            buttonReserve.Enabled = !_bindingGrid && dataGridViewRooms.SelectedRows.Count > 0;
        }

        private void searchCriteriaChanged(object sender, EventArgs e)
        {
            if (_lastSearchRequest != null)
            {
                buttonReserve.Enabled = false;
                labelResults.Text = "Les critères ont changé. Relancez la recherche.";
            }
        }

        private void checkedListBoxEquipments_ItemCheck(
            object sender,
            ItemCheckEventArgs e)
        {
            if (_lastSearchRequest != null)
            {
                buttonReserve.Enabled = false;
                labelResults.Text = "Les critères ont changé. Relancez la recherche.";
            }
        }

        private void buttonReserve_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.SelectedRows.Count == 0)
            {
                Dialogs.Error("Sélectionnez une salle dans la liste.");
                return;
            }

            RoomSearchRow selectedRow =
                dataGridViewRooms.SelectedRows[0].DataBoundItem as RoomSearchRow;
            if (selectedRow == null)
            {
                return;
            }

            if (!SearchCriteriaUnchanged())
            {
                Dialogs.Error("Les critères ont changé. Relancez la recherche avant de réserver.");
                buttonReserve.Enabled = false;
                return;
            }

            int teacherId = Session.IsTeacher
                ? Session.CurrentUser.UserId
                : (_teachers.Count == 0 ? 0 : _teachers[0].UserId);
            ReservationRequest request = new ReservationRequest
            {
                Date = dateTimePickerDate.Value.Date,
                StartTime = dateTimePickerStart.Value.TimeOfDay,
                EndTime = dateTimePickerEnd.Value.TimeOfDay,
                RoomId = selectedRow.RoomId,
                TeacherId = teacherId,
                NumberOfStudents = Decimal.ToInt32(numericUpDownStudents.Value),
                Purpose = ReservationPurpose.Lecture,
                EquipmentIds = GetSelectedEquipmentIds()
            };

            Action<ReservationRequest> handler = ReservationRequested;
            if (handler == null)
            {
                Dialogs.Error("La navigation vers le formulaire de réservation n'est pas disponible.");
                return;
            }

            handler(request);
        }

        private ReservationRequest BuildSearchRequest()
        {
            return new ReservationRequest
            {
                Date = dateTimePickerDate.Value.Date,
                StartTime = dateTimePickerStart.Value.TimeOfDay,
                EndTime = dateTimePickerEnd.Value.TimeOfDay,
                NumberOfStudents = Decimal.ToInt32(numericUpDownStudents.Value),
                EquipmentIds = GetSelectedEquipmentIds()
            };
        }

        private bool SearchCriteriaUnchanged()
        {
            if (_lastSearchRequest == null)
            {
                return false;
            }

            List<int> currentEquipmentIds = GetSelectedEquipmentIds().OrderBy(id => id).ToList();
            List<int> searchedEquipmentIds = _lastSearchRequest.EquipmentIds
                .OrderBy(id => id)
                .ToList();
            return dateTimePickerDate.Value.Date == _lastSearchRequest.Date.Date
                && dateTimePickerStart.Value.TimeOfDay == _lastSearchRequest.StartTime
                && dateTimePickerEnd.Value.TimeOfDay == _lastSearchRequest.EndTime
                && Decimal.ToInt32(numericUpDownStudents.Value) == _lastSearchRequest.NumberOfStudents
                && currentEquipmentIds.SequenceEqual(searchedEquipmentIds);
        }

        private void timePicker_ValueChanged(object sender, EventArgs e)
        {
            if (_roundingTime)
            {
                return;
            }

            DateTimePicker picker = (DateTimePicker)sender;
            DateTime roundedValue = TimePickerHelper.RoundToQuarterHour(picker.Value);
            if (picker.Value != roundedValue)
            {
                _roundingTime = true;
                picker.Value = roundedValue;
                _roundingTime = false;
            }
        }

        private void SetDefaultSearchSlot()
        {
            TimePickerHelper.SetDefaultSlot(
                dateTimePickerDate,
                dateTimePickerStart,
                dateTimePickerEnd,
                TimeSpan.FromHours(1));
        }

        private List<int> GetSelectedEquipmentIds()
        {
            List<int> equipmentIds = new List<int>();
            foreach (object checkedItem in checkedListBoxEquipments.CheckedItems)
            {
                EquipmentOption option = checkedItem as EquipmentOption;
                if (option != null)
                {
                    equipmentIds.Add(option.EquipmentId);
                }
            }

            return equipmentIds;
        }

        private sealed class EquipmentOption
        {
            public EquipmentOption(int equipmentId, string name)
            {
                EquipmentId = equipmentId;
                Name = name;
            }

            public int EquipmentId { get; private set; }

            public string Name { get; private set; }

            public override string ToString()
            {
                return Name;
            }
        }

        private sealed class RoomSearchRow
        {
            public int RoomId { get; set; }

            public string Name { get; set; }

            public string Building { get; set; }

            public int Capacity { get; set; }

            public string Type { get; set; }

            public string EquipmentNames { get; set; }
        }
    }
}
