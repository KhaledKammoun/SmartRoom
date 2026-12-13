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
    public partial class PlanningView : UserControl
    {
        private static readonly string[] DayLabels =
        {
            "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi"
        };

        private readonly ReservationService _reservationService;
        private readonly RoomService _roomService;
        private readonly TeacherService _teacherService;
        private readonly Dictionary<DataGridViewCell, int> _reservationIdsByCell;
        private List<Room> _rooms;
        private List<Teacher> _teachers;
        private DateTime _weekStart;
        private bool _loadingSelector;

        public PlanningView()
        {
            InitializeComponent();

            _reservationService = new ReservationService();
            _roomService = new RoomService();
            _teacherService = new TeacherService();
            _reservationIdsByCell = new Dictionary<DataGridViewCell, int>();
            _rooms = new List<Room>();
            _teachers = new List<Teacher>();
            _weekStart = GetMonday(DateTime.Today);

            Theme.StylePrimaryButton(buttonPreviousWeek);
            Theme.StylePrimaryButton(buttonToday);
            Theme.StylePrimaryButton(buttonNextWeek);
            Theme.StylePrimaryButton(buttonExportPdf);
            comboBoxMode.Items.AddRange(new object[] { "Par salle", "Par enseignant" });
            comboBoxMode.SelectedIndex = Session.IsTeacher ? 1 : 0;
            Theme.StyleGrid(dataGridViewPlanning);
            dataGridViewPlanning.RowHeadersVisible = true;
            dataGridViewPlanning.RowHeadersWidth = 82;
            dataGridViewPlanning.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridViewPlanning.ColumnHeadersHeight = 42;
            dataGridViewPlanning.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewPlanning.RowTemplate.Height = 22;

            buttonPreviousWeek.Click += buttonPreviousWeek_Click;
            buttonToday.Click += buttonToday_Click;
            buttonNextWeek.Click += buttonNextWeek_Click;
            buttonExportPdf.Click += buttonExportPdf_Click;
            comboBoxMode.SelectedIndexChanged += comboBoxMode_SelectedIndexChanged;
            comboBoxFilter.SelectedIndexChanged += comboBoxFilter_SelectedIndexChanged;
            dataGridViewPlanning.CellDoubleClick += dataGridViewPlanning_CellDoubleClick;

            RefreshData();
        }

        public event Action<int> ReservationRequested;

        public void RefreshData()
        {
            _rooms = _roomService.GetAll().OrderBy(room => room.Name).ToList();
            _teachers = _teacherService.GetAll()
                .OrderBy(teacher => teacher.LastName)
                .ThenBy(teacher => teacher.FirstName)
                .ToList();

            _loadingSelector = true;
            UpdateSelectorOptions();
            _loadingSelector = false;
            RefreshPlanning();
        }

        private void UpdateSelectorOptions()
        {
            bool byRoom = comboBoxMode.SelectedIndex == 0;
            labelSelector.Text = byRoom ? "Salle" : "Enseignant";

            if (!byRoom && Session.IsTeacher)
            {
                labelSelector.Text = "Enseignant : " + Session.CurrentUser.FullName;
                comboBoxFilter.Visible = false;
                return;
            }

            comboBoxFilter.Visible = true;
            if (byRoom)
            {
                List<PlanningFilterOption> roomOptions = new List<PlanningFilterOption>
                {
                    new PlanningFilterOption(null, "Toutes les salles")
                };
                roomOptions.AddRange(_rooms.Select(room =>
                    new PlanningFilterOption(room.RoomId, room.Name)));
                comboBoxFilter.DisplayMember = "Label";
                comboBoxFilter.DataSource = roomOptions;
            }
            else
            {
                List<PlanningFilterOption> teacherOptions = new List<PlanningFilterOption>
                {
                    new PlanningFilterOption(null, "Tous les enseignants")
                };
                teacherOptions.AddRange(_teachers.Select(teacher =>
                    new PlanningFilterOption(teacher.UserId, teacher.FullName)));
                comboBoxFilter.DisplayMember = "Label";
                comboBoxFilter.DataSource = teacherOptions;
            }
        }

        private void RefreshPlanning()
        {
            _weekStart = GetMonday(_weekStart);
            DateTime saturday = _weekStart.AddDays(5);
            labelWeek.Text = string.Format(
                "Semaine du {0:dd/MM} au {1:dd/MM/yyyy}",
                _weekStart,
                saturday);

            int? roomId = null;
            int? teacherId = null;
            PlanningFilterOption selected = comboBoxFilter.SelectedItem as PlanningFilterOption;
            if (comboBoxMode.SelectedIndex == 0)
            {
                roomId = selected == null ? (int?)null : selected.Id;
            }
            else if (Session.IsTeacher)
            {
                teacherId = Session.CurrentUser.UserId;
            }
            else
            {
                teacherId = selected == null ? (int?)null : selected.Id;
            }

            try
            {
                List<PlanningItem> items = _reservationService.GetWeek(
                    _weekStart,
                    roomId,
                    teacherId);
                RenderPlanning(items);
            }
            catch (Exception exception)
            {
                _reservationIdsByCell.Clear();
                dataGridViewPlanning.Rows.Clear();
                dataGridViewPlanning.Columns.Clear();
                Dialogs.ShowBusinessError(exception);
            }
        }

        private void RenderPlanning(IEnumerable<PlanningItem> items)
        {
            _reservationIdsByCell.Clear();
            dataGridViewPlanning.Rows.Clear();
            dataGridViewPlanning.Columns.Clear();

            for (int day = 0; day < DayLabels.Length; day++)
            {
                DateTime date = _weekStart.AddDays(day);
                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn
                {
                    Name = "columnDay" + day,
                    HeaderText = DayLabels[day] + Environment.NewLine + date.ToString("dd/MM"),
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    ReadOnly = true,
                    FillWeight = 1
                };
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridViewPlanning.Columns.Add(column);
            }

            for (int slot = 0; slot < 20; slot++)
            {
                int rowIndex = dataGridViewPlanning.Rows.Add();
                TimeSpan slotStart = TimeSpan.FromHours(8).Add(TimeSpan.FromMinutes(slot * 30));
                dataGridViewPlanning.Rows[rowIndex].HeaderCell.Value = slotStart.ToString(@"hh\:mm");
            }

            foreach (PlanningItem item in items)
            {
                int dayIndex = (int)(item.Date.Date - _weekStart.Date).TotalDays;
                if (dayIndex < 0 || dayIndex >= DayLabels.Length)
                {
                    continue;
                }

                string text = string.IsNullOrWhiteSpace(item.GroupName)
                    ? item.RoomName
                    : item.RoomName + " – " + item.GroupName;
                string tooltip = string.Format(
                    "Salle : {0}{1}Date : {2:dd/MM/yyyy}{1}Horaire : {3:hh\\:mm} – {4:hh\\:mm}{1}Enseignant : {5}{1}Groupe : {6}{1}Effectif : {7}{1}Motif : {8}",
                    item.RoomName,
                    Environment.NewLine,
                    item.Date,
                    item.StartTime,
                    item.EndTime,
                    item.TeacherName,
                    string.IsNullOrWhiteSpace(item.GroupName) ? "Aucun" : item.GroupName,
                    item.NumberOfStudents,
                    item.Purpose.ToFrenchLabel());
                Color purposeColor = GetPurposeColor(item.Purpose);
                bool textPlaced = false;

                for (int slot = 0; slot < 20; slot++)
                {
                    TimeSpan slotStart = TimeSpan.FromHours(8).Add(TimeSpan.FromMinutes(slot * 30));
                    TimeSpan slotEnd = slotStart.Add(TimeSpan.FromMinutes(30));
                    if (item.StartTime >= slotEnd || item.EndTime <= slotStart)
                    {
                        continue;
                    }

                    DataGridViewCell cell = dataGridViewPlanning.Rows[slot].Cells[dayIndex];
                    if (!textPlaced)
                    {
                        cell.Value = text;
                        textPlaced = true;
                    }

                    cell.Style.BackColor = purposeColor;
                    cell.Style.ForeColor = Color.White;
                    cell.Style.SelectionBackColor = purposeColor;
                    cell.Style.SelectionForeColor = Color.White;
                    cell.ToolTipText = tooltip;
                    _reservationIdsByCell[cell] = item.ReservationId;
                }
            }
        }

        private static Color GetPurposeColor(ReservationPurpose purpose)
        {
            switch (purpose)
            {
                case ReservationPurpose.Lecture:
                    return Color.FromArgb(46, 134, 222);
                case ReservationPurpose.Practical:
                    return Color.FromArgb(39, 174, 96);
                case ReservationPurpose.Exam:
                    return Color.FromArgb(231, 76, 60);
                case ReservationPurpose.Meeting:
                    return Color.FromArgb(230, 126, 34);
                default:
                    return Color.Gray;
            }
        }

        private void buttonPreviousWeek_Click(object sender, EventArgs e)
        {
            _weekStart = _weekStart.AddDays(-7);
            RefreshPlanning();
        }

        private void buttonToday_Click(object sender, EventArgs e)
        {
            _weekStart = GetMonday(DateTime.Today);
            RefreshPlanning();
        }

        private void buttonNextWeek_Click(object sender, EventArgs e)
        {
            _weekStart = _weekStart.AddDays(7);
            RefreshPlanning();
        }

        private void buttonExportPdf_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Exporter le planning en PDF";
                dialog.Filter = "Fichier PDF (*.pdf)|*.pdf";
                dialog.DefaultExt = "pdf";
                dialog.AddExtension = true;
                dialog.FileName = string.Format("Planning_{0:yyyyMMdd}.pdf", _weekStart);

                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    int? roomId = null;
                    int? teacherId = null;
                    string filterLabel;
                    PlanningFilterOption selected =
                        comboBoxFilter.SelectedItem as PlanningFilterOption;

                    if (comboBoxMode.SelectedIndex == 0)
                    {
                        roomId = selected == null ? (int?)null : selected.Id;
                        filterLabel = selected == null || !selected.Id.HasValue
                            ? "Toutes les salles"
                            : "Salle : " + selected.Label;
                    }
                    else if (Session.IsTeacher)
                    {
                        teacherId = Session.CurrentUser.UserId;
                        filterLabel = "Enseignant : " + Session.CurrentUser.FullName;
                    }
                    else
                    {
                        teacherId = selected == null ? (int?)null : selected.Id;
                        filterLabel = selected == null || !selected.Id.HasValue
                            ? "Tous les enseignants"
                            : "Enseignant : " + selected.Label;
                    }

                    List<PlanningItem> items = _reservationService.GetWeek(
                        _weekStart,
                        roomId,
                        teacherId);
                    PdfExportService.ExportWeeklyPlanning(
                        dialog.FileName,
                        _weekStart,
                        items,
                        filterLabel);
                    Dialogs.Info("Le planning a été exporté au format PDF.");
                }
                catch (Exception exception)
                {
                    Dialogs.ShowBusinessError(exception);
                }
            }
        }

        private void comboBoxMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loadingSelector)
            {
                return;
            }

            _loadingSelector = true;
            UpdateSelectorOptions();
            _loadingSelector = false;
            RefreshPlanning();
        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_loadingSelector)
            {
                RefreshPlanning();
            }
        }

        private void dataGridViewPlanning_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            int reservationId;
            DataGridViewCell cell = dataGridViewPlanning.Rows[e.RowIndex].Cells[e.ColumnIndex];
            if (!_reservationIdsByCell.TryGetValue(cell, out reservationId))
            {
                return;
            }

            Action<int> handler = ReservationRequested;
            if (handler != null)
            {
                handler(reservationId);
            }
        }

        private static DateTime GetMonday(DateTime date)
        {
            int daysSinceMonday = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-daysSinceMonday);
        }

        private sealed class PlanningFilterOption
        {
            public PlanningFilterOption(int? id, string label)
            {
                Id = id;
                Label = label;
            }

            public int? Id { get; private set; }

            public string Label { get; private set; }
        }
    }
}
