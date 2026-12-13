namespace SmartRoom.WinForms.Views
{
    partial class SearchView
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.DateTimePicker dateTimePickerDate;
        private System.Windows.Forms.Label labelStart;
        private System.Windows.Forms.DateTimePicker dateTimePickerStart;
        private System.Windows.Forms.Label labelEnd;
        private System.Windows.Forms.DateTimePicker dateTimePickerEnd;
        private System.Windows.Forms.Label labelStudents;
        private System.Windows.Forms.NumericUpDown numericUpDownStudents;
        private System.Windows.Forms.Label labelEquipments;
        private System.Windows.Forms.CheckedListBox checkedListBoxEquipments;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.Label labelResults;
        private System.Windows.Forms.DataGridView dataGridViewRooms;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRoomId;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRoomName;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnBuilding;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnCapacity;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnType;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnEquipmentNames;
        private System.Windows.Forms.Button buttonReserve;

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
            this.labelDate = new System.Windows.Forms.Label();
            this.dateTimePickerDate = new System.Windows.Forms.DateTimePicker();
            this.labelStart = new System.Windows.Forms.Label();
            this.dateTimePickerStart = new System.Windows.Forms.DateTimePicker();
            this.labelEnd = new System.Windows.Forms.Label();
            this.dateTimePickerEnd = new System.Windows.Forms.DateTimePicker();
            this.labelStudents = new System.Windows.Forms.Label();
            this.numericUpDownStudents = new System.Windows.Forms.NumericUpDown();
            this.labelEquipments = new System.Windows.Forms.Label();
            this.checkedListBoxEquipments = new System.Windows.Forms.CheckedListBox();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.labelResults = new System.Windows.Forms.Label();
            this.dataGridViewRooms = new System.Windows.Forms.DataGridView();
            this.columnRoomId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnRoomName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnBuilding = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnCapacity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnEquipmentNames = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonReserve = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownStudents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRooms)).BeginInit();
            this.SuspendLayout();
            // 
            // labelDate
            // 
            this.labelDate.AutoSize = true;
            this.labelDate.Location = new System.Drawing.Point(12, 12);
            this.labelDate.Name = "labelDate";
            this.labelDate.Size = new System.Drawing.Size(32, 15);
            this.labelDate.TabIndex = 0;
            this.labelDate.Text = "Date";
            // 
            // dateTimePickerDate
            // 
            this.dateTimePickerDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerDate.Location = new System.Drawing.Point(12, 34);
            this.dateTimePickerDate.Name = "dateTimePickerDate";
            this.dateTimePickerDate.Size = new System.Drawing.Size(120, 23);
            this.dateTimePickerDate.TabIndex = 1;
            // 
            // labelStart
            // 
            this.labelStart.AutoSize = true;
            this.labelStart.Location = new System.Drawing.Point(142, 12);
            this.labelStart.Name = "labelStart";
            this.labelStart.Size = new System.Drawing.Size(36, 15);
            this.labelStart.TabIndex = 2;
            this.labelStart.Text = "Début";
            // 
            // dateTimePickerStart
            // 
            this.dateTimePickerStart.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePickerStart.Location = new System.Drawing.Point(142, 34);
            this.dateTimePickerStart.Name = "dateTimePickerStart";
            this.dateTimePickerStart.ShowUpDown = true;
            this.dateTimePickerStart.Size = new System.Drawing.Size(90, 23);
            this.dateTimePickerStart.TabIndex = 3;
            this.dateTimePickerStart.Value = new System.DateTime(2020, 1, 1, 8, 0, 0, 0);
            // 
            // labelEnd
            // 
            this.labelEnd.AutoSize = true;
            this.labelEnd.Location = new System.Drawing.Point(242, 12);
            this.labelEnd.Name = "labelEnd";
            this.labelEnd.Size = new System.Drawing.Size(24, 15);
            this.labelEnd.TabIndex = 4;
            this.labelEnd.Text = "Fin";
            // 
            // dateTimePickerEnd
            // 
            this.dateTimePickerEnd.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePickerEnd.Location = new System.Drawing.Point(242, 34);
            this.dateTimePickerEnd.Name = "dateTimePickerEnd";
            this.dateTimePickerEnd.ShowUpDown = true;
            this.dateTimePickerEnd.Size = new System.Drawing.Size(90, 23);
            this.dateTimePickerEnd.TabIndex = 5;
            this.dateTimePickerEnd.Value = new System.DateTime(2020, 1, 1, 9, 0, 0, 0);
            // 
            // labelStudents
            // 
            this.labelStudents.AutoSize = true;
            this.labelStudents.Location = new System.Drawing.Point(342, 12);
            this.labelStudents.Name = "labelStudents";
            this.labelStudents.Size = new System.Drawing.Size(43, 15);
            this.labelStudents.TabIndex = 6;
            this.labelStudents.Text = "Effectif";
            // 
            // numericUpDownStudents
            // 
            this.numericUpDownStudents.Location = new System.Drawing.Point(342, 34);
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
            this.numericUpDownStudents.Size = new System.Drawing.Size(90, 23);
            this.numericUpDownStudents.TabIndex = 7;
            this.numericUpDownStudents.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelEquipments
            // 
            this.labelEquipments.AutoSize = true;
            this.labelEquipments.Location = new System.Drawing.Point(452, 12);
            this.labelEquipments.Name = "labelEquipments";
            this.labelEquipments.Size = new System.Drawing.Size(145, 15);
            this.labelEquipments.TabIndex = 8;
            this.labelEquipments.Text = "Équipements nécessaires";
            // 
            // checkedListBoxEquipments
            // 
            this.checkedListBoxEquipments.CheckOnClick = true;
            this.checkedListBoxEquipments.FormattingEnabled = true;
            this.checkedListBoxEquipments.Location = new System.Drawing.Point(452, 34);
            this.checkedListBoxEquipments.Name = "checkedListBoxEquipments";
            this.checkedListBoxEquipments.Size = new System.Drawing.Size(250, 76);
            this.checkedListBoxEquipments.TabIndex = 9;
            // 
            // buttonSearch
            // 
            this.buttonSearch.Location = new System.Drawing.Point(720, 48);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(145, 36);
            this.buttonSearch.TabIndex = 10;
            this.buttonSearch.Text = "Rechercher";
            this.buttonSearch.UseVisualStyleBackColor = true;
            // 
            // labelResults
            // 
            this.labelResults.AutoSize = true;
            this.labelResults.Location = new System.Drawing.Point(12, 121);
            this.labelResults.Name = "labelResults";
            this.labelResults.Size = new System.Drawing.Size(157, 15);
            this.labelResults.TabIndex = 11;
            this.labelResults.Text = "Définissez vos critères puis recherchez.";
            // 
            // dataGridViewRooms
            // 
            this.dataGridViewRooms.AllowUserToAddRows = false;
            this.dataGridViewRooms.AllowUserToDeleteRows = false;
            this.dataGridViewRooms.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewRooms.AutoGenerateColumns = false;
            this.dataGridViewRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRooms.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnRoomId,
            this.columnRoomName,
            this.columnBuilding,
            this.columnCapacity,
            this.columnType,
            this.columnEquipmentNames});
            this.dataGridViewRooms.Location = new System.Drawing.Point(12, 145);
            this.dataGridViewRooms.MultiSelect = false;
            this.dataGridViewRooms.Name = "dataGridViewRooms";
            this.dataGridViewRooms.ReadOnly = true;
            this.dataGridViewRooms.RowHeadersVisible = false;
            this.dataGridViewRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewRooms.Size = new System.Drawing.Size(1076, 482);
            this.dataGridViewRooms.TabIndex = 12;
            // 
            // columnRoomId
            // 
            this.columnRoomId.DataPropertyName = "RoomId";
            this.columnRoomId.HeaderText = "Id";
            this.columnRoomId.Name = "columnRoomId";
            this.columnRoomId.ReadOnly = true;
            this.columnRoomId.Visible = false;
            // 
            // columnRoomName
            // 
            this.columnRoomName.DataPropertyName = "Name";
            this.columnRoomName.FillWeight = 100F;
            this.columnRoomName.HeaderText = "Salle";
            this.columnRoomName.Name = "columnRoomName";
            this.columnRoomName.ReadOnly = true;
            // 
            // columnBuilding
            // 
            this.columnBuilding.DataPropertyName = "Building";
            this.columnBuilding.FillWeight = 80F;
            this.columnBuilding.HeaderText = "Bâtiment";
            this.columnBuilding.Name = "columnBuilding";
            this.columnBuilding.ReadOnly = true;
            // 
            // columnCapacity
            // 
            this.columnCapacity.DataPropertyName = "Capacity";
            this.columnCapacity.FillWeight = 60F;
            this.columnCapacity.HeaderText = "Capacité";
            this.columnCapacity.Name = "columnCapacity";
            this.columnCapacity.ReadOnly = true;
            // 
            // columnType
            // 
            this.columnType.DataPropertyName = "Type";
            this.columnType.FillWeight = 80F;
            this.columnType.HeaderText = "Type";
            this.columnType.Name = "columnType";
            this.columnType.ReadOnly = true;
            // 
            // columnEquipmentNames
            // 
            this.columnEquipmentNames.DataPropertyName = "EquipmentNames";
            this.columnEquipmentNames.FillWeight = 150F;
            this.columnEquipmentNames.HeaderText = "Équipements";
            this.columnEquipmentNames.Name = "columnEquipmentNames";
            this.columnEquipmentNames.ReadOnly = true;
            // 
            // buttonReserve
            // 
            this.buttonReserve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonReserve.Location = new System.Drawing.Point(870, 642);
            this.buttonReserve.Name = "buttonReserve";
            this.buttonReserve.Size = new System.Drawing.Size(218, 38);
            this.buttonReserve.TabIndex = 13;
            this.buttonReserve.Text = "Réserver cette salle";
            this.buttonReserve.UseVisualStyleBackColor = true;
            // 
            // SearchView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Controls.Add(this.buttonReserve);
            this.Controls.Add(this.dataGridViewRooms);
            this.Controls.Add(this.labelResults);
            this.Controls.Add(this.buttonSearch);
            this.Controls.Add(this.checkedListBoxEquipments);
            this.Controls.Add(this.labelEquipments);
            this.Controls.Add(this.numericUpDownStudents);
            this.Controls.Add(this.labelStudents);
            this.Controls.Add(this.dateTimePickerEnd);
            this.Controls.Add(this.labelEnd);
            this.Controls.Add(this.dateTimePickerStart);
            this.Controls.Add(this.labelStart);
            this.Controls.Add(this.dateTimePickerDate);
            this.Controls.Add(this.labelDate);
            this.Name = "SearchView";
            this.Size = new System.Drawing.Size(1100, 700);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownStudents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRooms)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
