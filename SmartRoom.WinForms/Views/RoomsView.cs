using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmartRoom.Domain.Entities;
using SmartRoom.Services;
using SmartRoom.WinForms.UI;

namespace SmartRoom.WinForms.Views
{
    public partial class RoomsView : UserControl
    {
        private readonly RoomService _roomService;
        private readonly EquipmentService _equipmentService;
        private List<Room> _rooms;
        private int? _selectedRoomId;
        private bool? _selectedRoomIsLecture;
        private bool _selectedRoomIsActive;
        private bool _bindingGrid;

        public RoomsView()
        {
            InitializeComponent();

            _roomService = new RoomService();
            _equipmentService = new EquipmentService();
            _rooms = new List<Room>();

            Theme.StyleGrid(dataGridViewRooms);
            Theme.StylePrimaryButton(buttonNew);
            Theme.StylePrimaryButton(buttonSave);
            Theme.StyleDangerButton(buttonDelete);
            Theme.StylePrimaryButton(buttonCancel);
            Theme.StylePrimaryButton(buttonActivate);
            Theme.StyleDangerButton(buttonDeactivate);

            comboBoxType.SelectedIndexChanged += comboBoxType_SelectedIndexChanged;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            dataGridViewRooms.SelectionChanged += dataGridViewRooms_SelectionChanged;
            dataGridViewRooms.CellFormatting += dataGridViewRooms_CellFormatting;
            buttonNew.Click += buttonNew_Click;
            buttonSave.Click += buttonSave_Click;
            buttonDelete.Click += buttonDelete_Click;
            buttonCancel.Click += buttonCancel_Click;
            buttonActivate.Click += buttonActivate_Click;
            buttonDeactivate.Click += buttonDeactivate_Click;

            RefreshData();
        }

        public void RefreshData()
        {
            LoadEquipmentOptions();
            _rooms = _roomService.GetAll().ToList();
            ApplySearch();
            ResetEditor();
        }

        private void LoadEquipmentOptions()
        {
            List<Equipment> equipments = _equipmentService.GetAll()
                .OrderBy(equipment => equipment.Name)
                .ToList();

            checkedListBoxEquipments.Items.Clear();
            foreach (Equipment equipment in equipments)
            {
                checkedListBoxEquipments.Items.Add(
                    new EquipmentOption(equipment.EquipmentId, equipment.Name),
                    false);
            }
        }

