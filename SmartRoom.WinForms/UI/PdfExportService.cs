using System;
using System.Collections.Generic;
using System.Linq;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using SmartRoom.Domain.Entities;
using SmartRoom.Domain.Enums;
using SmartRoom.Domain.Extensions;
using SmartRoom.Services.Models;

namespace SmartRoom.WinForms.UI
{
    internal static class PdfExportService
    {
        public static void ExportWeeklyPlanning(
            string filePath,
            DateTime weekStart,
            IEnumerable<PlanningItem> planningItems,
            string filterLabel)
        {
            Document document = CreateDocument(
                string.Format(
                    "Planning de la semaine du {0:dd/MM/yyyy} au {1:dd/MM/yyyy}",
                    weekStart,
                    weekStart.AddDays(5)));
            Section section = document.Sections[0];
            AddHeading(section, "Planning hebdomadaire");
            AddText(section, string.Format(
                "Semaine du {0:dd/MM/yyyy} au {1:dd/MM/yyyy} — {2}",
                weekStart,
                weekStart.AddDays(5),
                string.IsNullOrWhiteSpace(filterLabel) ? "Toutes les réservations" : filterLabel));

            Table table = CreateTable(
                section,
                new[] { 2.0, 1.4, 1.4, 2.8, 3.0, 2.5, 1.1, 1.5 },
                new[]
                {
                    "Date", "Début", "Fin", "Salle", "Enseignant",
                    "Groupe", "Effectif", "Motif"
                });

            List<PlanningItem> items = planningItems == null
                ? new List<PlanningItem>()
                : planningItems.OrderBy(item => item.Date)
                    .ThenBy(item => item.StartTime)
                    .ThenBy(item => item.RoomName)
                    .ToList();

            foreach (PlanningItem item in items)
            {
                Row row = table.AddRow();
                AddCell(row, 0, item.Date.ToString("ddd dd/MM/yyyy"));
                AddCell(row, 1, item.StartTime.ToString(@"hh\:mm"));
                AddCell(row, 2, item.EndTime.ToString(@"hh\:mm"));
                AddCell(row, 3, item.RoomName);
                AddCell(row, 4, item.TeacherName);
                AddCell(row, 5, string.IsNullOrWhiteSpace(item.GroupName) ? "—" : item.GroupName);
                AddCell(row, 6, item.NumberOfStudents.ToString());
                AddCell(row, 7, item.Purpose.ToFrenchLabel());
            }

            if (items.Count == 0)
            {
                AddText(section, "Aucune réservation confirmée pour cette semaine.");
            }

            Save(document, filePath);
        }

        public static void ExportDashboard(
            string filePath,
            DateTime weekStart,
            DashboardStats stats,
            IEnumerable<Reservation> upcomingReservations)
        {
            if (stats == null)
            {
                throw new ArgumentNullException("stats");
            }

            Document document = CreateDocument("Tableau de bord SmartRoom");
            Section section = document.Sections[0];
            AddHeading(section, "Tableau de bord");
            AddText(section, string.Format(
                "Indicateurs de la semaine du {0:dd/MM/yyyy} au {1:dd/MM/yyyy}",
                weekStart,
                weekStart.AddDays(5)));

            Table kpiTable = CreateTable(
                section,
                new[] { 3.6, 3.6, 3.6, 3.6 },
                new[]
                {
                    "Salles actives",
                    "Réservations aujourd'hui",
                    "Occupation moyenne semaine",
                    "Taux d'annulation"
                });
            Row kpiValues = kpiTable.AddRow();
            AddCell(kpiValues, 0, stats.ActiveRoomCount.ToString());
            AddCell(kpiValues, 1, stats.ReservationsToday.ToString());
            double occupancy = stats.WeeklyOccupancyByRoom.Count == 0
                ? 0
                : stats.WeeklyOccupancyByRoom.Average(room => room.OccupancyRatePercent);
            AddCell(kpiValues, 2, string.Format("{0:0.0} %", occupancy));
            AddCell(kpiValues, 3, string.Format("{0:0.0} %", stats.CancellationRatePercent));

            AddSectionHeading(section, "Occupation par salle (%)");
            Table occupancyTable = CreateTable(
                section,
                new[] { 8.0, 3.0, 3.0 },
                new[] { "Salle", "Minutes réservées", "Occupation" });
            foreach (RoomOccupancyStat room in stats.WeeklyOccupancyByRoom)
            {
                Row row = occupancyTable.AddRow();
                AddCell(row, 0, room.RoomName);
                AddCell(row, 1, room.BookedMinutes.ToString());
                AddCell(row, 2, string.Format("{0:0.0} %", room.OccupancyRatePercent));
            }

            AddSectionHeading(section, "Réservations par motif");
            Table purposeTable = CreateTable(
                section,
                new[] { 8.0, 3.0 },
                new[] { "Motif", "Réservations confirmées" });
            foreach (ReservationPurpose purpose in Enum.GetValues(typeof(ReservationPurpose)))
            {
                int count;
                stats.ReservationCountsByPurpose.TryGetValue(purpose, out count);
                Row row = purposeTable.AddRow();
                AddCell(row, 0, purpose.ToFrenchLabel());
                AddCell(row, 1, count.ToString());
            }

            AddSectionHeading(section, "Prochaines réservations du jour");
            Table upcomingTable = CreateTable(
                section,
                new[] { 2.0, 1.5, 1.5, 3.0, 4.0, 2.5, 1.2, 1.6 },
                new[]
                {
                    "Date", "Début", "Fin", "Salle", "Enseignant",
                    "Groupe", "Effectif", "Motif"
                });

            List<Reservation> upcoming = upcomingReservations == null
                ? new List<Reservation>()
                : upcomingReservations.ToList();
            foreach (Reservation reservation in upcoming)
            {
                Row row = upcomingTable.AddRow();
                AddCell(row, 0, reservation.Date.ToString("dd/MM/yyyy"));
                AddCell(row, 1, reservation.StartTime.ToString(@"hh\:mm"));
                AddCell(row, 2, reservation.EndTime.ToString(@"hh\:mm"));
                AddCell(row, 3, reservation.Room == null ? string.Empty : reservation.Room.Name);
                AddCell(row, 4, reservation.Teacher == null ? string.Empty : reservation.Teacher.FullName);
                AddCell(row, 5, reservation.Group == null ? "—" : reservation.Group.Name);
                AddCell(row, 6, reservation.NumberOfStudents.ToString());
                AddCell(row, 7, reservation.Purpose.ToFrenchLabel());
            }

            if (upcoming.Count == 0)
            {
                AddText(section, "Aucune réservation à venir aujourd'hui.");
            }

            Save(document, filePath);
        }

