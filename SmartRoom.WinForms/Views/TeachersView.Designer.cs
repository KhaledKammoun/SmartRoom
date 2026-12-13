namespace SmartRoom.WinForms.Views
{
    partial class TeachersView
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitContainerTeachers;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.DataGridView dataGridViewTeachers;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnTeacherId;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnFirstName;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnLastName;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnDepartment;
        private System.Windows.Forms.Label labelEditTitle;
        private System.Windows.Forms.Label labelFirstName;
        private System.Windows.Forms.TextBox textBoxFirstName;
        private System.Windows.Forms.Label labelLastName;
        private System.Windows.Forms.TextBox textBoxLastName;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.Label labelPhone;
        private System.Windows.Forms.TextBox textBoxPhone;
        private System.Windows.Forms.Label labelDepartment;
        private System.Windows.Forms.ComboBox comboBoxDepartment;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.TextBox textBoxPassword;
        private System.Windows.Forms.Label labelPasswordHint;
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
            this.splitContainerTeachers = new System.Windows.Forms.SplitContainer();
            this.dataGridViewTeachers = new System.Windows.Forms.DataGridView();
            this.columnTeacherId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnFirstName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnLastName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnDepartment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.labelSearch = new System.Windows.Forms.Label();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonNew = new System.Windows.Forms.Button();
            this.labelPasswordHint = new System.Windows.Forms.Label();
            this.textBoxPassword = new System.Windows.Forms.TextBox();
            this.labelPassword = new System.Windows.Forms.Label();
            this.comboBoxDepartment = new System.Windows.Forms.ComboBox();
            this.labelDepartment = new System.Windows.Forms.Label();
            this.textBoxPhone = new System.Windows.Forms.TextBox();
            this.labelPhone = new System.Windows.Forms.Label();
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.labelEmail = new System.Windows.Forms.Label();
            this.textBoxLastName = new System.Windows.Forms.TextBox();
            this.labelLastName = new System.Windows.Forms.Label();
            this.textBoxFirstName = new System.Windows.Forms.TextBox();
            this.labelFirstName = new System.Windows.Forms.Label();
            this.labelEditTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerTeachers)).BeginInit();
            this.splitContainerTeachers.Panel1.SuspendLayout();
            this.splitContainerTeachers.Panel2.SuspendLayout();
            this.splitContainerTeachers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTeachers)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainerTeachers
            // 
            this.splitContainerTeachers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerTeachers.Location = new System.Drawing.Point(0, 0);
            this.splitContainerTeachers.Name = "splitContainerTeachers";
            // 
            // splitContainerTeachers.Panel1
            // 
            this.splitContainerTeachers.Panel1.Controls.Add(this.dataGridViewTeachers);
            this.splitContainerTeachers.Panel1.Controls.Add(this.textBoxSearch);
            this.splitContainerTeachers.Panel1.Controls.Add(this.labelSearch);
            this.splitContainerTeachers.Panel1.Padding = new System.Windows.Forms.Padding(12);
            // 
            // splitContainerTeachers.Panel2
            // 
            this.splitContainerTeachers.Panel2.Controls.Add(this.buttonCancel);
            this.splitContainerTeachers.Panel2.Controls.Add(this.buttonDelete);
            this.splitContainerTeachers.Panel2.Controls.Add(this.buttonSave);
            this.splitContainerTeachers.Panel2.Controls.Add(this.buttonNew);
            this.splitContainerTeachers.Panel2.Controls.Add(this.labelPasswordHint);
            this.splitContainerTeachers.Panel2.Controls.Add(this.textBoxPassword);
            this.splitContainerTeachers.Panel2.Controls.Add(this.labelPassword);
            this.splitContainerTeachers.Panel2.Controls.Add(this.comboBoxDepartment);
            this.splitContainerTeachers.Panel2.Controls.Add(this.labelDepartment);
            this.splitContainerTeachers.Panel2.Controls.Add(this.textBoxPhone);
            this.splitContainerTeachers.Panel2.Controls.Add(this.labelPhone);
            this.splitContainerTeachers.Panel2.Controls.Add(this.textBoxEmail);
            this.splitContainerTeachers.Panel2.Controls.Add(this.labelEmail);
            this.splitContainerTeachers.Panel2.Controls.Add(this.textBoxLastName);
            this.splitContainerTeachers.Panel2.Controls.Add(this.labelLastName);
            this.splitContainerTeachers.Panel2.Controls.Add(this.textBoxFirstName);
            this.splitContainerTeachers.Panel2.Controls.Add(this.labelFirstName);
            this.splitContainerTeachers.Panel2.Controls.Add(this.labelEditTitle);
            this.splitContainerTeachers.Panel2.Padding = new System.Windows.Forms.Padding(12);
            this.splitContainerTeachers.Size = new System.Drawing.Size(1100, 650);
            this.splitContainerTeachers.SplitterDistance = 560;
            this.splitContainerTeachers.TabIndex = 0;
            // 
            // dataGridViewTeachers
            // 
            this.dataGridViewTeachers.AllowUserToAddRows = false;
            this.dataGridViewTeachers.AllowUserToDeleteRows = false;
            this.dataGridViewTeachers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewTeachers.AutoGenerateColumns = false;
            this.dataGridViewTeachers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTeachers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnTeacherId,
            this.columnFirstName,
            this.columnLastName,
            this.columnEmail,
            this.columnPhone,
            this.columnDepartment});
            this.dataGridViewTeachers.Location = new System.Drawing.Point(12, 72);
            this.dataGridViewTeachers.MultiSelect = false;
            this.dataGridViewTeachers.Name = "dataGridViewTeachers";
            this.dataGridViewTeachers.ReadOnly = true;
            this.dataGridViewTeachers.RowHeadersVisible = false;
            this.dataGridViewTeachers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewTeachers.Size = new System.Drawing.Size(536, 566);
            this.dataGridViewTeachers.TabIndex = 2;
            // 
            // columnTeacherId
            // 
            this.columnTeacherId.DataPropertyName = "TeacherId";
            this.columnTeacherId.HeaderText = "Id";
            this.columnTeacherId.Name = "columnTeacherId";
            this.columnTeacherId.ReadOnly = true;
            this.columnTeacherId.Visible = false;
            // 
            // columnFirstName
            // 
            this.columnFirstName.DataPropertyName = "FirstName";
            this.columnFirstName.FillWeight = 75F;
            this.columnFirstName.HeaderText = "Prénom";
            this.columnFirstName.Name = "columnFirstName";
            this.columnFirstName.ReadOnly = true;
            // 
            // columnLastName
            // 
            this.columnLastName.DataPropertyName = "LastName";
            this.columnLastName.FillWeight = 75F;
            this.columnLastName.HeaderText = "Nom";
            this.columnLastName.Name = "columnLastName";
            this.columnLastName.ReadOnly = true;
            // 
            // columnEmail
            // 
            this.columnEmail.DataPropertyName = "Email";
            this.columnEmail.FillWeight = 120F;
            this.columnEmail.HeaderText = "Email";
            this.columnEmail.Name = "columnEmail";
            this.columnEmail.ReadOnly = true;
            // 
            // columnPhone
            // 
            this.columnPhone.DataPropertyName = "Phone";
            this.columnPhone.FillWeight = 75F;
            this.columnPhone.HeaderText = "Téléphone";
            this.columnPhone.Name = "columnPhone";
            this.columnPhone.ReadOnly = true;
            // 
            // columnDepartment
            // 
            this.columnDepartment.DataPropertyName = "DepartmentName";
            this.columnDepartment.FillWeight = 90F;
            this.columnDepartment.HeaderText = "Département";
            this.columnDepartment.Name = "columnDepartment";
            this.columnDepartment.ReadOnly = true;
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
            // buttonCancel
            // 
            this.buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonCancel.Location = new System.Drawing.Point(174, 552);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(150, 36);
            this.buttonCancel.TabIndex = 17;
            this.buttonCancel.Text = "Annuler";
            this.buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonDelete
            // 
            this.buttonDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonDelete.Location = new System.Drawing.Point(16, 552);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(150, 36);
            this.buttonDelete.TabIndex = 16;
            this.buttonDelete.Text = "Supprimer";
            this.buttonDelete.UseVisualStyleBackColor = true;
            // 
            // buttonSave
            // 
            this.buttonSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonSave.Location = new System.Drawing.Point(174, 508);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(150, 36);
            this.buttonSave.TabIndex = 15;
            this.buttonSave.Text = "Enregistrer";
            this.buttonSave.UseVisualStyleBackColor = true;
            // 
            // buttonNew
            // 
            this.buttonNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonNew.Location = new System.Drawing.Point(16, 508);
            this.buttonNew.Name = "buttonNew";
            this.buttonNew.Size = new System.Drawing.Size(150, 36);
            this.buttonNew.TabIndex = 14;
            this.buttonNew.Text = "Nouveau";
            this.buttonNew.UseVisualStyleBackColor = true;
            // 
            // labelPasswordHint
            // 
            this.labelPasswordHint.AutoSize = true;
            this.labelPasswordHint.ForeColor = System.Drawing.Color.Gray;
            this.labelPasswordHint.Location = new System.Drawing.Point(13, 416);
            this.labelPasswordHint.Name = "labelPasswordHint";
            this.labelPasswordHint.Size = new System.Drawing.Size(301, 15);
            this.labelPasswordHint.TabIndex = 13;
            this.labelPasswordHint.Text = "Laisser vide pour conserver le mot de passe actuel.";
            this.labelPasswordHint.Visible = false;
            // 
            // textBoxPassword
            // 
            this.textBoxPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxPassword.Location = new System.Drawing.Point(16, 390);
            this.textBoxPassword.MaxLength = 100;
            this.textBoxPassword.Name = "textBoxPassword";
            this.textBoxPassword.Size = new System.Drawing.Size(308, 23);
            this.textBoxPassword.TabIndex = 12;
            this.textBoxPassword.UseSystemPasswordChar = true;
            // 
            // labelPassword
            // 
            this.labelPassword.AutoSize = true;
            this.labelPassword.Location = new System.Drawing.Point(13, 370);
            this.labelPassword.Name = "labelPassword";
            this.labelPassword.Size = new System.Drawing.Size(78, 15);
            this.labelPassword.TabIndex = 11;
            this.labelPassword.Text = "Mot de passe";
            // 
            // comboBoxDepartment
            // 
            this.comboBoxDepartment.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDepartment.FormattingEnabled = true;
            this.comboBoxDepartment.Location = new System.Drawing.Point(16, 330);
            this.comboBoxDepartment.Name = "comboBoxDepartment";
            this.comboBoxDepartment.Size = new System.Drawing.Size(308, 23);
            this.comboBoxDepartment.TabIndex = 10;
            // 
            // labelDepartment
            // 
            this.labelDepartment.AutoSize = true;
            this.labelDepartment.Location = new System.Drawing.Point(13, 310);
            this.labelDepartment.Name = "labelDepartment";
            this.labelDepartment.Size = new System.Drawing.Size(76, 15);
            this.labelDepartment.TabIndex = 9;
            this.labelDepartment.Text = "Département";
            // 
            // textBoxPhone
            // 
            this.textBoxPhone.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxPhone.Location = new System.Drawing.Point(16, 270);
            this.textBoxPhone.MaxLength = 20;
            this.textBoxPhone.Name = "textBoxPhone";
            this.textBoxPhone.Size = new System.Drawing.Size(308, 23);
            this.textBoxPhone.TabIndex = 8;
            // 
            // labelPhone
            // 
            this.labelPhone.AutoSize = true;
            this.labelPhone.Location = new System.Drawing.Point(13, 250);
            this.labelPhone.Name = "labelPhone";
            this.labelPhone.Size = new System.Drawing.Size(61, 15);
            this.labelPhone.TabIndex = 7;
            this.labelPhone.Text = "Téléphone";
            // 
            // textBoxEmail
            // 
            this.textBoxEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxEmail.Location = new System.Drawing.Point(16, 210);
            this.textBoxEmail.MaxLength = 100;
            this.textBoxEmail.Name = "textBoxEmail";
            this.textBoxEmail.Size = new System.Drawing.Size(308, 23);
            this.textBoxEmail.TabIndex = 6;
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Location = new System.Drawing.Point(13, 190);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(37, 15);
            this.labelEmail.TabIndex = 5;
            this.labelEmail.Text = "Email";
            // 
            // textBoxLastName
            // 
            this.textBoxLastName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxLastName.Location = new System.Drawing.Point(16, 150);
            this.textBoxLastName.MaxLength = 50;
            this.textBoxLastName.Name = "textBoxLastName";
            this.textBoxLastName.Size = new System.Drawing.Size(308, 23);
            this.textBoxLastName.TabIndex = 4;
            // 
            // labelLastName
            // 
            this.labelLastName.AutoSize = true;
            this.labelLastName.Location = new System.Drawing.Point(13, 130);
            this.labelLastName.Name = "labelLastName";
            this.labelLastName.Size = new System.Drawing.Size(37, 15);
            this.labelLastName.TabIndex = 3;
            this.labelLastName.Text = "Nom";
            // 
            // textBoxFirstName
            // 
            this.textBoxFirstName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxFirstName.Location = new System.Drawing.Point(16, 90);
            this.textBoxFirstName.MaxLength = 50;
            this.textBoxFirstName.Name = "textBoxFirstName";
            this.textBoxFirstName.Size = new System.Drawing.Size(308, 23);
            this.textBoxFirstName.TabIndex = 2;
            // 
            // labelFirstName
            // 
            this.labelFirstName.AutoSize = true;
            this.labelFirstName.Location = new System.Drawing.Point(13, 70);
            this.labelFirstName.Name = "labelFirstName";
            this.labelFirstName.Size = new System.Drawing.Size(44, 15);
            this.labelFirstName.TabIndex = 1;
            this.labelFirstName.Text = "Prénom";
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
            this.labelEditTitle.Text = "Détails de l'enseignant";
            // 
            // TeachersView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Controls.Add(this.splitContainerTeachers);
            this.Name = "TeachersView";
            this.Size = new System.Drawing.Size(1100, 650);
            this.splitContainerTeachers.Panel1.ResumeLayout(false);
            this.splitContainerTeachers.Panel1.PerformLayout();
            this.splitContainerTeachers.Panel2.ResumeLayout(false);
            this.splitContainerTeachers.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerTeachers)).EndInit();
            this.splitContainerTeachers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTeachers)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
