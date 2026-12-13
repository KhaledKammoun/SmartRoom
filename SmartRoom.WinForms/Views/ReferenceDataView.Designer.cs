namespace SmartRoom.WinForms.Views
{
    partial class ReferenceDataView
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitContainerReference;
        private System.Windows.Forms.TabControl tabControlReference;
        private System.Windows.Forms.TabPage tabPageDepartments;
        private System.Windows.Forms.TabPage tabPageGroups;
        private System.Windows.Forms.TabPage tabPageEquipments;
        private System.Windows.Forms.Label labelSearchDepartments;
        private System.Windows.Forms.TextBox textBoxSearchDepartments;
        private System.Windows.Forms.DataGridView dataGridViewDepartments;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnDepartmentId;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnDepartmentName;
        private System.Windows.Forms.Label labelSearchGroups;
        private System.Windows.Forms.TextBox textBoxSearchGroups;
        private System.Windows.Forms.DataGridView dataGridViewGroups;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnGroupId;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnGroupName;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnGroupSize;
        private System.Windows.Forms.Label labelSearchEquipments;
        private System.Windows.Forms.TextBox textBoxSearchEquipments;
        private System.Windows.Forms.DataGridView dataGridViewEquipments;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnEquipmentId;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnEquipmentName;
        private System.Windows.Forms.Label labelEditTitle;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelSize;
        private System.Windows.Forms.NumericUpDown numericUpDownSize;
        private System.Windows.Forms.Button buttonNew;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonCancel;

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
            this.splitContainerReference = new System.Windows.Forms.SplitContainer();
            this.tabControlReference = new System.Windows.Forms.TabControl();
            this.tabPageDepartments = new System.Windows.Forms.TabPage();
            this.dataGridViewDepartments = new System.Windows.Forms.DataGridView();
            this.columnDepartmentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnDepartmentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBoxSearchDepartments = new System.Windows.Forms.TextBox();
            this.labelSearchDepartments = new System.Windows.Forms.Label();
            this.tabPageGroups = new System.Windows.Forms.TabPage();
            this.dataGridViewGroups = new System.Windows.Forms.DataGridView();
            this.columnGroupId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnGroupName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnGroupSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBoxSearchGroups = new System.Windows.Forms.TextBox();
            this.labelSearchGroups = new System.Windows.Forms.Label();
            this.tabPageEquipments = new System.Windows.Forms.TabPage();
            this.dataGridViewEquipments = new System.Windows.Forms.DataGridView();
            this.columnEquipmentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnEquipmentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBoxSearchEquipments = new System.Windows.Forms.TextBox();
            this.labelSearchEquipments = new System.Windows.Forms.Label();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonNew = new System.Windows.Forms.Button();
            this.numericUpDownSize = new System.Windows.Forms.NumericUpDown();
            this.labelSize = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.labelName = new System.Windows.Forms.Label();
            this.labelEditTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerReference)).BeginInit();
            this.splitContainerReference.Panel1.SuspendLayout();
            this.splitContainerReference.Panel2.SuspendLayout();
            this.splitContainerReference.SuspendLayout();
            this.tabControlReference.SuspendLayout();
            this.tabPageDepartments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDepartments)).BeginInit();
            this.tabPageGroups.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewGroups)).BeginInit();
            this.tabPageEquipments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEquipments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSize)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainerReference
            // 
            this.splitContainerReference.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerReference.Location = new System.Drawing.Point(0, 0);
            this.splitContainerReference.Name = "splitContainerReference";
            // 
            // splitContainerReference.Panel1
            // 
            this.splitContainerReference.Panel1.Controls.Add(this.tabControlReference);
            this.splitContainerReference.Panel1.Padding = new System.Windows.Forms.Padding(12);
            // 
            // splitContainerReference.Panel2
            // 
            this.splitContainerReference.Panel2.Controls.Add(this.buttonCancel);
            this.splitContainerReference.Panel2.Controls.Add(this.buttonDelete);
            this.splitContainerReference.Panel2.Controls.Add(this.buttonSave);
            this.splitContainerReference.Panel2.Controls.Add(this.buttonNew);
            this.splitContainerReference.Panel2.Controls.Add(this.numericUpDownSize);
            this.splitContainerReference.Panel2.Controls.Add(this.labelSize);
            this.splitContainerReference.Panel2.Controls.Add(this.textBoxName);
            this.splitContainerReference.Panel2.Controls.Add(this.labelName);
            this.splitContainerReference.Panel2.Controls.Add(this.labelEditTitle);
            this.splitContainerReference.Panel2.Padding = new System.Windows.Forms.Padding(12);
            this.splitContainerReference.Size = new System.Drawing.Size(1100, 650);
            this.splitContainerReference.SplitterDistance = 560;
            this.splitContainerReference.TabIndex = 0;
            // 
            // tabControlReference
            // 
            this.tabControlReference.Controls.Add(this.tabPageDepartments);
            this.tabControlReference.Controls.Add(this.tabPageGroups);
            this.tabControlReference.Controls.Add(this.tabPageEquipments);
            this.tabControlReference.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlReference.Location = new System.Drawing.Point(12, 12);
            this.tabControlReference.Name = "tabControlReference";
            this.tabControlReference.SelectedIndex = 0;
            this.tabControlReference.Size = new System.Drawing.Size(536, 626);
            this.tabControlReference.TabIndex = 0;
            // 
            // tabPageDepartments
            // 
            this.tabPageDepartments.Controls.Add(this.dataGridViewDepartments);
            this.tabPageDepartments.Controls.Add(this.textBoxSearchDepartments);
            this.tabPageDepartments.Controls.Add(this.labelSearchDepartments);
            this.tabPageDepartments.Location = new System.Drawing.Point(4, 24);
            this.tabPageDepartments.Name = "tabPageDepartments";
            this.tabPageDepartments.Padding = new System.Windows.Forms.Padding(8);
            this.tabPageDepartments.Size = new System.Drawing.Size(528, 598);
            this.tabPageDepartments.TabIndex = 0;
            this.tabPageDepartments.Text = "Départements";
            this.tabPageDepartments.UseVisualStyleBackColor = true;
            // 
            // dataGridViewDepartments
            // 
            this.dataGridViewDepartments.AllowUserToAddRows = false;
            this.dataGridViewDepartments.AllowUserToDeleteRows = false;
            this.dataGridViewDepartments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewDepartments.AutoGenerateColumns = false;
            this.dataGridViewDepartments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDepartments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnDepartmentId,
            this.columnDepartmentName});
            this.dataGridViewDepartments.Location = new System.Drawing.Point(8, 70);
            this.dataGridViewDepartments.MultiSelect = false;
            this.dataGridViewDepartments.Name = "dataGridViewDepartments";
            this.dataGridViewDepartments.ReadOnly = true;
            this.dataGridViewDepartments.RowHeadersVisible = false;
            this.dataGridViewDepartments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewDepartments.Size = new System.Drawing.Size(512, 520);
            this.dataGridViewDepartments.TabIndex = 2;
            // 
            // columnDepartmentId
            // 
            this.columnDepartmentId.DataPropertyName = "Id";
            this.columnDepartmentId.HeaderText = "Id";
            this.columnDepartmentId.Name = "columnDepartmentId";
            this.columnDepartmentId.ReadOnly = true;
            this.columnDepartmentId.Visible = false;
            // 
            // columnDepartmentName
            // 
            this.columnDepartmentName.DataPropertyName = "Name";
            this.columnDepartmentName.HeaderText = "Nom";
            this.columnDepartmentName.Name = "columnDepartmentName";
            this.columnDepartmentName.ReadOnly = true;
            // 
            // textBoxSearchDepartments
            // 
            this.textBoxSearchDepartments.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxSearchDepartments.Location = new System.Drawing.Point(8, 39);
            this.textBoxSearchDepartments.Name = "textBoxSearchDepartments";
            this.textBoxSearchDepartments.Size = new System.Drawing.Size(512, 23);
            this.textBoxSearchDepartments.TabIndex = 1;
            // 
            // labelSearchDepartments
            // 
            this.labelSearchDepartments.AutoSize = true;
            this.labelSearchDepartments.Location = new System.Drawing.Point(8, 17);
            this.labelSearchDepartments.Name = "labelSearchDepartments";
            this.labelSearchDepartments.Size = new System.Drawing.Size(79, 15);
            this.labelSearchDepartments.TabIndex = 0;
            this.labelSearchDepartments.Text = "Rechercher";
            // 
            // tabPageGroups
            // 
            this.tabPageGroups.Controls.Add(this.dataGridViewGroups);
            this.tabPageGroups.Controls.Add(this.textBoxSearchGroups);
            this.tabPageGroups.Controls.Add(this.labelSearchGroups);
            this.tabPageGroups.Location = new System.Drawing.Point(4, 24);
            this.tabPageGroups.Name = "tabPageGroups";
            this.tabPageGroups.Padding = new System.Windows.Forms.Padding(8);
            this.tabPageGroups.Size = new System.Drawing.Size(528, 598);
            this.tabPageGroups.TabIndex = 1;
            this.tabPageGroups.Text = "Groupes d'étudiants";
            this.tabPageGroups.UseVisualStyleBackColor = true;
            // 
            // dataGridViewGroups
            // 
            this.dataGridViewGroups.AllowUserToAddRows = false;
            this.dataGridViewGroups.AllowUserToDeleteRows = false;
            this.dataGridViewGroups.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewGroups.AutoGenerateColumns = false;
            this.dataGridViewGroups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewGroups.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnGroupId,
            this.columnGroupName,
            this.columnGroupSize});
            this.dataGridViewGroups.Location = new System.Drawing.Point(8, 70);
            this.dataGridViewGroups.MultiSelect = false;
            this.dataGridViewGroups.Name = "dataGridViewGroups";
            this.dataGridViewGroups.ReadOnly = true;
            this.dataGridViewGroups.RowHeadersVisible = false;
            this.dataGridViewGroups.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewGroups.Size = new System.Drawing.Size(512, 520);
            this.dataGridViewGroups.TabIndex = 2;
            // 
            // columnGroupId
            // 
            this.columnGroupId.DataPropertyName = "Id";
            this.columnGroupId.HeaderText = "Id";
            this.columnGroupId.Name = "columnGroupId";
            this.columnGroupId.ReadOnly = true;
            this.columnGroupId.Visible = false;
            // 
            // columnGroupName
            // 
            this.columnGroupName.DataPropertyName = "Name";
            this.columnGroupName.HeaderText = "Nom";
            this.columnGroupName.Name = "columnGroupName";
            this.columnGroupName.ReadOnly = true;
            // 
            // columnGroupSize
            // 
            this.columnGroupSize.DataPropertyName = "Size";
            this.columnGroupSize.HeaderText = "Effectif";
            this.columnGroupSize.Name = "columnGroupSize";
            this.columnGroupSize.ReadOnly = true;
            // 
            // textBoxSearchGroups
            // 
            this.textBoxSearchGroups.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxSearchGroups.Location = new System.Drawing.Point(8, 39);
            this.textBoxSearchGroups.Name = "textBoxSearchGroups";
            this.textBoxSearchGroups.Size = new System.Drawing.Size(512, 23);
            this.textBoxSearchGroups.TabIndex = 1;
            // 
            // labelSearchGroups
            // 
            this.labelSearchGroups.AutoSize = true;
            this.labelSearchGroups.Location = new System.Drawing.Point(8, 17);
            this.labelSearchGroups.Name = "labelSearchGroups";
            this.labelSearchGroups.Size = new System.Drawing.Size(79, 15);
            this.labelSearchGroups.TabIndex = 0;
            this.labelSearchGroups.Text = "Rechercher";
            // 
            // tabPageEquipments
            // 
            this.tabPageEquipments.Controls.Add(this.dataGridViewEquipments);
            this.tabPageEquipments.Controls.Add(this.textBoxSearchEquipments);
            this.tabPageEquipments.Controls.Add(this.labelSearchEquipments);
            this.tabPageEquipments.Location = new System.Drawing.Point(4, 24);
            this.tabPageEquipments.Name = "tabPageEquipments";
            this.tabPageEquipments.Padding = new System.Windows.Forms.Padding(8);
            this.tabPageEquipments.Size = new System.Drawing.Size(528, 598);
            this.tabPageEquipments.TabIndex = 2;
            this.tabPageEquipments.Text = "Équipements";
            this.tabPageEquipments.UseVisualStyleBackColor = true;
            // 
            // dataGridViewEquipments
            // 
            this.dataGridViewEquipments.AllowUserToAddRows = false;
            this.dataGridViewEquipments.AllowUserToDeleteRows = false;
            this.dataGridViewEquipments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewEquipments.AutoGenerateColumns = false;
            this.dataGridViewEquipments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEquipments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnEquipmentId,
            this.columnEquipmentName});
            this.dataGridViewEquipments.Location = new System.Drawing.Point(8, 70);
            this.dataGridViewEquipments.MultiSelect = false;
            this.dataGridViewEquipments.Name = "dataGridViewEquipments";
            this.dataGridViewEquipments.ReadOnly = true;
            this.dataGridViewEquipments.RowHeadersVisible = false;
            this.dataGridViewEquipments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewEquipments.Size = new System.Drawing.Size(512, 520);
            this.dataGridViewEquipments.TabIndex = 2;
            // 
            // columnEquipmentId
            // 
            this.columnEquipmentId.DataPropertyName = "Id";
            this.columnEquipmentId.HeaderText = "Id";
            this.columnEquipmentId.Name = "columnEquipmentId";
            this.columnEquipmentId.ReadOnly = true;
            this.columnEquipmentId.Visible = false;
            // 
            // columnEquipmentName
            // 
            this.columnEquipmentName.DataPropertyName = "Name";
            this.columnEquipmentName.HeaderText = "Nom";
            this.columnEquipmentName.Name = "columnEquipmentName";
            this.columnEquipmentName.ReadOnly = true;
            // 
            // textBoxSearchEquipments
            // 
            this.textBoxSearchEquipments.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxSearchEquipments.Location = new System.Drawing.Point(8, 39);
            this.textBoxSearchEquipments.Name = "textBoxSearchEquipments";
            this.textBoxSearchEquipments.Size = new System.Drawing.Size(512, 23);
            this.textBoxSearchEquipments.TabIndex = 1;
            // 
            // labelSearchEquipments
            // 
            this.labelSearchEquipments.AutoSize = true;
            this.labelSearchEquipments.Location = new System.Drawing.Point(8, 17);
            this.labelSearchEquipments.Name = "labelSearchEquipments";
            this.labelSearchEquipments.Size = new System.Drawing.Size(79, 15);
            this.labelSearchEquipments.TabIndex = 0;
            this.labelSearchEquipments.Text = "Rechercher";
            // 
            // buttonCancel
            // 
            this.buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonCancel.Location = new System.Drawing.Point(174, 552);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(150, 36);
            this.buttonCancel.TabIndex = 8;
            this.buttonCancel.Text = "Annuler";
            this.buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonDelete
            // 
            this.buttonDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonDelete.Location = new System.Drawing.Point(16, 552);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(150, 36);
            this.buttonDelete.TabIndex = 7;
            this.buttonDelete.Text = "Supprimer";
            this.buttonDelete.UseVisualStyleBackColor = true;
            // 
            // buttonSave
            // 
            this.buttonSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonSave.Location = new System.Drawing.Point(174, 508);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(150, 36);
            this.buttonSave.TabIndex = 6;
            this.buttonSave.Text = "Enregistrer";
            this.buttonSave.UseVisualStyleBackColor = true;
            // 
            // buttonNew
            // 
            this.buttonNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonNew.Location = new System.Drawing.Point(16, 508);
            this.buttonNew.Name = "buttonNew";
            this.buttonNew.Size = new System.Drawing.Size(150, 36);
            this.buttonNew.TabIndex = 5;
            this.buttonNew.Text = "Nouveau";
            this.buttonNew.UseVisualStyleBackColor = true;
            // 
            // numericUpDownSize
            // 
            this.numericUpDownSize.Location = new System.Drawing.Point(16, 174);
            this.numericUpDownSize.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numericUpDownSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownSize.Name = "numericUpDownSize";
            this.numericUpDownSize.Size = new System.Drawing.Size(120, 23);
            this.numericUpDownSize.TabIndex = 4;
            this.numericUpDownSize.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownSize.Visible = false;
            // 
            // labelSize
            // 
            this.labelSize.AutoSize = true;
            this.labelSize.Location = new System.Drawing.Point(13, 154);
            this.labelSize.Name = "labelSize";
            this.labelSize.Size = new System.Drawing.Size(47, 15);
            this.labelSize.TabIndex = 3;
            this.labelSize.Text = "Effectif";
            this.labelSize.Visible = false;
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
            this.labelEditTitle.Size = new System.Drawing.Size(171, 23);
            this.labelEditTitle.TabIndex = 0;
            this.labelEditTitle.Text = "Données de référence";
            // 
            // ReferenceDataView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Controls.Add(this.splitContainerReference);
            this.Name = "ReferenceDataView";
            this.Size = new System.Drawing.Size(1100, 650);
            this.splitContainerReference.Panel1.ResumeLayout(false);
            this.splitContainerReference.Panel2.ResumeLayout(false);
            this.splitContainerReference.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerReference)).EndInit();
            this.splitContainerReference.ResumeLayout(false);
            this.tabControlReference.ResumeLayout(false);
            this.tabPageDepartments.ResumeLayout(false);
            this.tabPageDepartments.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDepartments)).EndInit();
            this.tabPageGroups.ResumeLayout(false);
            this.tabPageGroups.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewGroups)).EndInit();
            this.tabPageEquipments.ResumeLayout(false);
            this.tabPageEquipments.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEquipments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSize)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
