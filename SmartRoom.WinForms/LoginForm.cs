using System;
using System.Windows.Forms;
using SmartRoom.Services;
using SmartRoom.WinForms.UI;

namespace SmartRoom.WinForms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;

        public LoginForm()
        {
            InitializeComponent();
            _authService = new AuthService();

            Theme.StylePrimaryButton(buttonLogin);
            buttonLogin.Click += buttonLogin_Click;
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            labelError.Visible = false;
            try
            {
                _authService.Login(textBoxEmail.Text, textBoxPassword.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (BusinessException exception)
            {
                labelError.Text = exception.Message;
                labelError.Visible = true;
                textBoxPassword.SelectAll();
                textBoxPassword.Focus();
            }
            catch (Exception exception)
            {
                Dialogs.ShowBusinessError(exception);
            }
        }
    }
}
