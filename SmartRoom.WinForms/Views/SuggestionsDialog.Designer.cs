namespace SmartRoom.WinForms.Views
{
    partial class SuggestionsDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelIssues;
        private System.Windows.Forms.TextBox textBoxIssues;
        private System.Windows.Forms.DataGridView dataGridViewSuggestions;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRoomId;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRoomName;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnBuilding;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnCapacity;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnReasons;
        private System.Windows.Forms.TextBox textBoxNextSlot;
        private System.Windows.Forms.Button buttonChooseRoom;
        private System.Windows.Forms.Button buttonTakeSlot;
        private System.Windows.Forms.Button buttonClose;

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
            this.labelIssues = new System.Windows.Forms.Label();
            this.textBoxIssues = new System.Windows.Forms.TextBox();
            this.dataGridViewSuggestions = new System.Windows.Forms.DataGridView();
            this.columnRoomId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnRoomName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnBuilding = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnCapacity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnReasons = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBoxNextSlot = new System.Windows.Forms.TextBox();
            this.buttonChooseRoom = new System.Windows.Forms.Button();
            this.buttonTakeSlot = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSuggestions)).BeginInit();
            this.SuspendLayout();
            // 
            // labelIssues
            // 
            this.labelIssues.AutoSize = true;
            this.labelIssues.Location = new System.Drawing.Point(12, 12);
            this.labelIssues.Name = "labelIssues";
            this.labelIssues.Size = new System.Drawing.Size(147, 15);
            this.labelIssues.TabIndex = 0;
            this.labelIssues.Text = "Motifs du conflit";
            // 
            // textBoxIssues
            // 
            this.textBoxIssues.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxIssues.BackColor = System.Drawing.Color.FromArgb(252, 232, 230);
            this.textBoxIssues.Location = new System.Drawing.Point(12, 34);
            this.textBoxIssues.Multiline = true;
            this.textBoxIssues.Name = "textBoxIssues";
            this.textBoxIssues.ReadOnly = true;
            this.textBoxIssues.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxIssues.Size = new System.Drawing.Size(876, 82);
            this.textBoxIssues.TabIndex = 1;
            // 
            // dataGridViewSuggestions
            // 
            this.dataGridViewSuggestions.AllowUserToAddRows = false;
            this.dataGridViewSuggestions.AllowUserToDeleteRows = false;
            this.dataGridViewSuggestions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewSuggestions.AutoGenerateColumns = false;
            this.dataGridViewSuggestions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSuggestions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnRoomId,
            this.columnRoomName,
            this.columnBuilding,
            this.columnCapacity,
            this.columnScore,
            this.columnReasons});
            this.dataGridViewSuggestions.Location = new System.Drawing.Point(12, 128);
            this.dataGridViewSuggestions.MultiSelect = false;
            this.dataGridViewSuggestions.Name = "dataGridViewSuggestions";
            this.dataGridViewSuggestions.ReadOnly = true;
            this.dataGridViewSuggestions.RowHeadersVisible = false;
            this.dataGridViewSuggestions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewSuggestions.Size = new System.Drawing.Size(876, 340);
            this.dataGridViewSuggestions.TabIndex = 2;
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
            this.columnBuilding.FillWeight = 90F;
            this.columnBuilding.HeaderText = "Bâtiment";
            this.columnBuilding.Name = "columnBuilding";
            this.columnBuilding.ReadOnly = true;
            // 
            // columnCapacity
            // 
            this.columnCapacity.DataPropertyName = "Capacity";
            this.columnCapacity.FillWeight = 70F;
            this.columnCapacity.HeaderText = "Capacité";
            this.columnCapacity.Name = "columnCapacity";
            this.columnCapacity.ReadOnly = true;
            // 
            // columnScore
            // 
            this.columnScore.DataPropertyName = "Score";
            this.columnScore.FillWeight = 50F;
            this.columnScore.HeaderText = "Score";
            this.columnScore.Name = "columnScore";
            this.columnScore.ReadOnly = true;
            // 
            // columnReasons
            // 
            this.columnReasons.DataPropertyName = "Reasons";
            this.columnReasons.FillWeight = 180F;
            this.columnReasons.HeaderText = "Raisons";
            this.columnReasons.Name = "columnReasons";
            this.columnReasons.ReadOnly = true;
            // 
            // textBoxNextSlot
            // 
            this.textBoxNextSlot.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxNextSlot.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.textBoxNextSlot.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxNextSlot.Location = new System.Drawing.Point(12, 480);
            this.textBoxNextSlot.Name = "textBoxNextSlot";
            this.textBoxNextSlot.ReadOnly = true;
            this.textBoxNextSlot.Size = new System.Drawing.Size(876, 16);
            this.textBoxNextSlot.TabIndex = 3;
            // 
            // buttonChooseRoom
            // 
            this.buttonChooseRoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonChooseRoom.Location = new System.Drawing.Point(12, 516);
            this.buttonChooseRoom.Name = "buttonChooseRoom";
            this.buttonChooseRoom.Size = new System.Drawing.Size(190, 38);
            this.buttonChooseRoom.TabIndex = 4;
            this.buttonChooseRoom.Text = "Choisir cette salle";
            this.buttonChooseRoom.UseVisualStyleBackColor = true;
            // 
            // buttonTakeSlot
            // 
            this.buttonTakeSlot.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonTakeSlot.Location = new System.Drawing.Point(218, 516);
            this.buttonTakeSlot.Name = "buttonTakeSlot";
            this.buttonTakeSlot.Size = new System.Drawing.Size(190, 38);
            this.buttonTakeSlot.TabIndex = 5;
            this.buttonTakeSlot.Text = "Prendre ce créneau";
            this.buttonTakeSlot.UseVisualStyleBackColor = true;
            // 
            // buttonClose
            // 
            this.buttonClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonClose.Location = new System.Drawing.Point(778, 516);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(110, 38);
            this.buttonClose.TabIndex = 6;
            this.buttonClose.Text = "Fermer";
            this.buttonClose.UseVisualStyleBackColor = true;
            // 
            // SuggestionsDialog
            // 
            this.AcceptButton = this.buttonChooseRoom;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.CancelButton = this.buttonClose;
            this.ClientSize = new System.Drawing.Size(900, 570);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonTakeSlot);
            this.Controls.Add(this.buttonChooseRoom);
            this.Controls.Add(this.textBoxNextSlot);
            this.Controls.Add(this.dataGridViewSuggestions);
            this.Controls.Add(this.textBoxIssues);
            this.Controls.Add(this.labelIssues);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SuggestionsDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Suggestions de réservation";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSuggestions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
