namespace SmartRoom.WinForms.Views
{
    partial class DashboardView
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Button buttonExportPdf;
        private System.Windows.Forms.Panel panelActiveRooms;
        private System.Windows.Forms.Label labelActiveRoomsTitle;
        private System.Windows.Forms.Label labelActiveRoomsValue;
        private System.Windows.Forms.Panel panelReservationsToday;
        private System.Windows.Forms.Label labelReservationsTodayTitle;
        private System.Windows.Forms.Label labelReservationsTodayValue;
        private System.Windows.Forms.Panel panelOccupancy;
        private System.Windows.Forms.Label labelOccupancyTitle;
        private System.Windows.Forms.Label labelOccupancyValue;
        private System.Windows.Forms.Panel panelCancellation;
        private System.Windows.Forms.Label labelCancellationTitle;
        private System.Windows.Forms.Label labelCancellationValue;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartOccupancy;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPurpose;
        private System.Windows.Forms.Label labelUpcoming;
        private System.Windows.Forms.DataGridView dataGridViewUpcoming;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnStartTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnEndTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRoomName;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnTeacherName;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnGroupName;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnNumberOfStudents;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnPurpose;
        private System.Windows.Forms.Label labelUpcomingEmpty;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea occupancyArea =
                new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend occupancyLegend =
                new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series occupancySeries =
                new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title occupancyTitle =
                new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea purposeArea =
                new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend purposeLegend =
                new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series purposeSeries =
                new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title purposeTitle =
                new System.Windows.Forms.DataVisualization.Charting.Title();
            this.labelTitle = new System.Windows.Forms.Label();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.buttonExportPdf = new System.Windows.Forms.Button();
            this.panelActiveRooms = new System.Windows.Forms.Panel();
            this.labelActiveRoomsValue = new System.Windows.Forms.Label();
            this.labelActiveRoomsTitle = new System.Windows.Forms.Label();
            this.panelReservationsToday = new System.Windows.Forms.Panel();
            this.labelReservationsTodayValue = new System.Windows.Forms.Label();
            this.labelReservationsTodayTitle = new System.Windows.Forms.Label();
            this.panelOccupancy = new System.Windows.Forms.Panel();
            this.labelOccupancyValue = new System.Windows.Forms.Label();
            this.labelOccupancyTitle = new System.Windows.Forms.Label();
            this.panelCancellation = new System.Windows.Forms.Panel();
            this.labelCancellationValue = new System.Windows.Forms.Label();
            this.labelCancellationTitle = new System.Windows.Forms.Label();
            this.chartOccupancy = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartPurpose = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.labelUpcoming = new System.Windows.Forms.Label();
            this.dataGridViewUpcoming = new System.Windows.Forms.DataGridView();
            this.columnDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnStartTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnEndTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnRoomName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnTeacherName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnGroupName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnNumberOfStudents = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnPurpose = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelUpcomingEmpty = new System.Windows.Forms.Label();
            this.panelActiveRooms.SuspendLayout();
            this.panelReservationsToday.SuspendLayout();
            this.panelOccupancy.SuspendLayout();
            this.panelCancellation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartOccupancy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPurpose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUpcoming)).BeginInit();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.labelTitle.Location = new System.Drawing.Point(12, 12);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(196, 32);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Tableau de bord";
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonRefresh.Location = new System.Drawing.Point(964, 12);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(124, 36);
            this.buttonRefresh.TabIndex = 1;
            this.buttonRefresh.Text = "Actualiser";
            this.buttonRefresh.UseVisualStyleBackColor = true;
            // 
            // buttonExportPdf
            // 
            this.buttonExportPdf.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonExportPdf.Location = new System.Drawing.Point(820, 12);
            this.buttonExportPdf.Name = "buttonExportPdf";
            this.buttonExportPdf.Size = new System.Drawing.Size(132, 36);
            this.buttonExportPdf.TabIndex = 11;
            this.buttonExportPdf.Text = "Exporter PDF";
            this.buttonExportPdf.UseVisualStyleBackColor = true;
            // 
            // panelActiveRooms
            // 
            this.panelActiveRooms.BackColor = System.Drawing.Color.White;
            this.panelActiveRooms.Controls.Add(this.labelActiveRoomsValue);
            this.panelActiveRooms.Controls.Add(this.labelActiveRoomsTitle);
            this.panelActiveRooms.Location = new System.Drawing.Point(12, 58);
            this.panelActiveRooms.Name = "panelActiveRooms";
            this.panelActiveRooms.Padding = new System.Windows.Forms.Padding(12);
            this.panelActiveRooms.Size = new System.Drawing.Size(220, 88);
            this.panelActiveRooms.TabIndex = 2;
            // 
            // labelActiveRoomsValue
            // 
            this.labelActiveRoomsValue.AutoSize = true;
            this.labelActiveRoomsValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelActiveRoomsValue.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.labelActiveRoomsValue.Location = new System.Drawing.Point(12, 38);
            this.labelActiveRoomsValue.Name = "labelActiveRoomsValue";
            this.labelActiveRoomsValue.Size = new System.Drawing.Size(32, 37);
            this.labelActiveRoomsValue.TabIndex = 1;
            this.labelActiveRoomsValue.Text = "0";
            // 
            // labelActiveRoomsTitle
            // 
            this.labelActiveRoomsTitle.AutoSize = true;
            this.labelActiveRoomsTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelActiveRoomsTitle.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.labelActiveRoomsTitle.Location = new System.Drawing.Point(12, 12);
            this.labelActiveRoomsTitle.Name = "labelActiveRoomsTitle";
            this.labelActiveRoomsTitle.Size = new System.Drawing.Size(77, 15);
            this.labelActiveRoomsTitle.TabIndex = 0;
            this.labelActiveRoomsTitle.Text = "Salles actives";
            // 
            // panelReservationsToday
            // 
            this.panelReservationsToday.BackColor = System.Drawing.Color.White;
            this.panelReservationsToday.Controls.Add(this.labelReservationsTodayValue);
            this.panelReservationsToday.Controls.Add(this.labelReservationsTodayTitle);
            this.panelReservationsToday.Location = new System.Drawing.Point(240, 58);
            this.panelReservationsToday.Name = "panelReservationsToday";
            this.panelReservationsToday.Padding = new System.Windows.Forms.Padding(12);
            this.panelReservationsToday.Size = new System.Drawing.Size(220, 88);
            this.panelReservationsToday.TabIndex = 3;
            // 
            // labelReservationsTodayValue
            // 
            this.labelReservationsTodayValue.AutoSize = true;
            this.labelReservationsTodayValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelReservationsTodayValue.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.labelReservationsTodayValue.Location = new System.Drawing.Point(12, 38);
            this.labelReservationsTodayValue.Name = "labelReservationsTodayValue";
            this.labelReservationsTodayValue.Size = new System.Drawing.Size(32, 37);
            this.labelReservationsTodayValue.TabIndex = 1;
            this.labelReservationsTodayValue.Text = "0";
            // 
            // labelReservationsTodayTitle
            // 
            this.labelReservationsTodayTitle.AutoSize = true;
            this.labelReservationsTodayTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelReservationsTodayTitle.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.labelReservationsTodayTitle.Location = new System.Drawing.Point(12, 12);
            this.labelReservationsTodayTitle.Name = "labelReservationsTodayTitle";
            this.labelReservationsTodayTitle.Size = new System.Drawing.Size(142, 15);
            this.labelReservationsTodayTitle.TabIndex = 0;
            this.labelReservationsTodayTitle.Text = "Réservations aujourd'hui";
            // 
            // panelOccupancy
            // 
            this.panelOccupancy.BackColor = System.Drawing.Color.White;
            this.panelOccupancy.Controls.Add(this.labelOccupancyValue);
            this.panelOccupancy.Controls.Add(this.labelOccupancyTitle);
            this.panelOccupancy.Location = new System.Drawing.Point(468, 58);
            this.panelOccupancy.Name = "panelOccupancy";
            this.panelOccupancy.Padding = new System.Windows.Forms.Padding(12);
            this.panelOccupancy.Size = new System.Drawing.Size(220, 88);
            this.panelOccupancy.TabIndex = 4;
            // 
            // labelOccupancyValue
            // 
            this.labelOccupancyValue.AutoSize = true;
            this.labelOccupancyValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelOccupancyValue.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.labelOccupancyValue.Location = new System.Drawing.Point(12, 38);
            this.labelOccupancyValue.Name = "labelOccupancyValue";
            this.labelOccupancyValue.Size = new System.Drawing.Size(78, 37);
            this.labelOccupancyValue.TabIndex = 1;
            this.labelOccupancyValue.Text = "0,0 %";
            // 
            // labelOccupancyTitle
            // 
            this.labelOccupancyTitle.AutoSize = true;
            this.labelOccupancyTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelOccupancyTitle.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.labelOccupancyTitle.Location = new System.Drawing.Point(12, 12);
            this.labelOccupancyTitle.Name = "labelOccupancyTitle";
            this.labelOccupancyTitle.Size = new System.Drawing.Size(185, 15);
            this.labelOccupancyTitle.TabIndex = 0;
            this.labelOccupancyTitle.Text = "Taux d'occupation de la semaine";
            // 
            // panelCancellation
            // 
            this.panelCancellation.BackColor = System.Drawing.Color.White;
            this.panelCancellation.Controls.Add(this.labelCancellationValue);
            this.panelCancellation.Controls.Add(this.labelCancellationTitle);
            this.panelCancellation.Location = new System.Drawing.Point(696, 58);
            this.panelCancellation.Name = "panelCancellation";
            this.panelCancellation.Padding = new System.Windows.Forms.Padding(12);
            this.panelCancellation.Size = new System.Drawing.Size(220, 88);
            this.panelCancellation.TabIndex = 5;
            // 
            // labelCancellationValue
            // 
            this.labelCancellationValue.AutoSize = true;
            this.labelCancellationValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelCancellationValue.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.labelCancellationValue.Location = new System.Drawing.Point(12, 38);
            this.labelCancellationValue.Name = "labelCancellationValue";
            this.labelCancellationValue.Size = new System.Drawing.Size(78, 37);
            this.labelCancellationValue.TabIndex = 1;
            this.labelCancellationValue.Text = "0,0 %";
            // 
            // labelCancellationTitle
            // 
            this.labelCancellationTitle.AutoSize = true;
            this.labelCancellationTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelCancellationTitle.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.labelCancellationTitle.Location = new System.Drawing.Point(12, 12);
            this.labelCancellationTitle.Name = "labelCancellationTitle";
            this.labelCancellationTitle.Size = new System.Drawing.Size(135, 15);
            this.labelCancellationTitle.TabIndex = 0;
            this.labelCancellationTitle.Text = "Taux d'annulation";
            // 
            // chartOccupancy
            // 
            this.chartOccupancy.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)));
            this.chartOccupancy.BackColor = System.Drawing.Color.White;
            this.chartOccupancy.BorderlineColor = System.Drawing.Color.FromArgb(220, 225, 232);
            this.chartOccupancy.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            occupancyArea.Name = "ChartAreaOccupancy";
            occupancyArea.AxisX.MajorGrid.Enabled = false;
            occupancyArea.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(230, 233, 238);
            this.chartOccupancy.ChartAreas.Add(occupancyArea);
            occupancyLegend.Name = "LegendOccupancy";
            this.chartOccupancy.Legends.Add(occupancyLegend);
            this.chartOccupancy.Location = new System.Drawing.Point(12, 160);
            this.chartOccupancy.Name = "chartOccupancy";
            occupancySeries.ChartArea = "ChartAreaOccupancy";
            occupancySeries.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
            occupancySeries.IsValueShownAsLabel = true;
            occupancySeries.Legend = "LegendOccupancy";
            occupancySeries.Name = "Occupation";
            occupancySeries["PointWidth"] = "0.7";
            this.chartOccupancy.Series.Add(occupancySeries);
            occupancyTitle.Name = "TitleOccupancy";
            occupancyTitle.Text = "Occupation par salle (%)";
            this.chartOccupancy.Titles.Add(occupancyTitle);
            this.chartOccupancy.Size = new System.Drawing.Size(440, 260);
            this.chartOccupancy.TabIndex = 6;
            this.chartOccupancy.Text = "Occupation par salle";
            // 
            // chartPurpose
            // 
            this.chartPurpose.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.chartPurpose.BackColor = System.Drawing.Color.White;
            this.chartPurpose.BorderlineColor = System.Drawing.Color.FromArgb(220, 225, 232);
            this.chartPurpose.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            purposeArea.Name = "ChartAreaPurpose";
            this.chartPurpose.ChartAreas.Add(purposeArea);
            purposeLegend.Name = "LegendPurpose";
            this.chartPurpose.Legends.Add(purposeLegend);
            this.chartPurpose.Location = new System.Drawing.Point(464, 160);
            this.chartPurpose.Name = "chartPurpose";
            purposeSeries.ChartArea = "ChartAreaPurpose";
            purposeSeries.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            purposeSeries.IsValueShownAsLabel = true;
            purposeSeries.Legend = "LegendPurpose";
            purposeSeries.Name = "Motifs";
            this.chartPurpose.Series.Add(purposeSeries);
            purposeTitle.Name = "TitlePurpose";
            purposeTitle.Text = "Réservations par motif";
            this.chartPurpose.Titles.Add(purposeTitle);
            this.chartPurpose.Size = new System.Drawing.Size(624, 260);
            this.chartPurpose.TabIndex = 7;
            this.chartPurpose.Text = "Réservations par motif";
            // 
            // labelUpcoming
            // 
            this.labelUpcoming.AutoSize = true;
            this.labelUpcoming.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelUpcoming.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.labelUpcoming.Location = new System.Drawing.Point(12, 430);
            this.labelUpcoming.Name = "labelUpcoming";
            this.labelUpcoming.Size = new System.Drawing.Size(293, 21);
            this.labelUpcoming.TabIndex = 8;
            this.labelUpcoming.Text = "Prochaines réservations du jour";
            // 
            // dataGridViewUpcoming
            // 
            this.dataGridViewUpcoming.AllowUserToAddRows = false;
            this.dataGridViewUpcoming.AllowUserToDeleteRows = false;
            this.dataGridViewUpcoming.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewUpcoming.AutoGenerateColumns = false;
            this.dataGridViewUpcoming.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewUpcoming.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnDate,
            this.columnStartTime,
            this.columnEndTime,
            this.columnRoomName,
            this.columnTeacherName,
            this.columnGroupName,
            this.columnNumberOfStudents,
            this.columnPurpose});
            this.dataGridViewUpcoming.Location = new System.Drawing.Point(12, 455);
            this.dataGridViewUpcoming.MultiSelect = false;
            this.dataGridViewUpcoming.Name = "dataGridViewUpcoming";
            this.dataGridViewUpcoming.ReadOnly = true;
            this.dataGridViewUpcoming.RowHeadersVisible = false;
            this.dataGridViewUpcoming.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewUpcoming.Size = new System.Drawing.Size(1076, 230);
            this.dataGridViewUpcoming.TabIndex = 9;
            // 
            // columnDate
            // 
            this.columnDate.DataPropertyName = "Date";
            this.columnDate.FillWeight = 55F;
            this.columnDate.HeaderText = "Date";
            this.columnDate.Name = "columnDate";
            this.columnDate.ReadOnly = true;
            // 
            // columnStartTime
            // 
            this.columnStartTime.DataPropertyName = "StartTime";
            this.columnStartTime.FillWeight = 55F;
            this.columnStartTime.HeaderText = "Début";
            this.columnStartTime.Name = "columnStartTime";
            this.columnStartTime.ReadOnly = true;
            // 
            // columnEndTime
            // 
            this.columnEndTime.DataPropertyName = "EndTime";
            this.columnEndTime.FillWeight = 55F;
            this.columnEndTime.HeaderText = "Fin";
            this.columnEndTime.Name = "columnEndTime";
            this.columnEndTime.ReadOnly = true;
            // 
            // columnRoomName
            // 
            this.columnRoomName.DataPropertyName = "RoomName";
            this.columnRoomName.FillWeight = 80F;
            this.columnRoomName.HeaderText = "Salle";
            this.columnRoomName.Name = "columnRoomName";
            this.columnRoomName.ReadOnly = true;
            // 
            // columnTeacherName
            // 
            this.columnTeacherName.DataPropertyName = "TeacherName";
            this.columnTeacherName.FillWeight = 110F;
            this.columnTeacherName.HeaderText = "Enseignant";
            this.columnTeacherName.Name = "columnTeacherName";
            this.columnTeacherName.ReadOnly = true;
            // 
            // columnGroupName
            // 
            this.columnGroupName.DataPropertyName = "GroupName";
            this.columnGroupName.FillWeight = 90F;
            this.columnGroupName.HeaderText = "Groupe";
            this.columnGroupName.Name = "columnGroupName";
            this.columnGroupName.ReadOnly = true;
            // 
            // columnNumberOfStudents
            // 
            this.columnNumberOfStudents.DataPropertyName = "NumberOfStudents";
            this.columnNumberOfStudents.FillWeight = 55F;
            this.columnNumberOfStudents.HeaderText = "Effectif";
            this.columnNumberOfStudents.Name = "columnNumberOfStudents";
            this.columnNumberOfStudents.ReadOnly = true;
            // 
            // columnPurpose
            // 
            this.columnPurpose.DataPropertyName = "Purpose";
            this.columnPurpose.FillWeight = 70F;
            this.columnPurpose.HeaderText = "Motif";
            this.columnPurpose.Name = "columnPurpose";
            this.columnPurpose.ReadOnly = true;
            // 
            // labelUpcomingEmpty
            // 
            this.labelUpcomingEmpty.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelUpcomingEmpty.AutoSize = true;
            this.labelUpcomingEmpty.BackColor = System.Drawing.Color.White;
            this.labelUpcomingEmpty.Location = new System.Drawing.Point(438, 558);
            this.labelUpcomingEmpty.Name = "labelUpcomingEmpty";
            this.labelUpcomingEmpty.Size = new System.Drawing.Size(245, 15);
            this.labelUpcomingEmpty.TabIndex = 10;
            this.labelUpcomingEmpty.Text = "Aucune réservation à venir aujourd'hui.";
            this.labelUpcomingEmpty.Visible = false;
            // 
            // DashboardView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Controls.Add(this.labelUpcomingEmpty);
            this.Controls.Add(this.dataGridViewUpcoming);
            this.Controls.Add(this.labelUpcoming);
            this.Controls.Add(this.chartPurpose);
            this.Controls.Add(this.chartOccupancy);
            this.Controls.Add(this.panelCancellation);
            this.Controls.Add(this.panelOccupancy);
            this.Controls.Add(this.panelReservationsToday);
            this.Controls.Add(this.panelActiveRooms);
            this.Controls.Add(this.buttonRefresh);
            this.Controls.Add(this.buttonExportPdf);
            this.Controls.Add(this.labelTitle);
            this.Name = "DashboardView";
            this.Size = new System.Drawing.Size(1100, 700);
            this.panelActiveRooms.ResumeLayout(false);
            this.panelActiveRooms.PerformLayout();
            this.panelReservationsToday.ResumeLayout(false);
            this.panelReservationsToday.PerformLayout();
            this.panelOccupancy.ResumeLayout(false);
            this.panelOccupancy.PerformLayout();
            this.panelCancellation.ResumeLayout(false);
            this.panelCancellation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartOccupancy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPurpose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUpcoming)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
