using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using SmartRoom.Domain.Entities;
using SmartRoom.Domain.Enums;
using SmartRoom.Domain.Extensions;
using SmartRoom.Services;
using SmartRoom.Services.Models;
using SmartRoom.WinForms.UI;

namespace SmartRoom.WinForms.Views
{
    public partial class DashboardView : UserControl
    {
        private readonly ReservationService _reservationService;

        public DashboardView()
        {
            InitializeComponent();

            _reservationService = new ReservationService();
            Theme.StyleGrid(dataGridViewUpcoming);
            Theme.StylePrimaryButton(buttonRefresh);
            Theme.StylePrimaryButton(buttonExportPdf);
            buttonRefresh.Click += buttonRefresh_Click;
            buttonExportPdf.Click += buttonExportPdf_Click;

            RefreshData();
        }

        public void RefreshData()
        {
            try
            {
                DateTime monday = GetMonday(DateTime.Today);
                DashboardStats stats = _reservationService.GetDashboardStats(monday);
                labelActiveRoomsValue.Text = stats.ActiveRoomCount.ToString();
                labelReservationsTodayValue.Text = stats.ReservationsToday.ToString();

                double occupancyRate = stats.WeeklyOccupancyByRoom.Count == 0
                    ? 0
                    : stats.WeeklyOccupancyByRoom.Average(room => room.OccupancyRatePercent);
                labelOccupancyValue.Text = string.Format("{0:0.0} %", occupancyRate);
                labelCancellationValue.Text =
                    string.Format("{0:0.0} %", stats.CancellationRatePercent);

                PopulateOccupancyChart(stats.WeeklyOccupancyByRoom);
                PopulatePurposeChart(stats.ReservationCountsByPurpose);
                PopulateUpcomingReservations();
            }
            catch (Exception exception)
            {
                Dialogs.ShowBusinessError(exception);
            }
        }

        private void PopulateOccupancyChart(IEnumerable<RoomOccupancyStat> occupancy)
        {
            Series series = chartOccupancy.Series[0];
            series.Points.Clear();
            foreach (RoomOccupancyStat room in occupancy)
            {
                DataPoint point = new DataPoint();
                point.SetValueY(room.OccupancyRatePercent);
                point.AxisLabel = room.RoomName;
                point.Label = string.Format("{0:0.0} %", room.OccupancyRatePercent);
                point.ToolTip = string.Format(
                    "{0} : {1:0.0} % d'occupation",
                    room.RoomName,
                    room.OccupancyRatePercent);
                series.Points.Add(point);
            }
        }

        private void PopulatePurposeChart(IDictionary<ReservationPurpose, int> counts)
        {
            Series series = chartPurpose.Series[0];
            series.Points.Clear();

            foreach (ReservationPurpose purpose in Enum.GetValues(typeof(ReservationPurpose)))
            {
                int count;
                if (!counts.TryGetValue(purpose, out count) || count <= 0)
                {
                    continue;
                }

                DataPoint point = new DataPoint();
                point.SetValueY(count);
                point.AxisLabel = purpose.ToFrenchLabel();
                point.LegendText = purpose.ToFrenchLabel();
                point.Label = string.Format("{0} ({1})", purpose.ToFrenchLabel(), count);
                point.Color = GetPurposeColor(purpose);
                series.Points.Add(point);
            }
        }

        private void PopulateUpcomingReservations()
        {
            List<Reservation> upcoming = GetUpcomingReservations();
            List<UpcomingReservationRow> rows = upcoming
                .Select(reservation => new UpcomingReservationRow
                {
                    Date = reservation.Date.ToString("dd/MM"),
                    StartTime = reservation.StartTime.ToString(@"hh\:mm"),
                    EndTime = reservation.EndTime.ToString(@"hh\:mm"),
                    RoomName = reservation.Room == null ? string.Empty : reservation.Room.Name,
                    TeacherName = reservation.Teacher == null
                        ? string.Empty
                        : reservation.Teacher.FullName,
                    GroupName = reservation.Group == null ? string.Empty : reservation.Group.Name,
                    NumberOfStudents = reservation.NumberOfStudents,
                    Purpose = reservation.Purpose.ToFrenchLabel()
                })
                .ToList();

            dataGridViewUpcoming.DataSource = rows;
            labelUpcomingEmpty.Visible = rows.Count == 0;
            if (labelUpcomingEmpty.Visible)
            {
                labelUpcomingEmpty.BringToFront();
            }
        }

        private List<Reservation> GetUpcomingReservations()
        {
            DateTime today = DateTime.Today;
            TimeSpan now = DateTime.Now.TimeOfDay;
            return _reservationService.GetMany(reservation =>
                    reservation.Date == today
                    && reservation.Status == ReservationStatus.Confirmed
                    && reservation.StartTime >= now)
                .OrderBy(reservation => reservation.StartTime)
                .Take(8)
                .ToList();
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void buttonExportPdf_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Exporter le tableau de bord en PDF";
                dialog.Filter = "Fichier PDF (*.pdf)|*.pdf";
                dialog.DefaultExt = "pdf";
                dialog.AddExtension = true;
                dialog.FileName = string.Format("Tableau_de_bord_{0:yyyyMMdd}.pdf", DateTime.Today);

                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    DateTime monday = GetMonday(DateTime.Today);
                    DashboardStats stats = _reservationService.GetDashboardStats(monday);
                    PdfExportService.ExportDashboard(
                        dialog.FileName,
                        monday,
                        stats,
                        GetUpcomingReservations());
                    Dialogs.Info("Le tableau de bord a été exporté au format PDF.");
                }
                catch (Exception exception)
                {
                    Dialogs.ShowBusinessError(exception);
                }
            }
        }

        private static DateTime GetMonday(DateTime date)
        {
            int daysSinceMonday = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-daysSinceMonday);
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

        private sealed class UpcomingReservationRow
        {
            public string Date { get; set; }

            public string StartTime { get; set; }

            public string EndTime { get; set; }

            public string RoomName { get; set; }

            public string TeacherName { get; set; }

            public string GroupName { get; set; }

            public int NumberOfStudents { get; set; }

            public string Purpose { get; set; }
        }
    }
}
