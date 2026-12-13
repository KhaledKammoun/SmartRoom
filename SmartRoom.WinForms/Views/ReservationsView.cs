using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmartRoom.Domain.Entities;
using SmartRoom.Domain.Enums;
using SmartRoom.Domain.Extensions;
using SmartRoom.Services;
using SmartRoom.Services.Models;
using SmartRoom.WinForms.UI;

namespace SmartRoom.WinForms.Views
{
    public partial class ReservationsView : UserControl
    {
        private static readonly Font CancelledRowFont = new Font(Theme.DefaultFont, FontStyle.Italic);
        private static readonly Font TodayRowFont = new Font(Theme.DefaultFont, FontStyle.Bold);
        private static readonly Font CancelledTodayRowFont =
            new Font(Theme.DefaultFont, FontStyle.Bold | FontStyle.Italic);

        private readonly ReservationService _reservationService;
        private readonly RoomService _roomService;
        private readonly TeacherService _teacherService;
        private readonly StudentGroupService _groupService;
        private readonly EquipmentService _equipmentService;
        private List<Reservation> _reservations;
        private List<Room> _rooms;
        private List<Teacher> _teachers;
        private List<StudentGroup> _groups;
        private List<Equipment> _equipments;
        private int? _selectedReservationId;
        private bool _bindingGrid;
        private bool _roundingTime;
        private bool _loadingFilters;

        public ReservationsView()
        {
            InitializeComponent();

            _reservationService = new ReservationService();
            _roomService = new RoomService();
            _teacherService = new TeacherService();
            _groupService = new StudentGroupService();
            _equipmentService = new EquipmentService();
            _reservations = new List<Reservation>();
            _rooms = new List<Room>();
            _teachers = new List<Teacher>();
            _groups = new List<StudentGroup>();
            _equipments = new List<Equipment>();

            Theme.StyleGrid(dataGridViewReservations);
            Theme.StylePrimaryButton(buttonNew);
            Theme.StylePrimaryButton(buttonCheck);
            Theme.StylePrimaryButton(buttonSave);
            Theme.StyleDangerButton(buttonCancelReservation);

            InitializeDateFilters();
            LoadData();
            PopulateFilterOptions();
            PopulateEditorOptions();

            dateTimePickerFilterFrom.ValueChanged += filterChanged;
            dateTimePickerFilterTo.ValueChanged += filterChanged;
            comboBoxFilterRoom.SelectedIndexChanged += filterChanged;
            comboBoxFilterStatus.SelectedIndexChanged += filterChanged;
            comboBoxFilterTeacher.SelectedIndexChanged += filterChanged;
            dataGridViewReservations.SelectionChanged += dataGridViewReservations_SelectionChanged;
            dataGridViewReservations.CellFormatting += dataGridViewReservations_CellFormatting;
            dateTimePickerStart.ValueChanged += timePicker_ValueChanged;
            dateTimePickerEnd.ValueChanged += timePicker_ValueChanged;
            comboBoxGroup.SelectedIndexChanged += comboBoxGroup_SelectedIndexChanged;
            checkBoxRecurring.CheckedChanged += checkBoxRecurring_CheckedChanged;
            buttonNew.Click += buttonNew_Click;
            buttonCheck.Click += buttonCheck_Click;
            buttonSave.Click += buttonSave_Click;
            buttonCancelReservation.Click += buttonCancelReservation_Click;

            ResetEditor();
            RefreshGrid();
        }

        public void RefreshData()
        {
            _loadingFilters = true;
            try
            {
                LoadData();
                PopulateFilterOptions();
                PopulateEditorOptions();
            }
            finally
            {
                _loadingFilters = false;
            }

            ResetEditor();
            RefreshGrid();
        }

        public void PrefillRequest(ReservationRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }

            _selectedReservationId = null;
            dataGridViewReservations.ClearSelection();
            ApplyRequestToEditor(request);
            checkBoxRecurring.Enabled = true;
            checkBoxRecurring.Checked = false;
            numericUpDownRecurringWeeks.Value = 1;
            buttonSave.Text = "Réserver";
            buttonCancelReservation.Enabled = false;
            DisplayValidationResult(_reservationService.Validate(request, null));
        }

