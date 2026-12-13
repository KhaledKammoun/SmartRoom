namespace SmartRoom.WinForms.Views
{
    partial class ReservationsView
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelFilterFrom;
        private System.Windows.Forms.DateTimePicker dateTimePickerFilterFrom;
        private System.Windows.Forms.Label labelFilterTo;
        private System.Windows.Forms.DateTimePicker dateTimePickerFilterTo;
        private System.Windows.Forms.Label labelFilterRoom;
        private System.Windows.Forms.ComboBox comboBoxFilterRoom;
        private System.Windows.Forms.Label labelFilterStatus;
        private System.Windows.Forms.ComboBox comboBoxFilterStatus;
        private System.Windows.Forms.Label labelFilterTeacher;
        private System.Windows.Forms.ComboBox comboBoxFilterTeacher;
        private System.Windows.Forms.SplitContainer splitContainerReservations;
        private System.Windows.Forms.DataGridView dataGridViewReservations;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnReservationId;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnStartTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnEndTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRoomName;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnTeacherName;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnGroupName;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnNumberOfStudents;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnPurpose;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnStatus;
        private System.Windows.Forms.Label labelEditorTitle;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.DateTimePicker dateTimePickerDate;
        private System.Windows.Forms.Label labelStart;
        private System.Windows.Forms.DateTimePicker dateTimePickerStart;
        private System.Windows.Forms.Label labelEnd;
        private System.Windows.Forms.DateTimePicker dateTimePickerEnd;
        private System.Windows.Forms.Label labelRoom;
        private System.Windows.Forms.ComboBox comboBoxRoom;
        private System.Windows.Forms.Label labelTeacher;
        private System.Windows.Forms.ComboBox comboBoxTeacher;
        private System.Windows.Forms.Label labelGroup;
        private System.Windows.Forms.ComboBox comboBoxGroup;
        private System.Windows.Forms.Label labelStudents;
        private System.Windows.Forms.NumericUpDown numericUpDownStudents;
        private System.Windows.Forms.Label labelPurpose;
        private System.Windows.Forms.ComboBox comboBoxPurpose;
        private System.Windows.Forms.Label labelEquipments;
        private System.Windows.Forms.CheckedListBox checkedListBoxEquipments;
        private System.Windows.Forms.CheckBox checkBoxRecurring;
        private System.Windows.Forms.NumericUpDown numericUpDownRecurringWeeks;
        private System.Windows.Forms.Label labelRecurringWeeks;
        private System.Windows.Forms.Button buttonNew;
        private System.Windows.Forms.Button buttonCheck;
        private System.Windows.Forms.Panel panelValidation;
        private System.Windows.Forms.TextBox textBoxValidation;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonCancelReservation;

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
            this.labelFilterFrom = new System.Windows.Forms.Label();
            this.dateTimePickerFilterFrom = new System.Windows.Forms.DateTimePicker();
            this.labelFilterTo = new System.Windows.Forms.Label();
            this.dateTimePickerFilterTo = new System.Windows.Forms.DateTimePicker();
            this.labelFilterRoom = new System.Windows.Forms.Label();
            this.comboBoxFilterRoom = new System.Windows.Forms.ComboBox();
            this.labelFilterStatus = new System.Windows.Forms.Label();
            this.comboBoxFilterStatus = new System.Windows.Forms.ComboBox();
            this.labelFilterTeacher = new System.Windows.Forms.Label();
            this.comboBoxFilterTeacher = new System.Windows.Forms.ComboBox();
            this.splitContainerReservations = new System.Windows.Forms.SplitContainer();
            this.dataGridViewReservations = new System.Windows.Forms.DataGridView();
            this.columnReservationId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnStartTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnEndTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnRoomName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnTeacherName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnGroupName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnNumberOfStudents = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnPurpose = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonCancelReservation = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.panelValidation = new System.Windows.Forms.Panel();
            this.textBoxValidation = new System.Windows.Forms.TextBox();
            this.buttonCheck = new System.Windows.Forms.Button();
            this.buttonNew = new System.Windows.Forms.Button();
            this.checkedListBoxEquipments = new System.Windows.Forms.CheckedListBox();
            this.checkBoxRecurring = new System.Windows.Forms.CheckBox();
            this.numericUpDownRecurringWeeks = new System.Windows.Forms.NumericUpDown();
            this.labelRecurringWeeks = new System.Windows.Forms.Label();
            this.labelEquipments = new System.Windows.Forms.Label();
            this.comboBoxPurpose = new System.Windows.Forms.ComboBox();
            this.labelPurpose = new System.Windows.Forms.Label();
            this.numericUpDownStudents = new System.Windows.Forms.NumericUpDown();
            this.labelStudents = new System.Windows.Forms.Label();
            this.comboBoxGroup = new System.Windows.Forms.ComboBox();
            this.labelGroup = new System.Windows.Forms.Label();
            this.comboBoxTeacher = new System.Windows.Forms.ComboBox();
            this.labelTeacher = new System.Windows.Forms.Label();
            this.comboBoxRoom = new System.Windows.Forms.ComboBox();
            this.labelRoom = new System.Windows.Forms.Label();
            this.dateTimePickerEnd = new System.Windows.Forms.DateTimePicker();
            this.labelEnd = new System.Windows.Forms.Label();
            this.dateTimePickerStart = new System.Windows.Forms.DateTimePicker();
            this.labelStart = new System.Windows.Forms.Label();
            this.dateTimePickerDate = new System.Windows.Forms.DateTimePicker();
            this.labelDate = new System.Windows.Forms.Label();
            this.labelEditorTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerReservations)).BeginInit();
            this.splitContainerReservations.Panel1.SuspendLayout();
            this.splitContainerReservations.Panel2.SuspendLayout();
            this.splitContainerReservations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReservations)).BeginInit();
            this.panelValidation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownStudents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRecurringWeeks)).BeginInit();
            this.SuspendLayout();
            // 
            // labelFilterFrom
            // 
            this.labelFilterFrom.AutoSize = true;
            this.labelFilterFrom.Location = new System.Drawing.Point(12, 8);
            this.labelFilterFrom.Name = "labelFilterFrom";
            this.labelFilterFrom.Size = new System.Drawing.Size(81, 15);
            this.labelFilterFrom.TabIndex = 0;
            this.labelFilterFrom.Text = "Date de début";
            // 
            // dateTimePickerFilterFrom
            // 
            this.dateTimePickerFilterFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerFilterFrom.Location = new System.Drawing.Point(12, 29);
            this.dateTimePickerFilterFrom.Name = "dateTimePickerFilterFrom";
            this.dateTimePickerFilterFrom.Size = new System.Drawing.Size(120, 23);
            this.dateTimePickerFilterFrom.TabIndex = 1;
            // 
            // labelFilterTo
            // 
            this.labelFilterTo.AutoSize = true;
            this.labelFilterTo.Location = new System.Drawing.Point(142, 8);
            this.labelFilterTo.Name = "labelFilterTo";
            this.labelFilterTo.Size = new System.Drawing.Size(70, 15);
            this.labelFilterTo.TabIndex = 2;
            this.labelFilterTo.Text = "Date de fin";
            // 
            // dateTimePickerFilterTo
            // 
            this.dateTimePickerFilterTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerFilterTo.Location = new System.Drawing.Point(142, 29);
            this.dateTimePickerFilterTo.Name = "dateTimePickerFilterTo";
            this.dateTimePickerFilterTo.Size = new System.Drawing.Size(120, 23);
            this.dateTimePickerFilterTo.TabIndex = 3;
            // 
            // labelFilterRoom
            // 
            this.labelFilterRoom.AutoSize = true;
            this.labelFilterRoom.Location = new System.Drawing.Point(272, 8);
            this.labelFilterRoom.Name = "labelFilterRoom";
            this.labelFilterRoom.Size = new System.Drawing.Size(39, 15);
            this.labelFilterRoom.TabIndex = 4;
            this.labelFilterRoom.Text = "Salle";
            // 
            // comboBoxFilterRoom
            // 
            this.comboBoxFilterRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFilterRoom.FormattingEnabled = true;
            this.comboBoxFilterRoom.Location = new System.Drawing.Point(272, 29);
            this.comboBoxFilterRoom.Name = "comboBoxFilterRoom";
            this.comboBoxFilterRoom.Size = new System.Drawing.Size(160, 23);
            this.comboBoxFilterRoom.TabIndex = 5;
            // 
            // labelFilterStatus
            // 
            this.labelFilterStatus.AutoSize = true;
            this.labelFilterStatus.Location = new System.Drawing.Point(442, 8);
            this.labelFilterStatus.Name = "labelFilterStatus";
            this.labelFilterStatus.Size = new System.Drawing.Size(39, 15);
            this.labelFilterStatus.TabIndex = 6;
            this.labelFilterStatus.Text = "Statut";
            // 
            // comboBoxFilterStatus
            // 
            this.comboBoxFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFilterStatus.FormattingEnabled = true;
            this.comboBoxFilterStatus.Location = new System.Drawing.Point(442, 29);
            this.comboBoxFilterStatus.Name = "comboBoxFilterStatus";
            this.comboBoxFilterStatus.Size = new System.Drawing.Size(130, 23);
            this.comboBoxFilterStatus.TabIndex = 7;
            // 
            // labelFilterTeacher
            // 
            this.labelFilterTeacher.AutoSize = true;
            this.labelFilterTeacher.Location = new System.Drawing.Point(582, 8);
            this.labelFilterTeacher.Name = "labelFilterTeacher";
            this.labelFilterTeacher.Size = new System.Drawing.Size(70, 15);
            this.labelFilterTeacher.TabIndex = 8;
            this.labelFilterTeacher.Text = "Enseignant";
            // 
            // comboBoxFilterTeacher
            // 
            this.comboBoxFilterTeacher.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFilterTeacher.FormattingEnabled = true;
            this.comboBoxFilterTeacher.Location = new System.Drawing.Point(582, 29);
            this.comboBoxFilterTeacher.Name = "comboBoxFilterTeacher";
            this.comboBoxFilterTeacher.Size = new System.Drawing.Size(200, 23);
            this.comboBoxFilterTeacher.TabIndex = 9;
            // 
            // splitContainerReservations
            // 
            this.splitContainerReservations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainerReservations.Location = new System.Drawing.Point(0, 68);
            this.splitContainerReservations.Name = "splitContainerReservations";
            // 
            // splitContainerReservations.Panel1
            // 
            this.splitContainerReservations.Panel1.Controls.Add(this.dataGridViewReservations);
            this.splitContainerReservations.Panel1.Padding = new System.Windows.Forms.Padding(8);
            // 
            // splitContainerReservations.Panel2
            // 
            this.splitContainerReservations.Panel2.Controls.Add(this.buttonCancelReservation);
            this.splitContainerReservations.Panel2.Controls.Add(this.buttonSave);
            this.splitContainerReservations.Panel2.Controls.Add(this.panelValidation);
            this.splitContainerReservations.Panel2.Controls.Add(this.buttonCheck);
            this.splitContainerReservations.Panel2.Controls.Add(this.buttonNew);
            this.splitContainerReservations.Panel2.Controls.Add(this.checkedListBoxEquipments);
            this.splitContainerReservations.Panel2.Controls.Add(this.checkBoxRecurring);
            this.splitContainerReservations.Panel2.Controls.Add(this.numericUpDownRecurringWeeks);
            this.splitContainerReservations.Panel2.Controls.Add(this.labelRecurringWeeks);
            this.splitContainerReservations.Panel2.Controls.Add(this.labelEquipments);
            this.splitContainerReservations.Panel2.Controls.Add(this.comboBoxPurpose);
            this.splitContainerReservations.Panel2.Controls.Add(this.labelPurpose);
            this.splitContainerReservations.Panel2.Controls.Add(this.numericUpDownStudents);
            this.splitContainerReservations.Panel2.Controls.Add(this.labelStudents);
            this.splitContainerReservations.Panel2.Controls.Add(this.comboBoxGroup);
            this.splitContainerReservations.Panel2.Controls.Add(this.labelGroup);
            this.splitContainerReservations.Panel2.Controls.Add(this.comboBoxTeacher);
            this.splitContainerReservations.Panel2.Controls.Add(this.labelTeacher);
            this.splitContainerReservations.Panel2.Controls.Add(this.comboBoxRoom);
            this.splitContainerReservations.Panel2.Controls.Add(this.labelRoom);
            this.splitContainerReservations.Panel2.Controls.Add(this.dateTimePickerEnd);
            this.splitContainerReservations.Panel2.Controls.Add(this.labelEnd);
            this.splitContainerReservations.Panel2.Controls.Add(this.dateTimePickerStart);
            this.splitContainerReservations.Panel2.Controls.Add(this.labelStart);
            this.splitContainerReservations.Panel2.Controls.Add(this.dateTimePickerDate);
            this.splitContainerReservations.Panel2.Controls.Add(this.labelDate);
            this.splitContainerReservations.Panel2.Controls.Add(this.labelEditorTitle);
            this.splitContainerReservations.Panel2.Padding = new System.Windows.Forms.Padding(8);
            this.splitContainerReservations.Size = new System.Drawing.Size(1100, 630);
            this.splitContainerReservations.SplitterDistance = 550;
            this.splitContainerReservations.TabIndex = 10;
            // 
            // dataGridViewReservations
            // 
            this.dataGridViewReservations.AllowUserToAddRows = false;
            this.dataGridViewReservations.AllowUserToDeleteRows = false;
            this.dataGridViewReservations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewReservations.AutoGenerateColumns = false;
            this.dataGridViewReservations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewReservations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnReservationId,
            this.columnDate,
            this.columnStartTime,
            this.columnEndTime,
            this.columnRoomName,
            this.columnTeacherName,
            this.columnGroupName,
            this.columnNumberOfStudents,
            this.columnPurpose,
            this.columnStatus});
            this.dataGridViewReservations.Location = new System.Drawing.Point(8, 8);
            this.dataGridViewReservations.MultiSelect = false;
            this.dataGridViewReservations.Name = "dataGridViewReservations";
            this.dataGridViewReservations.ReadOnly = true;
            this.dataGridViewReservations.RowHeadersVisible = false;
            this.dataGridViewReservations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewReservations.Size = new System.Drawing.Size(554, 614);
            this.dataGridViewReservations.TabIndex = 0;
            // 
            // columnReservationId
            // 
            this.columnReservationId.DataPropertyName = "ReservationId";
            this.columnReservationId.HeaderText = "Id";
            this.columnReservationId.Name = "columnReservationId";
            this.columnReservationId.ReadOnly = true;
            this.columnReservationId.Visible = false;
            // 
            // columnDate
            // 
            this.columnDate.DataPropertyName = "Date";
            this.columnDate.FillWeight = 80F;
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
            this.columnTeacherName.FillWeight = 95F;
            this.columnTeacherName.HeaderText = "Enseignant";
            this.columnTeacherName.Name = "columnTeacherName";
            this.columnTeacherName.ReadOnly = true;
            // 
            // columnGroupName
            // 
            this.columnGroupName.DataPropertyName = "GroupName";
            this.columnGroupName.FillWeight = 70F;
            this.columnGroupName.HeaderText = "Groupe";
            this.columnGroupName.Name = "columnGroupName";
            this.columnGroupName.ReadOnly = true;
            // 
            // columnNumberOfStudents
            // 
            this.columnNumberOfStudents.DataPropertyName = "NumberOfStudents";
            this.columnNumberOfStudents.FillWeight = 50F;
            this.columnNumberOfStudents.HeaderText = "Effectif";
            this.columnNumberOfStudents.Name = "columnNumberOfStudents";
            this.columnNumberOfStudents.ReadOnly = true;
            // 
            // columnPurpose
            // 
            this.columnPurpose.DataPropertyName = "Purpose";
            this.columnPurpose.FillWeight = 65F;
            this.columnPurpose.HeaderText = "Motif";
            this.columnPurpose.Name = "columnPurpose";
            this.columnPurpose.ReadOnly = true;
            // 
            // columnStatus
            // 
            this.columnStatus.DataPropertyName = "Status";
            this.columnStatus.FillWeight = 70F;
            this.columnStatus.HeaderText = "Statut";
            this.columnStatus.Name = "columnStatus";
            this.columnStatus.ReadOnly = true;
            // 
            // buttonCancelReservation
            // 
            this.buttonCancelReservation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonCancelReservation.Location = new System.Drawing.Point(174, 573);
            this.buttonCancelReservation.Name = "buttonCancelReservation";
            this.buttonCancelReservation.Size = new System.Drawing.Size(170, 36);
            this.buttonCancelReservation.TabIndex = 23;
            this.buttonCancelReservation.Text = "Annuler la réservation";
            this.buttonCancelReservation.UseVisualStyleBackColor = true;
            // 
            // buttonSave
            // 
            this.buttonSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonSave.Location = new System.Drawing.Point(8, 573);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(158, 36);
            this.buttonSave.TabIndex = 22;
            this.buttonSave.Text = "Réserver";
            this.buttonSave.UseVisualStyleBackColor = true;
            // 
            // panelValidation
            // 
            this.panelValidation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panelValidation.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.panelValidation.Controls.Add(this.textBoxValidation);
            this.panelValidation.Location = new System.Drawing.Point(8, 508);
            this.panelValidation.Name = "panelValidation";
            this.panelValidation.Padding = new System.Windows.Forms.Padding(5);
            this.panelValidation.Size = new System.Drawing.Size(336, 58);
            this.panelValidation.TabIndex = 21;
            // 
            // textBoxValidation
            // 
            this.textBoxValidation.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.textBoxValidation.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxValidation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxValidation.Location = new System.Drawing.Point(5, 5);
            this.textBoxValidation.Multiline = true;
            this.textBoxValidation.Name = "textBoxValidation";
            this.textBoxValidation.ReadOnly = true;
            this.textBoxValidation.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxValidation.Size = new System.Drawing.Size(326, 48);
            this.textBoxValidation.TabIndex = 0;
            // 
            // buttonCheck
            // 
            this.buttonCheck.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonCheck.Location = new System.Drawing.Point(8, 470);
            this.buttonCheck.Name = "buttonCheck";
            this.buttonCheck.Size = new System.Drawing.Size(336, 32);
            this.buttonCheck.TabIndex = 20;
            this.buttonCheck.Text = "Vérifier";
            this.buttonCheck.UseVisualStyleBackColor = true;
            // 
            // buttonNew
            // 
            this.buttonNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonNew.Location = new System.Drawing.Point(194, 10);
            this.buttonNew.Name = "buttonNew";
            this.buttonNew.Size = new System.Drawing.Size(150, 30);
            this.buttonNew.TabIndex = 19;
            this.buttonNew.Text = "Nouvelle réservation";
            this.buttonNew.UseVisualStyleBackColor = true;
            // 
            // checkedListBoxEquipments
            // 
            this.checkedListBoxEquipments.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.checkedListBoxEquipments.CheckOnClick = true;
            this.checkedListBoxEquipments.FormattingEnabled = true;
            this.checkedListBoxEquipments.Location = new System.Drawing.Point(8, 296);
            this.checkedListBoxEquipments.Name = "checkedListBoxEquipments";
            this.checkedListBoxEquipments.Size = new System.Drawing.Size(336, 50);
            this.checkedListBoxEquipments.TabIndex = 18;
            // 
            // checkBoxRecurring
            // 
            this.checkBoxRecurring.AutoSize = true;
            this.checkBoxRecurring.Location = new System.Drawing.Point(8, 351);
            this.checkBoxRecurring.Name = "checkBoxRecurring";
            this.checkBoxRecurring.Size = new System.Drawing.Size(214, 19);
            this.checkBoxRecurring.TabIndex = 19;
            this.checkBoxRecurring.Text = "Répéter chaque semaine pendant";
            this.checkBoxRecurring.UseVisualStyleBackColor = true;
            // 
            // numericUpDownRecurringWeeks
            // 
            this.numericUpDownRecurringWeeks.Enabled = false;
            this.numericUpDownRecurringWeeks.Location = new System.Drawing.Point(227, 350);
            this.numericUpDownRecurringWeeks.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.numericUpDownRecurringWeeks.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownRecurringWeeks.Name = "numericUpDownRecurringWeeks";
            this.numericUpDownRecurringWeeks.Size = new System.Drawing.Size(55, 23);
            this.numericUpDownRecurringWeeks.TabIndex = 20;
            this.numericUpDownRecurringWeeks.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelRecurringWeeks
            // 
            this.labelRecurringWeeks.AutoSize = true;
            this.labelRecurringWeeks.Location = new System.Drawing.Point(287, 354);
            this.labelRecurringWeeks.Name = "labelRecurringWeeks";
            this.labelRecurringWeeks.Size = new System.Drawing.Size(53, 15);
            this.labelRecurringWeeks.TabIndex = 21;
            this.labelRecurringWeeks.Text = "semaines";
            // 
            // labelEquipments
            // 
            this.labelEquipments.AutoSize = true;
            this.labelEquipments.Location = new System.Drawing.Point(8, 276);
            this.labelEquipments.Name = "labelEquipments";
            this.labelEquipments.Size = new System.Drawing.Size(145, 15);
            this.labelEquipments.TabIndex = 17;
            this.labelEquipments.Text = "Équipements nécessaires";
            // 
            // comboBoxPurpose
            // 
            this.comboBoxPurpose.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPurpose.FormattingEnabled = true;
            this.comboBoxPurpose.Location = new System.Drawing.Point(181, 249);
            this.comboBoxPurpose.Name = "comboBoxPurpose";
            this.comboBoxPurpose.Size = new System.Drawing.Size(163, 23);
            this.comboBoxPurpose.TabIndex = 16;
            // 
            // labelPurpose
            // 
            this.labelPurpose.AutoSize = true;
            this.labelPurpose.Location = new System.Drawing.Point(178, 229);
            this.labelPurpose.Name = "labelPurpose";
            this.labelPurpose.Size = new System.Drawing.Size(38, 15);
            this.labelPurpose.TabIndex = 15;
            this.labelPurpose.Text = "Motif";
            // 
            // numericUpDownStudents
            // 
            this.numericUpDownStudents.Location = new System.Drawing.Point(8, 249);
            this.numericUpDownStudents.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numericUpDownStudents.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownStudents.Name = "numericUpDownStudents";
            this.numericUpDownStudents.Size = new System.Drawing.Size(160, 23);
            this.numericUpDownStudents.TabIndex = 14;
            this.numericUpDownStudents.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelStudents
            // 
            this.labelStudents.AutoSize = true;
            this.labelStudents.Location = new System.Drawing.Point(8, 229);
            this.labelStudents.Name = "labelStudents";
            this.labelStudents.Size = new System.Drawing.Size(43, 15);
            this.labelStudents.TabIndex = 13;
            this.labelStudents.Text = "Effectif";
            // 
            // comboBoxGroup
            // 
            this.comboBoxGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.comboBoxGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxGroup.FormattingEnabled = true;
            this.comboBoxGroup.Location = new System.Drawing.Point(8, 202);
            this.comboBoxGroup.Name = "comboBoxGroup";
            this.comboBoxGroup.Size = new System.Drawing.Size(336, 23);
            this.comboBoxGroup.TabIndex = 12;
            // 
            // labelGroup
            // 
            this.labelGroup.AutoSize = true;
            this.labelGroup.Location = new System.Drawing.Point(8, 182);
            this.labelGroup.Name = "labelGroup";
            this.labelGroup.Size = new System.Drawing.Size(45, 15);
            this.labelGroup.TabIndex = 11;
            this.labelGroup.Text = "Groupe";
            // 
            // comboBoxTeacher
            // 
            this.comboBoxTeacher.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.comboBoxTeacher.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTeacher.FormattingEnabled = true;
            this.comboBoxTeacher.Location = new System.Drawing.Point(8, 155);
            this.comboBoxTeacher.Name = "comboBoxTeacher";
            this.comboBoxTeacher.Size = new System.Drawing.Size(336, 23);
            this.comboBoxTeacher.TabIndex = 10;
            // 
            // labelTeacher
            // 
            this.labelTeacher.AutoSize = true;
            this.labelTeacher.Location = new System.Drawing.Point(8, 135);
            this.labelTeacher.Name = "labelTeacher";
            this.labelTeacher.Size = new System.Drawing.Size(70, 15);
            this.labelTeacher.TabIndex = 9;
            this.labelTeacher.Text = "Enseignant";
            // 
            // comboBoxRoom
            // 
            this.comboBoxRoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.comboBoxRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxRoom.FormattingEnabled = true;
            this.comboBoxRoom.Location = new System.Drawing.Point(8, 108);
            this.comboBoxRoom.Name = "comboBoxRoom";
            this.comboBoxRoom.Size = new System.Drawing.Size(336, 23);
            this.comboBoxRoom.TabIndex = 8;
            // 
            // labelRoom
            // 
            this.labelRoom.AutoSize = true;
            this.labelRoom.Location = new System.Drawing.Point(8, 88);
            this.labelRoom.Name = "labelRoom";
            this.labelRoom.Size = new System.Drawing.Size(39, 15);
            this.labelRoom.TabIndex = 7;
            this.labelRoom.Text = "Salle";
            // 
            // dateTimePickerEnd
            // 
            this.dateTimePickerEnd.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePickerEnd.Location = new System.Drawing.Point(269, 61);
            this.dateTimePickerEnd.Name = "dateTimePickerEnd";
            this.dateTimePickerEnd.ShowUpDown = true;
            this.dateTimePickerEnd.Size = new System.Drawing.Size(75, 23);
            this.dateTimePickerEnd.TabIndex = 6;
            this.dateTimePickerEnd.Value = new System.DateTime(2020, 1, 1, 9, 0, 0, 0);
            // 
            // labelEnd
            // 
            this.labelEnd.AutoSize = true;
            this.labelEnd.Location = new System.Drawing.Point(266, 41);
            this.labelEnd.Name = "labelEnd";
            this.labelEnd.Size = new System.Drawing.Size(24, 15);
            this.labelEnd.TabIndex = 5;
            this.labelEnd.Text = "Fin";
            // 
            // dateTimePickerStart
            // 
            this.dateTimePickerStart.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePickerStart.Location = new System.Drawing.Point(181, 61);
            this.dateTimePickerStart.Name = "dateTimePickerStart";
            this.dateTimePickerStart.ShowUpDown = true;
            this.dateTimePickerStart.Size = new System.Drawing.Size(75, 23);
            this.dateTimePickerStart.TabIndex = 4;
            this.dateTimePickerStart.Value = new System.DateTime(2020, 1, 1, 8, 0, 0, 0);
            // 
            // labelStart
            // 
            this.labelStart.AutoSize = true;
            this.labelStart.Location = new System.Drawing.Point(178, 41);
            this.labelStart.Name = "labelStart";
            this.labelStart.Size = new System.Drawing.Size(36, 15);
            this.labelStart.TabIndex = 3;
            this.labelStart.Text = "Début";
            // 
            // dateTimePickerDate
            // 
            this.dateTimePickerDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerDate.Location = new System.Drawing.Point(8, 61);
            this.dateTimePickerDate.Name = "dateTimePickerDate";
            this.dateTimePickerDate.Size = new System.Drawing.Size(155, 23);
            this.dateTimePickerDate.TabIndex = 2;
            // 
            // labelDate
            // 
            this.labelDate.AutoSize = true;
            this.labelDate.Location = new System.Drawing.Point(8, 41);
            this.labelDate.Name = "labelDate";
            this.labelDate.Size = new System.Drawing.Size(32, 15);
            this.labelDate.TabIndex = 1;
            this.labelDate.Text = "Date";
            // 
            // labelEditorTitle
            // 
            this.labelEditorTitle.AutoSize = true;
            this.labelEditorTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.labelEditorTitle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.labelEditorTitle.Location = new System.Drawing.Point(8, 8);
            this.labelEditorTitle.Name = "labelEditorTitle";
            this.labelEditorTitle.Size = new System.Drawing.Size(164, 23);
            this.labelEditorTitle.TabIndex = 0;
            this.labelEditorTitle.Text = "Détails réservation";
            // 
            // ReservationsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Controls.Add(this.splitContainerReservations);
            this.Controls.Add(this.comboBoxFilterTeacher);
            this.Controls.Add(this.labelFilterTeacher);
            this.Controls.Add(this.comboBoxFilterStatus);
            this.Controls.Add(this.labelFilterStatus);
            this.Controls.Add(this.comboBoxFilterRoom);
            this.Controls.Add(this.labelFilterRoom);
            this.Controls.Add(this.dateTimePickerFilterTo);
            this.Controls.Add(this.labelFilterTo);
            this.Controls.Add(this.dateTimePickerFilterFrom);
            this.Controls.Add(this.labelFilterFrom);
            this.Name = "ReservationsView";
            this.Size = new System.Drawing.Size(1100, 700);
            this.splitContainerReservations.Panel1.ResumeLayout(false);
            this.splitContainerReservations.Panel2.ResumeLayout(false);
            this.splitContainerReservations.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerReservations)).EndInit();
            this.splitContainerReservations.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReservations)).EndInit();
            this.panelValidation.ResumeLayout(false);
            this.panelValidation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownStudents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRecurringWeeks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
