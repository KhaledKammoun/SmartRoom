namespace SmartRoom.WinForms.Views
{
    partial class PlanningView
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button buttonPreviousWeek;
        private System.Windows.Forms.Button buttonToday;
        private System.Windows.Forms.Button buttonNextWeek;
        private System.Windows.Forms.Label labelWeek;
        private System.Windows.Forms.Label labelMode;
        private System.Windows.Forms.ComboBox comboBoxMode;
        private System.Windows.Forms.Label labelSelector;
        private System.Windows.Forms.ComboBox comboBoxFilter;
        private System.Windows.Forms.DataGridView dataGridViewPlanning;
        private System.Windows.Forms.Button buttonExportPdf;
        private System.Windows.Forms.Panel panelLegendLecture;
        private System.Windows.Forms.Label labelLegendLecture;
        private System.Windows.Forms.Panel panelLegendPractical;
        private System.Windows.Forms.Label labelLegendPractical;
        private System.Windows.Forms.Panel panelLegendExam;
        private System.Windows.Forms.Label labelLegendExam;
        private System.Windows.Forms.Panel panelLegendMeeting;
        private System.Windows.Forms.Label labelLegendMeeting;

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
            this.buttonPreviousWeek = new System.Windows.Forms.Button();
            this.buttonToday = new System.Windows.Forms.Button();
            this.buttonNextWeek = new System.Windows.Forms.Button();
            this.labelWeek = new System.Windows.Forms.Label();
            this.labelMode = new System.Windows.Forms.Label();
            this.comboBoxMode = new System.Windows.Forms.ComboBox();
            this.labelSelector = new System.Windows.Forms.Label();
            this.comboBoxFilter = new System.Windows.Forms.ComboBox();
            this.dataGridViewPlanning = new System.Windows.Forms.DataGridView();
            this.buttonExportPdf = new System.Windows.Forms.Button();
            this.panelLegendLecture = new System.Windows.Forms.Panel();
            this.labelLegendLecture = new System.Windows.Forms.Label();
            this.panelLegendPractical = new System.Windows.Forms.Panel();
            this.labelLegendPractical = new System.Windows.Forms.Label();
            this.panelLegendExam = new System.Windows.Forms.Panel();
            this.labelLegendExam = new System.Windows.Forms.Label();
            this.panelLegendMeeting = new System.Windows.Forms.Panel();
            this.labelLegendMeeting = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPlanning)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonPreviousWeek
            // 
            this.buttonPreviousWeek.Location = new System.Drawing.Point(12, 12);
            this.buttonPreviousWeek.Name = "buttonPreviousWeek";
            this.buttonPreviousWeek.Size = new System.Drawing.Size(190, 36);
            this.buttonPreviousWeek.TabIndex = 0;
            this.buttonPreviousWeek.Text = "◀ Semaine précédente";
            this.buttonPreviousWeek.UseVisualStyleBackColor = true;
            // 
            // buttonToday
            // 
            this.buttonToday.Location = new System.Drawing.Point(210, 12);
            this.buttonToday.Name = "buttonToday";
            this.buttonToday.Size = new System.Drawing.Size(105, 36);
            this.buttonToday.TabIndex = 1;
            this.buttonToday.Text = "Aujourd'hui";
            this.buttonToday.UseVisualStyleBackColor = true;
            // 
            // buttonNextWeek
            // 
            this.buttonNextWeek.Location = new System.Drawing.Point(325, 12);
            this.buttonNextWeek.Name = "buttonNextWeek";
            this.buttonNextWeek.Size = new System.Drawing.Size(190, 36);
            this.buttonNextWeek.TabIndex = 2;
            this.buttonNextWeek.Text = "Semaine suivante ▶";
            this.buttonNextWeek.UseVisualStyleBackColor = true;
            // 
            // labelWeek
            // 
            this.labelWeek.AutoSize = true;
            this.labelWeek.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.labelWeek.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.labelWeek.Location = new System.Drawing.Point(530, 19);
            this.labelWeek.Name = "labelWeek";
            this.labelWeek.Size = new System.Drawing.Size(258, 20);
            this.labelWeek.TabIndex = 3;
            this.labelWeek.Text = "Semaine du 07/12 au 12/12/2026";
            // 
            // labelMode
            // 
            this.labelMode.AutoSize = true;
            this.labelMode.Location = new System.Drawing.Point(12, 62);
            this.labelMode.Name = "labelMode";
            this.labelMode.Size = new System.Drawing.Size(54, 15);
            this.labelMode.TabIndex = 4;
            this.labelMode.Text = "Afficher :";
            // 
            // comboBoxMode
            // 
            this.comboBoxMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxMode.FormattingEnabled = true;
            this.comboBoxMode.Location = new System.Drawing.Point(82, 58);
            this.comboBoxMode.Name = "comboBoxMode";
            this.comboBoxMode.Size = new System.Drawing.Size(170, 23);
            this.comboBoxMode.TabIndex = 5;
            // 
            // labelSelector
            // 
            this.labelSelector.AutoSize = true;
            this.labelSelector.Location = new System.Drawing.Point(270, 62);
            this.labelSelector.Name = "labelSelector";
            this.labelSelector.Size = new System.Drawing.Size(39, 15);
            this.labelSelector.TabIndex = 6;
            this.labelSelector.Text = "Salle";
            // 
            // comboBoxFilter
            // 
            this.comboBoxFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFilter.FormattingEnabled = true;
            this.comboBoxFilter.Location = new System.Drawing.Point(345, 58);
            this.comboBoxFilter.Name = "comboBoxFilter";
            this.comboBoxFilter.Size = new System.Drawing.Size(250, 23);
            this.comboBoxFilter.TabIndex = 7;
            // 
            // dataGridViewPlanning
            // 
            this.dataGridViewPlanning.AllowUserToAddRows = false;
            this.dataGridViewPlanning.AllowUserToDeleteRows = false;
            this.dataGridViewPlanning.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewPlanning.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewPlanning.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewPlanning.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewPlanning.Location = new System.Drawing.Point(12, 100);
            this.dataGridViewPlanning.MultiSelect = false;
            this.dataGridViewPlanning.Name = "dataGridViewPlanning";
            this.dataGridViewPlanning.ReadOnly = true;
            this.dataGridViewPlanning.RowHeadersWidth = 82;
            this.dataGridViewPlanning.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridViewPlanning.Size = new System.Drawing.Size(1076, 530);
            this.dataGridViewPlanning.TabIndex = 8;
            // 
            // buttonExportPdf
            // 
            this.buttonExportPdf.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonExportPdf.Location = new System.Drawing.Point(900, 12);
            this.buttonExportPdf.Name = "buttonExportPdf";
            this.buttonExportPdf.Size = new System.Drawing.Size(188, 36);
            this.buttonExportPdf.TabIndex = 17;
            this.buttonExportPdf.Text = "Exporter PDF";
            this.buttonExportPdf.UseVisualStyleBackColor = true;
            // 
            // panelLegendLecture
            // 
            this.panelLegendLecture.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panelLegendLecture.BackColor = System.Drawing.Color.FromArgb(46, 134, 222);
            this.panelLegendLecture.Location = new System.Drawing.Point(12, 646);
            this.panelLegendLecture.Name = "panelLegendLecture";
            this.panelLegendLecture.Size = new System.Drawing.Size(18, 18);
            this.panelLegendLecture.TabIndex = 9;
            // 
            // labelLegendLecture
            // 
            this.labelLegendLecture.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelLegendLecture.AutoSize = true;
            this.labelLegendLecture.Location = new System.Drawing.Point(38, 648);
            this.labelLegendLecture.Name = "labelLegendLecture";
            this.labelLegendLecture.Size = new System.Drawing.Size(38, 15);
            this.labelLegendLecture.TabIndex = 10;
            this.labelLegendLecture.Text = "Cours";
            // 
            // panelLegendPractical
            // 
            this.panelLegendPractical.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panelLegendPractical.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.panelLegendPractical.Location = new System.Drawing.Point(150, 646);
            this.panelLegendPractical.Name = "panelLegendPractical";
            this.panelLegendPractical.Size = new System.Drawing.Size(18, 18);
            this.panelLegendPractical.TabIndex = 11;
            // 
            // labelLegendPractical
            // 
            this.labelLegendPractical.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelLegendPractical.AutoSize = true;
            this.labelLegendPractical.Location = new System.Drawing.Point(176, 648);
            this.labelLegendPractical.Name = "labelLegendPractical";
            this.labelLegendPractical.Size = new System.Drawing.Size(23, 15);
            this.labelLegendPractical.TabIndex = 12;
            this.labelLegendPractical.Text = "TP";
            // 
            // panelLegendExam
            // 
            this.panelLegendExam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panelLegendExam.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.panelLegendExam.Location = new System.Drawing.Point(270, 646);
            this.panelLegendExam.Name = "panelLegendExam";
            this.panelLegendExam.Size = new System.Drawing.Size(18, 18);
            this.panelLegendExam.TabIndex = 13;
            // 
            // labelLegendExam
            // 
            this.labelLegendExam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelLegendExam.AutoSize = true;
            this.labelLegendExam.Location = new System.Drawing.Point(296, 648);
            this.labelLegendExam.Name = "labelLegendExam";
            this.labelLegendExam.Size = new System.Drawing.Size(41, 15);
            this.labelLegendExam.TabIndex = 14;
            this.labelLegendExam.Text = "Examen";
            // 
            // panelLegendMeeting
            // 
            this.panelLegendMeeting.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panelLegendMeeting.BackColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this.panelLegendMeeting.Location = new System.Drawing.Point(410, 646);
            this.panelLegendMeeting.Name = "panelLegendMeeting";
            this.panelLegendMeeting.Size = new System.Drawing.Size(18, 18);
            this.panelLegendMeeting.TabIndex = 15;
            // 
            // labelLegendMeeting
            // 
            this.labelLegendMeeting.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelLegendMeeting.AutoSize = true;
            this.labelLegendMeeting.Location = new System.Drawing.Point(436, 648);
            this.labelLegendMeeting.Name = "labelLegendMeeting";
            this.labelLegendMeeting.Size = new System.Drawing.Size(47, 15);
            this.labelLegendMeeting.TabIndex = 16;
            this.labelLegendMeeting.Text = "Réunion";
            // 
            // PlanningView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Controls.Add(this.labelLegendMeeting);
            this.Controls.Add(this.panelLegendMeeting);
            this.Controls.Add(this.labelLegendExam);
            this.Controls.Add(this.panelLegendExam);
            this.Controls.Add(this.labelLegendPractical);
            this.Controls.Add(this.panelLegendPractical);
            this.Controls.Add(this.labelLegendLecture);
            this.Controls.Add(this.panelLegendLecture);
            this.Controls.Add(this.dataGridViewPlanning);
            this.Controls.Add(this.buttonExportPdf);
            this.Controls.Add(this.comboBoxFilter);
            this.Controls.Add(this.labelSelector);
            this.Controls.Add(this.comboBoxMode);
            this.Controls.Add(this.labelMode);
            this.Controls.Add(this.labelWeek);
            this.Controls.Add(this.buttonNextWeek);
            this.Controls.Add(this.buttonToday);
            this.Controls.Add(this.buttonPreviousWeek);
            this.Name = "PlanningView";
            this.Size = new System.Drawing.Size(1100, 700);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPlanning)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