        private static Document CreateDocument(string title)
        {
            Document document = new Document();
            document.Info.Title = title;
            document.Info.Author = "ISIMS – SmartRoom";
            Style normal = document.Styles[StyleNames.Normal];
            normal.Font.Name = "Arial";
            normal.Font.Size = 8;
            normal.ParagraphFormat.SpaceAfter = Unit.FromPoint(3);

            Section section = document.AddSection();
            section.PageSetup.PageFormat = PageFormat.A4;
            section.PageSetup.Orientation = Orientation.Landscape;
            section.PageSetup.LeftMargin = Unit.FromCentimeter(1.2);
            section.PageSetup.RightMargin = Unit.FromCentimeter(1.2);
            section.PageSetup.TopMargin = Unit.FromCentimeter(1.6);
            section.PageSetup.BottomMargin = Unit.FromCentimeter(1.4);
            Paragraph header = section.Headers.Primary.AddParagraph("ISIMS – SmartRoom");
            header.Format.Font.Name = "Arial";
            header.Format.Font.Size = 10;
            header.Format.Font.Bold = true;
            header.Format.Font.Color = Colors.DarkBlue;
            header.Format.SpaceAfter = Unit.FromPoint(8);
            header.Format.Borders.Bottom.Width = Unit.FromPoint(0.7);
            header.Format.Borders.Bottom.Color = Colors.LightGray;
            return document;
        }

        private static void AddHeading(Section section, string text)
        {
            Paragraph heading = section.AddParagraph(text);
            heading.Format.Font.Name = "Arial";
            heading.Format.Font.Size = 16;
            heading.Format.Font.Bold = true;
            heading.Format.Font.Color = Colors.DarkBlue;
            heading.Format.SpaceAfter = Unit.FromPoint(5);
        }

        private static void AddSectionHeading(Section section, string text)
        {
            Paragraph heading = section.AddParagraph(text);
            heading.Format.Font.Size = 11;
            heading.Format.Font.Bold = true;
            heading.Format.Font.Color = Colors.DarkBlue;
            heading.Format.SpaceBefore = Unit.FromPoint(8);
            heading.Format.SpaceAfter = Unit.FromPoint(3);
            heading.Format.KeepWithNext = true;
        }

        private static void AddText(Section section, string text)
        {
            Paragraph paragraph = section.AddParagraph(text);
            paragraph.Format.SpaceAfter = Unit.FromPoint(8);
        }

        private static Table CreateTable(
            Section section,
            IEnumerable<double> columnWidths,
            IEnumerable<string> headers)
        {
            Table table = section.AddTable();
            table.Borders.Width = Unit.FromPoint(0.4);
            table.Borders.Color = Colors.LightGray;

            foreach (double width in columnWidths)
            {
                table.AddColumn(Unit.FromCentimeter(width));
            }

            Row header = table.AddRow();
            header.HeadingFormat = true;
            header.Shading.Color = Colors.LightSteelBlue;
            header.Format.Font.Bold = true;
            header.Format.Font.Size = 8;
            header.Format.KeepWithNext = true;

            int columnIndex = 0;
            foreach (string text in headers)
            {
                AddCell(header, columnIndex, text);
                columnIndex++;
            }

            return table;
        }

        private static void AddCell(Row row, int index, string text)
        {
            Cell cell = row.Cells[index];
            cell.AddParagraph(text ?? string.Empty);
            cell.VerticalAlignment = VerticalAlignment.Center;
            cell.Format.SpaceBefore = Unit.FromPoint(2);
            cell.Format.SpaceAfter = Unit.FromPoint(2);
        }

        private static void Save(Document document, string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Le chemin du fichier PDF est obligatoire.", "filePath");
            }

            PdfDocumentRenderer renderer = new PdfDocumentRenderer(true);
            renderer.Document = document;
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filePath);
        }
    }
}