        public void OpenReservation(int reservationId)
        {
            RefreshData();
            Reservation reservation = _reservations.FirstOrDefault(
                item => item.ReservationId == reservationId);
            if (reservation == null)
            {
                throw new BusinessException("La réservation demandée est introuvable.");
            }

            if (Session.IsTeacher && reservation.TeacherId != Session.CurrentUser.UserId)
            {
                throw new BusinessException("Vous ne pouvez consulter que vos propres réservations.");
            }

            DateTime monday = reservation.Date.Date.AddDays(
                -(((int)reservation.Date.DayOfWeek + 6) % 7));
            _loadingFilters = true;
            dateTimePickerFilterFrom.Value = monday;
            dateTimePickerFilterTo.Value = monday.AddDays(5);
            comboBoxFilterRoom.SelectedIndex = 0;
            comboBoxFilterStatus.SelectedIndex = 0;
            if (Session.IsAdmin)
            {
                comboBoxFilterTeacher.SelectedIndex = 0;
            }

            _loadingFilters = false;
            RefreshGrid();

            foreach (DataGridViewRow row in dataGridViewReservations.Rows)
            {
                ReservationGridRow gridRow = row.DataBoundItem as ReservationGridRow;
                if (gridRow != null && gridRow.ReservationId == reservationId)
                {
                    row.Selected = true;
                    dataGridViewReservations.CurrentCell = row.Cells[columnDate.Index];
                    ShowReservation(reservation);
                    return;
                }
            }

            throw new BusinessException("La réservation n'apparaît pas dans la période sélectionnée.");
        }

        private void InitializeDateFilters()
        {
            DateTime today = DateTime.Today;
            int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
            DateTime monday = today.AddDays(-daysSinceMonday);
            dateTimePickerFilterFrom.Value = monday;
            dateTimePickerFilterTo.Value = monday.AddDays(5);
        }

        private void LoadData()
        {
            _reservations = _reservationService.GetAll().ToList();
            _rooms = _roomService.GetAll().OrderBy(room => room.Name).ToList();
            _teachers = _teacherService.GetAll()
                .OrderBy(teacher => teacher.LastName)
                .ThenBy(teacher => teacher.FirstName)
                .ToList();
            _groups = _groupService.GetAll().OrderBy(group => group.Name).ToList();
            _equipments = _equipmentService.GetAll().OrderBy(equipment => equipment.Name).ToList();
        }

        private void PopulateFilterOptions()
        {
            List<RoomFilterOption> roomOptions = new List<RoomFilterOption>
            {
                new RoomFilterOption(null, "Toutes les salles")
            };
            roomOptions.AddRange(_rooms.Select(room =>
                new RoomFilterOption(room.RoomId, room.Name)));
            comboBoxFilterRoom.DisplayMember = "Label";
            comboBoxFilterRoom.DataSource = roomOptions;

            comboBoxFilterStatus.DisplayMember = "Label";
            comboBoxFilterStatus.DataSource = new List<StatusFilterOption>
            {
                new StatusFilterOption(null, "Tous les statuts"),
                new StatusFilterOption(ReservationStatus.Confirmed, ReservationStatus.Confirmed.ToFrenchLabel()),
                new StatusFilterOption(ReservationStatus.Cancelled, ReservationStatus.Cancelled.ToFrenchLabel())
            };

            if (Session.IsAdmin)
            {
                List<TeacherFilterOption> teacherOptions = new List<TeacherFilterOption>
                {
                    new TeacherFilterOption(null, "Tous les enseignants")
                };
                teacherOptions.AddRange(_teachers.Select(teacher =>
                    new TeacherFilterOption(teacher.UserId, teacher.FullName)));
                comboBoxFilterTeacher.DisplayMember = "Label";
                comboBoxFilterTeacher.DataSource = teacherOptions;
            }

            labelFilterTeacher.Visible = Session.IsAdmin;
            comboBoxFilterTeacher.Visible = Session.IsAdmin;
        }

