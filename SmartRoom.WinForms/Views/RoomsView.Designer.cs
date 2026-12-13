namespace SmartRoom.WinForms.Views
{
    partial class RoomsView
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitContainerRooms;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.DataGridView dataGridViewRooms;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRoomId;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRoomName;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRoomType;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnBuilding;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnCapacity;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnEquipments;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnActive;
        private System.Windows.Forms.Label labelEditTitle;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelType;
        private System.Windows.Forms.ComboBox comboBoxType;
        private System.Windows.Forms.Label labelTypeHint;
        private System.Windows.Forms.Label labelBuilding;
        private System.Windows.Forms.TextBox textBoxBuilding;
        private System.Windows.Forms.Label labelCapacity;
        private System.Windows.Forms.NumericUpDown numericUpDownCapacity;
        private System.Windows.Forms.CheckBox checkBoxAmphitheatre;
        private System.Windows.Forms.Label labelComputers;
        private System.Windows.Forms.NumericUpDown numericUpDownComputers;
        private System.Windows.Forms.Label labelSpecialty;
        private System.Windows.Forms.TextBox textBoxSpecialty;
        private System.Windows.Forms.Label labelEquipments;
        private System.Windows.Forms.CheckedListBox checkedListBoxEquipments;
        private System.Windows.Forms.Button buttonNew;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonActivate;
        private System.Windows.Forms.Button buttonDeactivate;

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
            this.splitContainerRooms = new System.Windows.Forms.SplitContainer();
            this.dataGridViewRooms = new System.Windows.Forms.DataGridView();
            this.columnRoomId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnRoomName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnRoomType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnBuilding = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnCapacity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnEquipments = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.labelSearch = new System.Windows.Forms.Label();
            this.buttonDeactivate = new System.Windows.Forms.Button();
            this.buttonActivate = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonNew = new System.Windows.Forms.Button();
            this.checkedListBoxEquipments = new System.Windows.Forms.CheckedListBox();
            this.labelEquipments = new System.Windows.Forms.Label();
            this.textBoxSpecialty = new System.Windows.Forms.TextBox();
            this.labelSpecialty = new System.Windows.Forms.Label();
            this.numericUpDownComputers = new System.Windows.Forms.NumericUpDown();
            this.labelComputers = new System.Windows.Forms.Label();
            this.checkBoxAmphitheatre = new System.Windows.Forms.CheckBox();
            this.numericUpDownCapacity = new System.Windows.Forms.NumericUpDown();
            this.labelCapacity = new System.Windows.Forms.Label();
            this.textBoxBuilding = new System.Windows.Forms.TextBox();
            this.labelBuilding = new System.Windows.Forms.Label();
            this.labelTypeHint = new System.Windows.Forms.Label();
            this.comboBoxType = new System.Windows.Forms.ComboBox();
            this.labelType = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.labelName = new System.Windows.Forms.Label();
            this.labelEditTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerRooms)).BeginInit();
            this.splitContainerRooms.Panel1.SuspendLayout();
            this.splitContainerRooms.Panel2.SuspendLayout();
            this.splitContainerRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRooms)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownComputers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCapacity)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainerRooms
            // 
            this.splitContainerRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerRooms.Location = new System.Drawing.Point(0, 0);
            this.splitContainerRooms.Name = "splitContainerRooms";
            // 
            // splitContainerRooms.Panel1
            // 
            this.splitContainerRooms.Panel1.Controls.Add(this.dataGridViewRooms);
            this.splitContainerRooms.Panel1.Controls.Add(this.textBoxSearch);
            this.splitContainerRooms.Panel1.Controls.Add(this.labelSearch);
            this.splitContainerRooms.Panel1.Padding = new System.Windows.Forms.Padding(12);
            // 
            // splitContainerRooms.Panel2
            // 
            this.splitContainerRooms.Panel2.Controls.Add(this.buttonDeactivate);
            this.splitContainerRooms.Panel2.Controls.Add(this.buttonActivate);
            this.splitContainerRooms.Panel2.Controls.Add(this.buttonCancel);
            this.splitContainerRooms.Panel2.Controls.Add(this.buttonDelete);
            this.splitContainerRooms.Panel2.Controls.Add(this.buttonSave);
            this.splitContainerRooms.Panel2.Controls.Add(this.buttonNew);
            this.splitContainerRooms.Panel2.Controls.Add(this.checkedListBoxEquipments);
            this.splitContainerRooms.Panel2.Controls.Add(this.labelEquipments);
            this.splitContainerRooms.Panel2.Controls.Add(this.textBoxSpecialty);
            this.splitContainerRooms.Panel2.Controls.Add(this.labelSpecialty);
            this.splitContainerRooms.Panel2.Controls.Add(this.numericUpDownComputers);
            this.splitContainerRooms.Panel2.Controls.Add(this.labelComputers);
            this.splitContainerRooms.Panel2.Controls.Add(this.checkBoxAmphitheatre);
            this.splitContainerRooms.Panel2.Controls.Add(this.numericUpDownCapacity);
            this.splitContainerRooms.Panel2.Controls.Add(this.labelCapacity);
            this.splitContainerRooms.Panel2.Controls.Add(this.textBoxBuilding);
            this.splitContainerRooms.Panel2.Controls.Add(this.labelBuilding);
            this.splitContainerRooms.Panel2.Controls.Add(this.labelTypeHint);
            this.splitContainerRooms.Panel2.Controls.Add(this.comboBoxType);
            this.splitContainerRooms.Panel2.Controls.Add(this.labelType);
            this.splitContainerRooms.Panel2.Controls.Add(this.textBoxName);
            this.splitContainerRooms.Panel2.Controls.Add(this.labelName);
            this.splitContainerRooms.Panel2.Controls.Add(this.labelEditTitle);
            this.splitContainerRooms.Panel2.Padding = new System.Windows.Forms.Padding(12);
            this.splitContainerRooms.Size = new System.Drawing.Size(1100, 650);
            this.splitContainerRooms.SplitterDistance = 560;
            this.splitContainerRooms.TabIndex = 0;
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
            this.columnRoomType,
            this.columnBuilding,
            this.columnCapacity,
            this.columnEquipments,
            this.columnActive});
            this.dataGridViewRooms.Location = new System.Drawing.Point(12, 72);
            this.dataGridViewRooms.MultiSelect = false;
            this.dataGridViewRooms.Name = "dataGridViewRooms";
            this.dataGridViewRooms.ReadOnly = true;
            this.dataGridViewRooms.RowHeadersVisible = false;
            this.dataGridViewRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewRooms.Size = new System.Drawing.Size(536, 566);
            this.dataGridViewRooms.TabIndex = 2;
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
            this.columnRoomName.FillWeight = 90F;
            this.columnRoomName.HeaderText = "Nom";
            this.columnRoomName.Name = "columnRoomName";
            this.columnRoomName.ReadOnly = true;
            // 
            // columnRoomType
            // 
            this.columnRoomType.DataPropertyName = "Type";
            this.columnRoomType.FillWeight = 90F;
            this.columnRoomType.HeaderText = "Type";
            this.columnRoomType.Name = "columnRoomType";
            this.columnRoomType.ReadOnly = true;
            // 
            // columnBuilding
            // 
            this.columnBuilding.DataPropertyName = "Building";
            this.columnBuilding.FillWeight = 65F;
            this.columnBuilding.HeaderText = "Bâtiment";
            this.columnBuilding.Name = "columnBuilding";
            this.columnBuilding.ReadOnly = true;
            // 
            // columnCapacity
            // 
            this.columnCapacity.DataPropertyName = "Capacity";
            this.columnCapacity.FillWeight = 45F;
            this.columnCapacity.HeaderText = "Capacité";
            this.columnCapacity.Name = "columnCapacity";
            this.columnCapacity.ReadOnly = true;
            // 
            // columnEquipments
            // 
            this.columnEquipments.DataPropertyName = "EquipmentNames";
            this.columnEquipments.FillWeight = 120F;
            this.columnEquipments.HeaderText = "Équipements";
            this.columnEquipments.Name = "columnEquipments";
            this.columnEquipments.ReadOnly = true;
            // 
            // columnActive
            // 
            this.columnActive.DataPropertyName = "ActiveLabel";
            this.columnActive.FillWeight = 40F;
            this.columnActive.HeaderText = "Active";
            this.columnActive.Name = "columnActive";
            this.columnActive.ReadOnly = true;
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxSearch.Location = new System.Drawing.Point(12, 39);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(536, 23);
            this.textBoxSearch.TabIndex = 1;
            // 
            // labelSearch
            // 
            this.labelSearch.AutoSize = true;
            this.labelSearch.Location = new System.Drawing.Point(12, 17);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Size = new System.Drawing.Size(79, 15);
            this.labelSearch.TabIndex = 0;
            this.labelSearch.Text = "Rechercher";
            // 
            // buttonDeactivate
            // 
            this.buttonDeactivate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonDeactivate.Location = new System.Drawing.Point(174, 590);
            this.buttonDeactivate.Name = "buttonDeactivate";
            this.buttonDeactivate.Size = new System.Drawing.Size(150, 34);
            this.buttonDeactivate.TabIndex = 22;
            this.buttonDeactivate.Text = "Désactiver";
            this.buttonDeactivate.UseVisualStyleBackColor = true;
            // 
            // buttonActivate
            // 
            this.buttonActivate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonActivate.Location = new System.Drawing.Point(16, 590);
            this.buttonActivate.Name = "buttonActivate";
            this.buttonActivate.Size = new System.Drawing.Size(150, 34);
            this.buttonActivate.TabIndex = 21;
            this.buttonActivate.Text = "Activer";
            this.buttonActivate.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            this.buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonCancel.Location = new System.Drawing.Point(174, 548);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(150, 34);
            this.buttonCancel.TabIndex = 20;
            this.buttonCancel.Text = "Annuler";
            this.buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonDelete
            // 
            this.buttonDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonDelete.Location = new System.Drawing.Point(16, 548);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(150, 34);
            this.buttonDelete.TabIndex = 19;
            this.buttonDelete.Text = "Supprimer";
            this.buttonDelete.UseVisualStyleBackColor = true;
            // 
            // buttonSave
            // 
            this.buttonSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonSave.Location = new System.Drawing.Point(174, 506);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(150, 34);
            this.buttonSave.TabIndex = 18;
            this.buttonSave.Text = "Enregistrer";
            this.buttonSave.UseVisualStyleBackColor = true;
            // 
            // buttonNew
            // 
            this.buttonNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonNew.Location = new System.Drawing.Point(16, 506);
            this.buttonNew.Name = "buttonNew";
            this.buttonNew.Size = new System.Drawing.Size(150, 34);
            this.buttonNew.TabIndex = 17;
            this.buttonNew.Text = "Nouveau";
            this.buttonNew.UseVisualStyleBackColor = true;
            // 
            // checkedListBoxEquipments
            // 
            this.checkedListBoxEquipments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.checkedListBoxEquipments.FormattingEnabled = true;
            this.checkedListBoxEquipments.Location = new System.Drawing.Point(16, 422);
            this.checkedListBoxEquipments.Name = "checkedListBoxEquipments";
            this.checkedListBoxEquipments.Size = new System.Drawing.Size(308, 76);
            this.checkedListBoxEquipments.TabIndex = 16;
            // 
            // labelEquipments
            // 
            this.labelEquipments.AutoSize = true;
            this.labelEquipments.Location = new System.Drawing.Point(13, 402);
            this.labelEquipments.Name = "labelEquipments";
            this.labelEquipments.Size = new System.Drawing.Size(77, 15);
            this.labelEquipments.TabIndex = 15;
            this.labelEquipments.Text = "Équipements";
            // 
            // textBoxSpecialty
            // 
            this.textBoxSpecialty.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxSpecialty.Location = new System.Drawing.Point(16, 374);
            this.textBoxSpecialty.MaxLength = 50;
            this.textBoxSpecialty.Name = "textBoxSpecialty";
            this.textBoxSpecialty.Size = new System.Drawing.Size(308, 23);
            this.textBoxSpecialty.TabIndex = 14;
            this.textBoxSpecialty.Visible = false;
            // 
            // labelSpecialty
            // 
            this.labelSpecialty.AutoSize = true;
            this.labelSpecialty.Location = new System.Drawing.Point(13, 354);
            this.labelSpecialty.Name = "labelSpecialty";
            this.labelSpecialty.Size = new System.Drawing.Size(62, 15);
            this.labelSpecialty.TabIndex = 13;
            this.labelSpecialty.Text = "Spécialité";
            this.labelSpecialty.Visible = false;
            // 
            // numericUpDownComputers
            // 
            this.numericUpDownComputers.Location = new System.Drawing.Point(16, 326);
            this.numericUpDownComputers.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numericUpDownComputers.Name = "numericUpDownComputers";
            this.numericUpDownComputers.Size = new System.Drawing.Size(120, 23);
            this.numericUpDownComputers.TabIndex = 12;
            this.numericUpDownComputers.Visible = false;
            // 
            // labelComputers
            // 
            this.labelComputers.AutoSize = true;
            this.labelComputers.Location = new System.Drawing.Point(13, 306);
            this.labelComputers.Name = "labelComputers";
            this.labelComputers.Size = new System.Drawing.Size(136, 15);
            this.labelComputers.TabIndex = 11;
            this.labelComputers.Text = "Nombre d'ordinateurs";
            this.labelComputers.Visible = false;
            // 
            // checkBoxAmphitheatre
            // 
            this.checkBoxAmphitheatre.AutoSize = true;
            this.checkBoxAmphitheatre.Location = new System.Drawing.Point(16, 281);
            this.checkBoxAmphitheatre.Name = "checkBoxAmphitheatre";
            this.checkBoxAmphitheatre.Size = new System.Drawing.Size(102, 19);
            this.checkBoxAmphitheatre.TabIndex = 10;
            this.checkBoxAmphitheatre.Text = "Amphithéâtre";
            this.checkBoxAmphitheatre.UseVisualStyleBackColor = true;
            // 
            // numericUpDownCapacity
            // 
            this.numericUpDownCapacity.Location = new System.Drawing.Point(16, 255);
            this.numericUpDownCapacity.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numericUpDownCapacity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownCapacity.Name = "numericUpDownCapacity";
            this.numericUpDownCapacity.Size = new System.Drawing.Size(120, 23);
            this.numericUpDownCapacity.TabIndex = 9;
            this.numericUpDownCapacity.Value = new decimal(new int[] {
            40,
            0,
            0,
            0});
            // 
            // labelCapacity
            // 
            this.labelCapacity.AutoSize = true;
            this.labelCapacity.Location = new System.Drawing.Point(13, 235);
            this.labelCapacity.Name = "labelCapacity";
            this.labelCapacity.Size = new System.Drawing.Size(56, 15);
            this.labelCapacity.TabIndex = 8;
            this.labelCapacity.Text = "Capacité";
            // 
            // textBoxBuilding
            // 
            this.textBoxBuilding.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxBuilding.Location = new System.Drawing.Point(16, 207);
            this.textBoxBuilding.MaxLength = 30;
            this.textBoxBuilding.Name = "textBoxBuilding";
            this.textBoxBuilding.Size = new System.Drawing.Size(308, 23);
            this.textBoxBuilding.TabIndex = 7;
            // 
            // labelBuilding
            // 
            this.labelBuilding.AutoSize = true;
            this.labelBuilding.Location = new System.Drawing.Point(13, 187);
            this.labelBuilding.Name = "labelBuilding";
            this.labelBuilding.Size = new System.Drawing.Size(62, 15);
            this.labelBuilding.TabIndex = 6;
            this.labelBuilding.Text = "Bâtiment";
            // 
            // labelTypeHint
            // 
            this.labelTypeHint.AutoSize = true;
            this.labelTypeHint.ForeColor = System.Drawing.Color.Gray;
            this.labelTypeHint.Location = new System.Drawing.Point(167, 162);
            this.labelTypeHint.Name = "labelTypeHint";
            this.labelTypeHint.Size = new System.Drawing.Size(159, 15);
            this.labelTypeHint.TabIndex = 5;
            this.labelTypeHint.Text = "Type non modifiable après création";
            this.labelTypeHint.Visible = false;
            // 
            // comboBoxType
            // 
            this.comboBoxType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxType.FormattingEnabled = true;
            this.comboBoxType.Items.AddRange(new object[] {
            "Salle de cours",
            "Laboratoire"});
            this.comboBoxType.Location = new System.Drawing.Point(16, 159);
            this.comboBoxType.Name = "comboBoxType";
            this.comboBoxType.Size = new System.Drawing.Size(145, 23);
            this.comboBoxType.TabIndex = 4;
            // 
            // labelType
            // 
            this.labelType.AutoSize = true;
            this.labelType.Location = new System.Drawing.Point(13, 139);
            this.labelType.Name = "labelType";
            this.labelType.Size = new System.Drawing.Size(33, 15);
            this.labelType.TabIndex = 3;
            this.labelType.Text = "Type";
            // 
            // textBoxName
            // 
            this.textBoxName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxName.Location = new System.Drawing.Point(16, 111);
            this.textBoxName.MaxLength = 50;
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(308, 23);
            this.textBoxName.TabIndex = 2;
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(13, 91);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(37, 15);
            this.labelName.TabIndex = 1;
            this.labelName.Text = "Nom";
            // 
            // labelEditTitle
            // 
            this.labelEditTitle.AutoSize = true;
            this.labelEditTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.labelEditTitle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.labelEditTitle.Location = new System.Drawing.Point(12, 22);
            this.labelEditTitle.Name = "labelEditTitle";
            this.labelEditTitle.Size = new System.Drawing.Size(137, 23);
            this.labelEditTitle.TabIndex = 0;
            this.labelEditTitle.Text = "Détails de salle";
            // 
            // RoomsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Controls.Add(this.splitContainerRooms);
            this.Name = "RoomsView";
            this.Size = new System.Drawing.Size(1100, 650);
            this.splitContainerRooms.Panel1.ResumeLayout(false);
            this.splitContainerRooms.Panel1.PerformLayout();
            this.splitContainerRooms.Panel2.ResumeLayout(false);
            this.splitContainerRooms.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerRooms)).EndInit();
            this.splitContainerRooms.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRooms)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownComputers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCapacity)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
