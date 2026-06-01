using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using Azs.Shared;

namespace Azs.Client
{
    public partial class LoginForm : Form
    {
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public WorkShift AuthenticatedShift { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            using var sha256 = SHA256.Create();
            string passwordHash = Convert.ToHexString(sha256.ComputeHash(Encoding.UTF8.GetBytes(txtPassword.Text)));
            MessageBox.Show($"Ваш хэш для ввода в БД: {passwordHash}");
            var loginData = new WorkShift
            {
                Login = txtLogin.Text,
                PasswordHash = passwordHash
            };

            var netClient = new NetworkClient();
            var response = netClient.Send("AUTH", passwordHash);

            var fullPacketData = new WorkShift { Login = txtLogin.Text, PasswordHash = passwordHash };
            response = netClient.Send("AUTH", fullPacketData);

            if (response.Command == "RESPONSE_SUCCESS")
            {
                AuthenticatedShift = JsonSerializer.Deserialize<WorkShift>(response.Payload);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show($"Ошибка авторизации: {response.Payload}");
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