        private void PopulateEditorOptions()
        {
            List<RoomOption> activeRoomOptions = _rooms
                .Where(room => room.IsActive)
                .Select(room => new RoomOption(
                    room.RoomId,
                    string.Format(
                        "{0} – {1} places – {2}",
                        room.Name,
                        room.Capacity,
                        string.IsNullOrWhiteSpace(room.Building) ? "Bâtiment non précisé" : room.Building)))
                .ToList();
            comboBoxRoom.DisplayMember = "Label";
            comboBoxRoom.DataSource = activeRoomOptions;

            comboBoxTeacher.DisplayMember = "Label";
            comboBoxTeacher.DataSource = _teachers
                .Select(teacher => new TeacherFilterOption(teacher.UserId, teacher.FullName))
                .ToList();
            labelTeacher.Visible = Session.IsAdmin;
            comboBoxTeacher.Visible = Session.IsAdmin;

            List<GroupOption> groupOptions = new List<GroupOption>
            {
                new GroupOption(null, "Aucun groupe", 0)
            };
            groupOptions.AddRange(_groups.Select(group =>
                new GroupOption(group.GroupId, group.Name, group.Size)));
            comboBoxGroup.DisplayMember = "Label";
            comboBoxGroup.DataSource = groupOptions;

            comboBoxPurpose.DisplayMember = "Label";
            comboBoxPurpose.DataSource = new List<PurposeOption>
            {
                new PurposeOption(ReservationPurpose.Lecture, ReservationPurpose.Lecture.ToFrenchLabel()),
                new PurposeOption(ReservationPurpose.Practical, ReservationPurpose.Practical.ToFrenchLabel()),
                new PurposeOption(ReservationPurpose.Exam, ReservationPurpose.Exam.ToFrenchLabel()),
                new PurposeOption(ReservationPurpose.Meeting, ReservationPurpose.Meeting.ToFrenchLabel())
            };

            checkedListBoxEquipments.Items.Clear();
            foreach (Equipment equipment in _equipments)
            {
                checkedListBoxEquipments.Items.Add(
                    new EquipmentOption(equipment.EquipmentId, equipment.Name),
                    false);
            }
        }

        private void RefreshGrid()
        {
            DateTime from = dateTimePickerFilterFrom.Value.Date;
            DateTime to = dateTimePickerFilterTo.Value.Date;
            RoomFilterOption roomFilter = comboBoxFilterRoom.SelectedItem as RoomFilterOption;
            StatusFilterOption statusFilter = comboBoxFilterStatus.SelectedItem as StatusFilterOption;
            TeacherFilterOption teacherFilter = comboBoxFilterTeacher.SelectedItem as TeacherFilterOption;

            IEnumerable<Reservation> filtered = _reservations.Where(reservation =>
                reservation.Date.Date >= from && reservation.Date.Date <= to);

            if (roomFilter != null && roomFilter.RoomId.HasValue)
            {
                filtered = filtered.Where(reservation => reservation.RoomId == roomFilter.RoomId.Value);
            }

            if (statusFilter != null && statusFilter.Status.HasValue)
            {
                filtered = filtered.Where(reservation => reservation.Status == statusFilter.Status.Value);
            }

            if (Session.IsTeacher)
            {
                filtered = filtered.Where(reservation => reservation.TeacherId == Session.CurrentUser.UserId);
            }
            else if (teacherFilter != null && teacherFilter.TeacherId.HasValue)
            {
                filtered = filtered.Where(reservation => reservation.TeacherId == teacherFilter.TeacherId.Value);
            }

            List<ReservationGridRow> rows = filtered
                .OrderBy(reservation => reservation.Date)
                .ThenBy(reservation => reservation.StartTime)
                .Select(CreateGridRow)
                .ToList();

            _bindingGrid = true;
            dataGridViewReservations.DataSource = rows;
            dataGridViewReservations.ClearSelection();
            _bindingGrid = false;
        }

