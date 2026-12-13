namespace SmartRoom.WinForms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelTopBar;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Label labelLogo;
        private System.Windows.Forms.Label labelPageTitle;
        private System.Windows.Forms.Label labelConnectedUser;
        private System.Windows.Forms.Button buttonDashboard;
        private System.Windows.Forms.Button buttonRooms;
        private System.Windows.Forms.Button buttonTeachers;
        private System.Windows.Forms.Button buttonReservations;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.Button buttonPlanning;
        private System.Windows.Forms.Button buttonReferenceData;
        private System.Windows.Forms.Button buttonLogout;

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
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.labelLogo = new System.Windows.Forms.Label();
            this.buttonDashboard = new System.Windows.Forms.Button();
            this.buttonRooms = new System.Windows.Forms.Button();
            this.buttonTeachers = new System.Windows.Forms.Button();
            this.buttonReservations = new System.Windows.Forms.Button();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.buttonPlanning = new System.Windows.Forms.Button();
            this.buttonReferenceData = new System.Windows.Forms.Button();
            this.buttonLogout = new System.Windows.Forms.Button();
            this.panelTopBar = new System.Windows.Forms.Panel();
            this.labelConnectedUser = new System.Windows.Forms.Label();
            this.labelPageTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelSidebar.SuspendLayout();
            this.panelTopBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.panelSidebar.Controls.Add(this.buttonLogout);
            this.panelSidebar.Controls.Add(this.buttonReferenceData);
            this.panelSidebar.Controls.Add(this.buttonPlanning);
            this.panelSidebar.Controls.Add(this.buttonSearch);
            this.panelSidebar.Controls.Add(this.buttonReservations);
            this.panelSidebar.Controls.Add(this.buttonTeachers);
            this.panelSidebar.Controls.Add(this.buttonRooms);
            this.panelSidebar.Controls.Add(this.buttonDashboard);
            this.panelSidebar.Controls.Add(this.labelLogo);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(225, 760);
            this.panelSidebar.TabIndex = 0;
            // 
            // labelLogo
            // 
            this.labelLogo.AutoSize = true;
            this.labelLogo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.labelLogo.ForeColor = System.Drawing.Color.White;
            this.labelLogo.Location = new System.Drawing.Point(18, 25);
            this.labelLogo.Name = "labelLogo";
            this.labelLogo.Size = new System.Drawing.Size(156, 32);
            this.labelLogo.TabIndex = 0;
            this.labelLogo.Text = "SmartRoom";
            // 
            // buttonDashboard
            // 
            this.buttonDashboard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDashboard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonDashboard.ForeColor = System.Drawing.Color.White;
            this.buttonDashboard.Location = new System.Drawing.Point(0, 92);
            this.buttonDashboard.Name = "buttonDashboard";
            this.buttonDashboard.Size = new System.Drawing.Size(225, 44);
            this.buttonDashboard.TabIndex = 1;
            this.buttonDashboard.Text = "Tableau de bord";
            this.buttonDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonDashboard.UseVisualStyleBackColor = false;
            // 
            // buttonRooms
            // 
            this.buttonRooms.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonRooms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRooms.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonRooms.ForeColor = System.Drawing.Color.White;
            this.buttonRooms.Location = new System.Drawing.Point(0, 136);
            this.buttonRooms.Name = "buttonRooms";
            this.buttonRooms.Size = new System.Drawing.Size(225, 44);
            this.buttonRooms.TabIndex = 2;
            this.buttonRooms.Text = "Salles";
            this.buttonRooms.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonRooms.UseVisualStyleBackColor = false;
            // 
            // buttonTeachers
            // 
            this.buttonTeachers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonTeachers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTeachers.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonTeachers.ForeColor = System.Drawing.Color.White;
            this.buttonTeachers.Location = new System.Drawing.Point(0, 180);
            this.buttonTeachers.Name = "buttonTeachers";
            this.buttonTeachers.Size = new System.Drawing.Size(225, 44);
            this.buttonTeachers.TabIndex = 3;
            this.buttonTeachers.Text = "Enseignants";
            this.buttonTeachers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonTeachers.UseVisualStyleBackColor = false;
            // 
            // buttonReservations
            // 
            this.buttonReservations.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonReservations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonReservations.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonReservations.ForeColor = System.Drawing.Color.White;
            this.buttonReservations.Location = new System.Drawing.Point(0, 224);
            this.buttonReservations.Name = "buttonReservations";
            this.buttonReservations.Size = new System.Drawing.Size(225, 44);
            this.buttonReservations.TabIndex = 4;
            this.buttonReservations.Text = "Réservations";
            this.buttonReservations.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonReservations.UseVisualStyleBackColor = false;
            // 
            // buttonSearch
            // 
            this.buttonSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonSearch.ForeColor = System.Drawing.Color.White;
            this.buttonSearch.Location = new System.Drawing.Point(0, 268);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(225, 44);
            this.buttonSearch.TabIndex = 5;
            this.buttonSearch.Text = "Rechercher une salle";
            this.buttonSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonSearch.UseVisualStyleBackColor = false;
            // 
            // buttonPlanning
            // 
            this.buttonPlanning.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonPlanning.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonPlanning.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonPlanning.ForeColor = System.Drawing.Color.White;
            this.buttonPlanning.Location = new System.Drawing.Point(0, 312);
            this.buttonPlanning.Name = "buttonPlanning";
            this.buttonPlanning.Size = new System.Drawing.Size(225, 44);
            this.buttonPlanning.TabIndex = 6;
            this.buttonPlanning.Text = "Planning";
            this.buttonPlanning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonPlanning.UseVisualStyleBackColor = false;
            // 
            // buttonReferenceData
            // 
            this.buttonReferenceData.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonReferenceData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonReferenceData.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonReferenceData.ForeColor = System.Drawing.Color.White;
            this.buttonReferenceData.Location = new System.Drawing.Point(0, 356);
            this.buttonReferenceData.Name = "buttonReferenceData";
            this.buttonReferenceData.Size = new System.Drawing.Size(225, 44);
            this.buttonReferenceData.TabIndex = 7;
            this.buttonReferenceData.Text = "Données de référence";
            this.buttonReferenceData.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonReferenceData.UseVisualStyleBackColor = false;
            // 
            // buttonLogout
            // 
            this.buttonLogout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonLogout.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonLogout.ForeColor = System.Drawing.Color.White;
            this.buttonLogout.Location = new System.Drawing.Point(12, 700);
            this.buttonLogout.Name = "buttonLogout";
            this.buttonLogout.Size = new System.Drawing.Size(201, 42);
            this.buttonLogout.TabIndex = 8;
            this.buttonLogout.Text = "Déconnexion";
            this.buttonLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonLogout.UseVisualStyleBackColor = false;
            // 
            // panelTopBar
            // 
            this.panelTopBar.BackColor = System.Drawing.Color.White;
            this.panelTopBar.Controls.Add(this.labelConnectedUser);
            this.panelTopBar.Controls.Add(this.labelPageTitle);
            this.panelTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopBar.Location = new System.Drawing.Point(225, 0);
            this.panelTopBar.Name = "panelTopBar";
            this.panelTopBar.Size = new System.Drawing.Size(975, 68);
            this.panelTopBar.TabIndex = 1;
            // 
            // labelConnectedUser
            // 
            this.labelConnectedUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelConnectedUser.AutoSize = true;
            this.labelConnectedUser.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelConnectedUser.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.labelConnectedUser.Location = new System.Drawing.Point(688, 25);
            this.labelConnectedUser.Name = "labelConnectedUser";
            this.labelConnectedUser.Size = new System.Drawing.Size(130, 15);
            this.labelConnectedUser.TabIndex = 1;
            this.labelConnectedUser.Text = "Connecté : Utilisateur";
            // 
            // labelPageTitle
            // 
            this.labelPageTitle.AutoSize = true;
            this.labelPageTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelPageTitle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.labelPageTitle.Location = new System.Drawing.Point(24, 17);
            this.labelPageTitle.Name = "labelPageTitle";
            this.labelPageTitle.Size = new System.Drawing.Size(168, 30);
            this.labelPageTitle.TabIndex = 0;
            this.labelPageTitle.Text = "Tableau de bord";
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(225, 68);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(20);
            this.panelContent.Size = new System.Drawing.Size(975, 692);
            this.panelContent.TabIndex = 2;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1200, 760);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelTopBar);
            this.Controls.Add(this.panelSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1200, 760);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartRoom";
            this.panelSidebar.ResumeLayout(false);
            this.panelSidebar.PerformLayout();
            this.panelTopBar.ResumeLayout(false);
            this.panelTopBar.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
