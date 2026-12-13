using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SmartRoom.Services;
using SmartRoom.Services.Models;
using SmartRoom.WinForms.UI;
using SmartRoom.WinForms.Views;

namespace SmartRoom.WinForms
{
    public partial class MainForm : Form
    {
        private readonly Dictionary<MainPage, UserControl> _pageControls;
        private readonly Dictionary<MainPage, Button> _pageButtons;

        public MainForm()
        {
            if (Session.CurrentUser == null)
            {
                throw new BusinessException("Une session doit être ouverte pour accéder à l'application.");
            }

            InitializeComponent();
            _pageControls = new Dictionary<MainPage, UserControl>();
            _pageButtons = new Dictionary<MainPage, Button>();

            StyleNavigationButton(buttonDashboard);
            StyleNavigationButton(buttonRooms);
            StyleNavigationButton(buttonTeachers);
            StyleNavigationButton(buttonReservations);
            StyleNavigationButton(buttonSearch);
            StyleNavigationButton(buttonPlanning);
            StyleNavigationButton(buttonReferenceData);
            Theme.StyleDangerButton(buttonLogout);
            buttonLogout.TextAlign = ContentAlignment.MiddleLeft;
            buttonLogout.Padding = new Padding(18, 0, 0, 0);

            RegisterNavigationButton(MainPage.Dashboard, buttonDashboard);
            RegisterNavigationButton(MainPage.Rooms, buttonRooms);
            RegisterNavigationButton(MainPage.Teachers, buttonTeachers);
            RegisterNavigationButton(MainPage.Reservations, buttonReservations);
            RegisterNavigationButton(MainPage.Search, buttonSearch);
            RegisterNavigationButton(MainPage.Planning, buttonPlanning);
            RegisterNavigationButton(MainPage.ReferenceData, buttonReferenceData);
            buttonLogout.Click += buttonLogout_Click;

            bool isAdministrator = Session.IsAdmin;
            buttonDashboard.Visible = isAdministrator;
            buttonRooms.Visible = isAdministrator;
            buttonTeachers.Visible = isAdministrator;
            buttonReferenceData.Visible = isAdministrator;

            string role = isAdministrator ? "Administrateur" : "Enseignant";
            labelConnectedUser.Text = string.Format(
                "Connecté : {0} ({1})",
                Session.CurrentUser.FullName,
                role);

            NavigateTo(isAdministrator ? MainPage.Dashboard : MainPage.Planning);
        }

        private static void StyleNavigationButton(Button button)
        {
            Theme.StylePrimaryButton(button);
            button.BackColor = Theme.PrimaryColor;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(18, 0, 0, 0);
            button.FlatAppearance.MouseOverBackColor = Theme.AccentColor;
        }

        private void RegisterNavigationButton(MainPage page, Button button)
        {
            _pageButtons.Add(page, button);
            button.Tag = page;
            button.Click += navigationButton_Click;
        }

        private void navigationButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.Tag is MainPage)
            {
                NavigateTo((MainPage)button.Tag);
            }
        }

        private void buttonLogout_Click(object sender, EventArgs e)
        {
            Session.Logout();
            DialogResult = DialogResult.Retry;
            Close();
        }

        private void searchView_ReservationRequested(ReservationRequest request)
        {
            NavigateTo(MainPage.Reservations);
            ReservationsView reservationsView =
                (ReservationsView)_pageControls[MainPage.Reservations];
            reservationsView.PrefillRequest(request);
        }

        private void planningView_ReservationRequested(int reservationId)
        {
            try
            {
                NavigateTo(MainPage.Reservations);
                ReservationsView reservationsView =
                    (ReservationsView)_pageControls[MainPage.Reservations];
                reservationsView.OpenReservation(reservationId);
            }
            catch (Exception exception)
            {
                Dialogs.ShowBusinessError(exception);
            }
        }

        private void NavigateTo(MainPage page)
        {
            if (Session.IsTeacher
                && page != MainPage.Reservations
                && page != MainPage.Search
                && page != MainPage.Planning)
            {
                throw new BusinessException("Cette page est réservée aux administrateurs.");
            }

            UserControl pageControl;
            if (!_pageControls.TryGetValue(page, out pageControl))
            {
                pageControl = CreatePage(page);
                pageControl.Dock = DockStyle.Fill;
                pageControl.BackColor = Theme.BackgroundColor;
                _pageControls.Add(page, pageControl);
                panelContent.Controls.Add(pageControl);
            }
            else if (page == MainPage.Dashboard)
            {
                ((DashboardView)pageControl).RefreshData();
            }
            else if (page == MainPage.Planning)
            {
                ((PlanningView)pageControl).RefreshData();
            }

            foreach (Control control in panelContent.Controls)
            {
                control.Visible = false;
            }

            pageControl.Visible = true;
            pageControl.BringToFront();
            labelPageTitle.Text = GetPageTitle(page);

            foreach (KeyValuePair<MainPage, Button> buttonEntry in _pageButtons)
            {
                buttonEntry.Value.BackColor = buttonEntry.Key == page
                    ? Theme.AccentColor
                    : Theme.PrimaryColor;
            }
        }

        private UserControl CreatePage(MainPage page)
        {
            switch (page)
            {
                case MainPage.Dashboard:
                    return new DashboardView();
                case MainPage.Rooms:
                    return new RoomsView();
                case MainPage.Teachers:
                    return new TeachersView();
                case MainPage.Reservations:
                    return new ReservationsView();
                case MainPage.Search:
                    SearchView searchView = new SearchView();
                    searchView.ReservationRequested += searchView_ReservationRequested;
                    return searchView;
                case MainPage.Planning:
                    PlanningView planningView = new PlanningView();
                    planningView.ReservationRequested += planningView_ReservationRequested;
                    return planningView;
                case MainPage.ReferenceData:
                    return new ReferenceDataView();
                default:
                    throw new ArgumentOutOfRangeException("page", page, "La page demandée n'existe pas.");
            }
        }

        private static string GetPageTitle(MainPage page)
        {
            switch (page)
            {
                case MainPage.Dashboard:
                    return "Tableau de bord";
                case MainPage.Rooms:
                    return "Salles";
                case MainPage.Teachers:
                    return "Enseignants";
                case MainPage.Reservations:
                    return "Réservations";
                case MainPage.Search:
                    return "Rechercher une salle";
                case MainPage.Planning:
                    return "Planning";
                case MainPage.ReferenceData:
                    return "Données de référence";
                default:
                    throw new ArgumentOutOfRangeException("page", page, "La page demandée n'existe pas.");
            }
        }

        private enum MainPage
        {
            Dashboard,
            Rooms,
            Teachers,
            Reservations,
            Search,
            Planning,
            ReferenceData
        }
    }
}