        private static ReservationGridRow CreateGridRow(Reservation reservation)
        {
            return new ReservationGridRow
            {
                ReservationId = reservation.ReservationId,
                Date = reservation.Date.ToString("dd/MM/yyyy"),
                StartTime = reservation.StartTime.ToString(@"hh\:mm"),
                EndTime = reservation.EndTime.ToString(@"hh\:mm"),
                RoomName = reservation.Room == null ? string.Empty : reservation.Room.Name,
                TeacherName = reservation.Teacher == null ? string.Empty : reservation.Teacher.FullName,
                GroupName = reservation.Group == null ? string.Empty : reservation.Group.Name,
                NumberOfStudents = reservation.NumberOfStudents,
                Purpose = reservation.Purpose.ToFrenchLabel(),
                Status = reservation.Status.ToFrenchLabel(),
                IsCancelled = reservation.Status == ReservationStatus.Cancelled,
                IsToday = reservation.Date.Date == DateTime.Today
            };
        }

        private void filterChanged(object sender, EventArgs e)
        {
            if (_loadingFilters)
            {
                return;
            }

            if (dateTimePickerFilterTo.Value.Date < dateTimePickerFilterFrom.Value.Date)
            {
                Dialogs.Error("La date de fin doit être postérieure ou égale à la date de début.");
                dateTimePickerFilterTo.Value = dateTimePickerFilterFrom.Value.Date;
                return;
            }

            _selectedReservationId = null;
            ResetEditor();
            RefreshGrid();
        }

        private void dataGridViewReservations_SelectionChanged(object sender, EventArgs e)
        {
            if (_bindingGrid || dataGridViewReservations.SelectedRows.Count == 0)
            {
                return;
            }

            ReservationGridRow row =
                dataGridViewReservations.SelectedRows[0].DataBoundItem as ReservationGridRow;
            if (row == null)
            {
                return;
            }

            Reservation reservation = _reservations.FirstOrDefault(
                item => item.ReservationId == row.ReservationId);
            if (reservation != null)
            {
                ShowReservation(reservation);
            }
        }