        private void ApplySearch()
        {
            string search = textBoxSearch.Text.Trim();
            IEnumerable<Room> filteredRooms = _rooms;
            if (search.Length > 0)
            {
                filteredRooms = filteredRooms.Where(room =>
                    room.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                    || (room.Building != null
                        && room.Building.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                    || room.TypeLabel.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            _bindingGrid = true;
            dataGridViewRooms.DataSource = filteredRooms
                .Select(CreateGridRow)
                .ToList();
            dataGridViewRooms.ClearSelection();
            _bindingGrid = false;
        }

        private static RoomGridRow CreateGridRow(Room room)
        {
            return new RoomGridRow
            {
                RoomId = room.RoomId,
                Name = room.Name,
                Type = room.TypeLabel,
                Building = room.Building,
                Capacity = room.Capacity,
                EquipmentNames = string.Join(
                    ", ",
                    room.Equipments.Select(equipment => equipment.Name).OrderBy(name => name)),
                ActiveLabel = room.IsActive ? "Oui" : "Non",
                IsActive = room.IsActive
            };
        }

        private void comboBoxType_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isLectureRoom = comboBoxType.SelectedIndex == 0;
            checkBoxAmphitheatre.Visible = isLectureRoom;
            labelComputers.Visible = !isLectureRoom;
            numericUpDownComputers.Visible = !isLectureRoom;
            labelSpecialty.Visible = !isLectureRoom;
            textBoxSpecialty.Visible = !isLectureRoom;
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void dataGridViewRooms_SelectionChanged(object sender, EventArgs e)
        {
            if (_bindingGrid || dataGridViewRooms.SelectedRows.Count == 0)
            {
                return;
            }

            RoomGridRow row = dataGridViewRooms.SelectedRows[0].DataBoundItem as RoomGridRow;
            if (row == null)
            {
                return;
            }

            Room room = _rooms.FirstOrDefault(candidate => candidate.RoomId == row.RoomId);
            if (room != null)
            {
                ShowRoom(room);
            }
        }

        private void dataGridViewRooms_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridViewRooms.Rows.Count)
            {
                return;
            }

            RoomGridRow row = dataGridViewRooms.Rows[e.RowIndex].DataBoundItem as RoomGridRow;
            if (row != null && !row.IsActive)
            {
                e.CellStyle.ForeColor = Color.Gray;
                e.CellStyle.BackColor = Color.FromArgb(235, 235, 235);
            }
        }

        private void ShowRoom(Room room)
        {
            _selectedRoomId = room.RoomId;
            _selectedRoomIsLecture = room is LectureRoom;
            _selectedRoomIsActive = room.IsActive;
            textBoxName.Text = room.Name;
            textBoxBuilding.Text = room.Building;
            numericUpDownCapacity.Value = room.Capacity;
            comboBoxType.SelectedIndex = room is LectureRoom ? 0 : 1;
            comboBoxType.Enabled = false;
            labelTypeHint.Visible = true;

            LectureRoom lectureRoom = room as LectureRoom;
            checkBoxAmphitheatre.Checked = lectureRoom != null && lectureRoom.IsAmphitheatre;

            Laboratory laboratory = room as Laboratory;
            if (laboratory != null)
            {
                numericUpDownComputers.Value = laboratory.NbComputers;
                textBoxSpecialty.Text = laboratory.Specialty;
            }
            else
            {
                numericUpDownComputers.Value = numericUpDownComputers.Minimum;
                textBoxSpecialty.Clear();
            }

            HashSet<int> roomEquipmentIds = new HashSet<int>(
                room.Equipments.Select(equipment => equipment.EquipmentId));
            for (int index = 0; index < checkedListBoxEquipments.Items.Count; index++)
            {
                EquipmentOption option = checkedListBoxEquipments.Items[index] as EquipmentOption;
                checkedListBoxEquipments.SetItemChecked(
                    index,
                    option != null && roomEquipmentIds.Contains(option.EquipmentId));
            }

            buttonDelete.Enabled = true;
            buttonActivate.Enabled = !room.IsActive;
            buttonDeactivate.Enabled = room.IsActive;
        }

        private void buttonNew_Click(object sender, EventArgs e)
        {
            dataGridViewRooms.ClearSelection();
            ResetEditor();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                Dialogs.Error("Le nom de la salle est obligatoire.");
                textBoxName.Focus();
                return;
            }

            bool isLectureRoom = comboBoxType.SelectedIndex == 0;
            if (comboBoxType.SelectedIndex < 0)
            {
                Dialogs.Error("Sélectionnez le type de salle.");
                comboBoxType.Focus();
                return;
            }

            try
            {
                if (_selectedRoomId.HasValue)
                {
                    if (_selectedRoomIsLecture != isLectureRoom)
                    {
                        Dialogs.Error("Le type d'une salle existante ne peut pas être modifié.");
                        return;
                    }

                    if (isLectureRoom)
                    {
                        _roomService.UpdateLectureRoom(
                            _selectedRoomId.Value,
                            textBoxName.Text.Trim(),
                            textBoxBuilding.Text.Trim(),
                            Decimal.ToInt32(numericUpDownCapacity.Value),
                            _selectedRoomIsActive,
                            checkBoxAmphitheatre.Checked);
                    }
                    else
                    {
                        _roomService.UpdateLaboratory(
                            _selectedRoomId.Value,
                            textBoxName.Text.Trim(),
                            textBoxBuilding.Text.Trim(),
                            Decimal.ToInt32(numericUpDownCapacity.Value),
                            _selectedRoomIsActive,
                            Decimal.ToInt32(numericUpDownComputers.Value),
                            textBoxSpecialty.Text.Trim());
                    }

                    _roomService.SetEquipments(
                        _selectedRoomId.Value,
                        GetSelectedEquipmentIds());
                }
                else
                {
                    int newRoomId;
                    if (isLectureRoom)
                    {
                        newRoomId = _roomService.AddLectureRoom(
                            textBoxName.Text.Trim(),
                            textBoxBuilding.Text.Trim(),
                            Decimal.ToInt32(numericUpDownCapacity.Value),
                            true,
                            checkBoxAmphitheatre.Checked);
                    }
                    else
                    {
                        newRoomId = _roomService.AddLaboratory(
                            textBoxName.Text.Trim(),
                            textBoxBuilding.Text.Trim(),
                            Decimal.ToInt32(numericUpDownCapacity.Value),
                            true,
                            Decimal.ToInt32(numericUpDownComputers.Value),
                            textBoxSpecialty.Text.Trim());
                    }

                    _roomService.SetEquipments(newRoomId, GetSelectedEquipmentIds());
                }

                RefreshData();
            }
            catch (BusinessException exception)
            {
                Dialogs.ShowBusinessError(exception);
            }
            catch (Exception exception)
            {
                Dialogs.ShowBusinessError(exception);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (!_selectedRoomId.HasValue)
            {
                return;
            }

            if (!Dialogs.Confirm("Voulez-vous vraiment supprimer cette salle ?"))
            {
                return;
            }

            try
            {
                _roomService.Delete(_selectedRoomId.Value);
                RefreshData();
            }
            catch (BusinessException exception)
            {
                Dialogs.ShowBusinessError(exception);
            }
            catch (Exception exception)
            {
                Dialogs.ShowBusinessError(exception);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            ResetEditor();
            dataGridViewRooms.ClearSelection();
        }

        private void buttonActivate_Click(object sender, EventArgs e)
        {
            ChangeRoomActivation(true);
        }

        private void buttonDeactivate_Click(object sender, EventArgs e)
        {
            ChangeRoomActivation(false);
        }

        private void ChangeRoomActivation(bool isActive)
        {
            if (!_selectedRoomId.HasValue)
            {
                return;
            }

            try
            {
                if (isActive)
                {
                    _roomService.Activate(_selectedRoomId.Value);
                }
                else
                {
                    _roomService.Deactivate(_selectedRoomId.Value);
                }

                RefreshData();
            }
            catch (BusinessException exception)
            {
                Dialogs.ShowBusinessError(exception);
            }
            catch (Exception exception)
            {
                Dialogs.ShowBusinessError(exception);
            }
        }

        private List<int> GetSelectedEquipmentIds()
        {
            List<int> ids = new List<int>();
            foreach (object checkedItem in checkedListBoxEquipments.CheckedItems)
            {
                EquipmentOption option = checkedItem as EquipmentOption;
                if (option != null)
                {
                    ids.Add(option.EquipmentId);
                }
            }

            return ids;
        }

        private void ResetEditor()
        {
            _selectedRoomId = null;
            _selectedRoomIsLecture = null;
            _selectedRoomIsActive = true;
            textBoxName.Clear();
            textBoxBuilding.Clear();
            textBoxSpecialty.Clear();
            numericUpDownCapacity.Value = 40;
            numericUpDownComputers.Value = 0;
            checkBoxAmphitheatre.Checked = false;
            comboBoxType.Enabled = true;
            comboBoxType.SelectedIndex = 0;
            labelTypeHint.Visible = false;
            buttonDelete.Enabled = false;
            buttonActivate.Enabled = false;
            buttonDeactivate.Enabled = false;

            for (int index = 0; index < checkedListBoxEquipments.Items.Count; index++)
            {
                checkedListBoxEquipments.SetItemChecked(index, false);
            }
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

        private sealed class RoomGridRow
        {
            public int RoomId { get; set; }

            public string Name { get; set; }

            public string Type { get; set; }

            public string Building { get; set; }

            public int Capacity { get; set; }

            public string EquipmentNames { get; set; }

            public string ActiveLabel { get; set; }

            public bool IsActive { get; set; }
        }
    }
}