        private void dataGridViewReservations_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridViewReservations.Rows.Count)
            {
                return;
            }

            ReservationGridRow row =
                dataGridViewReservations.Rows[e.RowIndex].DataBoundItem as ReservationGridRow;
            if (row == null)
            {
                return;
            }

            if (row.IsCancelled)
            {
                e.CellStyle.ForeColor = Color.Gray;
                e.CellStyle.BackColor = Color.FromArgb(235, 235, 235);
                e.CellStyle.Font = CancelledRowFont;
            }

            if (row.IsToday)
            {
                e.CellStyle.Font = row.IsCancelled ? CancelledTodayRowFont : TodayRowFont;
            }
        }

        private void ShowReservation(Reservation reservation)
        {
            _selectedReservationId = reservation.ReservationId;
            dateTimePickerDate.Value = reservation.Date.Date;
            SetTimePicker(dateTimePickerStart, reservation.StartTime);
            SetTimePicker(dateTimePickerEnd, reservation.EndTime);
            SelectRoom(reservation.RoomId);
            SelectTeacher(reservation.TeacherId);
            SelectGroup(reservation.GroupId);
            numericUpDownStudents.Value = reservation.NumberOfStudents;
            SelectPurpose(reservation.Purpose);
            ClearEquipmentSelection();

            buttonSave.Text = "Enregistrer";
            buttonSave.Enabled = reservation.Status == ReservationStatus.Confirmed;
            buttonCancelReservation.Enabled = reservation.Status == ReservationStatus.Confirmed;
            checkBoxRecurring.Checked = false;
            checkBoxRecurring.Enabled = false;
            numericUpDownRecurringWeeks.Enabled = false;
            ClearValidationResult();
        }

        private void buttonNew_Click(object sender, EventArgs e)
        {
            _selectedReservationId = null;
            ResetEditor();
            dataGridViewReservations.ClearSelection();
        }

        private void buttonCheck_Click(object sender, EventArgs e)
        {
            ReservationRequest request = BuildRequest();
            if (request == null)
            {
                return;
            }

            try
            {
                DisplayValidationResult(
                    _reservationService.Validate(request, _selectedReservationId));
            }
            catch (Exception exception)
            {
                Dialogs.ShowBusinessError(exception);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            ReservationRequest request = BuildRequest();
            if (request == null)
            {
                return;
            }

            try
            {
                if (_selectedReservationId.HasValue)
                {
                    _reservationService.Update(_selectedReservationId.Value, request);
                }
                else if (checkBoxRecurring.Checked)
                {
                    List<Reservation> createdReservations = _reservationService.CreateRecurring(
                        request,
                        Decimal.ToInt32(numericUpDownRecurringWeeks.Value));
                    Dialogs.Info(string.Format(
                        "{0} réservations récurrentes ont été enregistrées.",
                        createdReservations.Count));
                    RefreshData();
                    return;
                }
                else
                {
                    _reservationService.Create(request);
                }

                Dialogs.Info("La réservation a été enregistrée.");
                RefreshData();
            }
            catch (ReservationConflictException exception)
            {
                ShowSuggestions(exception, request);
            }
            catch (RecurringReservationException exception)
            {
                Dialogs.ShowBusinessError(exception);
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

        private void buttonCancelReservation_Click(object sender, EventArgs e)
        {
            if (!_selectedReservationId.HasValue)
            {
                return;
            }

            if (!Dialogs.Confirm("Voulez-vous vraiment annuler cette réservation ?"))
            {
                return;
            }

            try
            {
                _reservationService.Cancel(_selectedReservationId.Value);
                Dialogs.Info("La réservation a été annulée.");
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

        private void ShowSuggestions(
            ReservationConflictException exception,
            ReservationRequest request)
        {
            try
            {
                using (SuggestionsDialog dialog = new SuggestionsDialog(
                    exception.Issues,
                    exception.Suggestions,
                    request))
                {
                    if (dialog.ShowDialog(FindForm()) == DialogResult.OK
                        && dialog.SelectedRequest != null)
                    {
                        ApplyRequestToEditor(dialog.SelectedRequest);
                        buttonSave.Text = _selectedReservationId.HasValue
                            ? "Enregistrer"
                            : "Réserver";
                        DisplayValidationResult(
                            _reservationService.Validate(
                                dialog.SelectedRequest,
                                _selectedReservationId));
                    }
                }
            }
            catch (Exception dialogException)
            {
                Dialogs.ShowBusinessError(dialogException);
            }
        }

        private ReservationRequest BuildRequest()
        {
            RoomOption room = comboBoxRoom.SelectedItem as RoomOption;
            PurposeOption purpose = comboBoxPurpose.SelectedItem as PurposeOption;
            TeacherFilterOption teacher = comboBoxTeacher.SelectedItem as TeacherFilterOption;
            GroupOption group = comboBoxGroup.SelectedItem as GroupOption;

            if (room == null)
            {
                Dialogs.Error("Sélectionnez une salle active.");
                comboBoxRoom.Focus();
                return null;
            }

            if (Session.IsAdmin && (teacher == null || !teacher.TeacherId.HasValue))
            {
                Dialogs.Error("Sélectionnez un enseignant.");
                comboBoxTeacher.Focus();
                return null;
            }

            if (purpose == null)
            {
                Dialogs.Error("Sélectionnez le motif de la réservation.");
                comboBoxPurpose.Focus();
                return null;
            }

            return new ReservationRequest
            {
                Date = dateTimePickerDate.Value.Date,
                StartTime = dateTimePickerStart.Value.TimeOfDay,
                EndTime = dateTimePickerEnd.Value.TimeOfDay,
                RoomId = room.RoomId,
                TeacherId = Session.IsTeacher
                    ? Session.CurrentUser.UserId
                    : teacher.TeacherId.Value,
                GroupId = group == null ? (int?)null : group.GroupId,
                NumberOfStudents = Decimal.ToInt32(numericUpDownStudents.Value),
                Purpose = purpose.Purpose,
                EquipmentIds = GetSelectedEquipmentIds()
            };
        }

        private void DisplayValidationResult(IList<ValidationIssue> issues)
        {
            if (issues == null || issues.Count == 0)
            {
                panelValidation.BackColor = Color.FromArgb(225, 245, 234);
                textBoxValidation.BackColor = panelValidation.BackColor;
                textBoxValidation.ForeColor = Theme.SuccessColor;
                textBoxValidation.Text = "Créneau disponible ✔";
                return;
            }

            panelValidation.BackColor = Color.FromArgb(252, 232, 230);
            textBoxValidation.BackColor = panelValidation.BackColor;
            textBoxValidation.ForeColor = Theme.DangerColor;
            textBoxValidation.Text = string.Join(
                Environment.NewLine,
                issues.Select(issue => string.Format("[{0}] {1}", issue.RuleCode, issue.Message)));
        }

        private void ClearValidationResult()
        {
            panelValidation.BackColor = Color.FromArgb(245, 247, 250);
            textBoxValidation.BackColor = panelValidation.BackColor;
            textBoxValidation.ForeColor = Color.Black;
            textBoxValidation.Clear();
        }

        private void ResetEditor()
        {
            _selectedReservationId = null;
            SetDefaultReservationSlot();
            comboBoxRoom.SelectedIndex = comboBoxRoom.Items.Count > 0 ? 0 : -1;
            comboBoxTeacher.SelectedIndex = comboBoxTeacher.Items.Count > 0 ? 0 : -1;
            comboBoxGroup.SelectedIndex = 0;
            numericUpDownStudents.Value = 1;
            comboBoxPurpose.SelectedIndex = 0;
            ClearEquipmentSelection();
            buttonSave.Text = "Réserver";
            buttonSave.Enabled = true;
            buttonCancelReservation.Enabled = false;
            checkBoxRecurring.Enabled = true;
            checkBoxRecurring.Checked = false;
            numericUpDownRecurringWeeks.Value = 1;
            numericUpDownRecurringWeeks.Enabled = false;
            ClearValidationResult();
        }

        private void SetDefaultReservationSlot()
        {
            TimePickerHelper.SetDefaultSlot(
                dateTimePickerDate,
                dateTimePickerStart,
                dateTimePickerEnd,
                TimeSpan.FromHours(1));
        }

        private void ApplyRequestToEditor(ReservationRequest request)
        {
            dateTimePickerDate.Value = request.Date.Date;
            SetTimePicker(dateTimePickerStart, request.StartTime);
            SetTimePicker(dateTimePickerEnd, request.EndTime);
            SelectRoom(request.RoomId);
            if (Session.IsAdmin && request.TeacherId > 0)
            {
                SelectTeacher(request.TeacherId);
            }

            SelectGroup(request.GroupId);
            numericUpDownStudents.Value = Math.Max(
                numericUpDownStudents.Minimum,
                Math.Min(numericUpDownStudents.Maximum, request.NumberOfStudents));
            SelectPurpose(request.Purpose);
            SetEquipmentSelection(request.EquipmentIds);
        }

        private void SelectRoom(int roomId)
        {
            for (int index = 0; index < comboBoxRoom.Items.Count; index++)
            {
                RoomOption option = comboBoxRoom.Items[index] as RoomOption;
                if (option != null && option.RoomId == roomId)
                {
                    comboBoxRoom.SelectedIndex = index;
                    return;
                }
            }

            comboBoxRoom.SelectedIndex = -1;
        }

        private void SelectTeacher(int teacherId)
        {
            for (int index = 0; index < comboBoxTeacher.Items.Count; index++)
            {
                TeacherFilterOption option = comboBoxTeacher.Items[index] as TeacherFilterOption;
                if (option != null && option.TeacherId == teacherId)
                {
                    comboBoxTeacher.SelectedIndex = index;
                    return;
                }
            }
        }

        private void SelectGroup(int? groupId)
        {
            for (int index = 0; index < comboBoxGroup.Items.Count; index++)
            {
                GroupOption option = comboBoxGroup.Items[index] as GroupOption;
                if (option != null && option.GroupId == groupId)
                {
                    comboBoxGroup.SelectedIndex = index;
                    return;
                }
            }

            comboBoxGroup.SelectedIndex = 0;
        }

        private void SelectPurpose(ReservationPurpose purpose)
        {
            for (int index = 0; index < comboBoxPurpose.Items.Count; index++)
            {
                PurposeOption option = comboBoxPurpose.Items[index] as PurposeOption;
                if (option != null && option.Purpose == purpose)
                {
                    comboBoxPurpose.SelectedIndex = index;
                    return;
                }
            }
        }

        private void comboBoxGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            GroupOption group = comboBoxGroup.SelectedItem as GroupOption;
            if (group != null && group.GroupId.HasValue)
            {
                numericUpDownStudents.Value = group.Size;
            }
        }

        private void checkBoxRecurring_CheckedChanged(object sender, EventArgs e)
        {
            numericUpDownRecurringWeeks.Enabled =
                checkBoxRecurring.Enabled && checkBoxRecurring.Checked;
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

        private static void SetTimePicker(DateTimePicker picker, TimeSpan time)
        {
            DateTime value = DateTime.Today.Add(time);
            picker.Value = value;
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

        private void SetEquipmentSelection(IEnumerable<int> equipmentIds)
        {
            HashSet<int> selectedIds = new HashSet<int>(equipmentIds ?? Enumerable.Empty<int>());
            for (int index = 0; index < checkedListBoxEquipments.Items.Count; index++)
            {
                EquipmentOption option = checkedListBoxEquipments.Items[index] as EquipmentOption;
                checkedListBoxEquipments.SetItemChecked(
                    index,
                    option != null && selectedIds.Contains(option.EquipmentId));
            }
        }

        private void ClearEquipmentSelection()
        {
            for (int index = 0; index < checkedListBoxEquipments.Items.Count; index++)
            {
                checkedListBoxEquipments.SetItemChecked(index, false);
            }
        }

        private sealed class RoomOption
        {
            public RoomOption(int roomId, string label)
            {
                RoomId = roomId;
                Label = label;
            }

            public int RoomId { get; private set; }

            public string Label { get; private set; }
        }

        private sealed class RoomFilterOption
        {
            public RoomFilterOption(int? roomId, string label)
            {
                RoomId = roomId;
                Label = label;
            }

            public int? RoomId { get; private set; }

            public string Label { get; private set; }
        }

        private sealed class TeacherFilterOption
        {
            public TeacherFilterOption(int? teacherId, string label)
            {
                TeacherId = teacherId;
                Label = label;
            }

            public int? TeacherId { get; private set; }

            public string Label { get; private set; }
        }

        private sealed class GroupOption
        {
            public GroupOption(int? groupId, string label, int size)
            {
                GroupId = groupId;
                Label = label;
                Size = size;
            }

            public int? GroupId { get; private set; }

            public string Label { get; private set; }

            public int Size { get; private set; }
        }

        private sealed class PurposeOption
        {
            public PurposeOption(ReservationPurpose purpose, string label)
            {
                Purpose = purpose;
                Label = label;
            }

            public ReservationPurpose Purpose { get; private set; }

            public string Label { get; private set; }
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

        private sealed class StatusFilterOption
        {
            public StatusFilterOption(ReservationStatus? status, string label)
            {
                Status = status;
                Label = label;
            }

            public ReservationStatus? Status { get; private set; }

            public string Label { get; private set; }
        }

        private sealed class ReservationGridRow
        {
            public int ReservationId { get; set; }

            public string Date { get; set; }

            public string StartTime { get; set; }

            public string EndTime { get; set; }

            public string RoomName { get; set; }

            public string TeacherName { get; set; }

            public string GroupName { get; set; }

            public int NumberOfStudents { get; set; }

            public string Purpose { get; set; }

            public string Status { get; set; }

            public bool IsCancelled { get; set; }

            public bool IsToday { get; set; }
        }
    }
}
