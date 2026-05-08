using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace OfekUno
{
    public partial class Login : Form
    {

        private const string ServerIP = "127.0.0.1";
        // יש להכניס כתובת איי פי של שרת!


        public static int MyPlayerId;

        private Panel container;
        private TextBox txtUser, txtPass, txtEmail;
        private ComboBox comboCountry, comboGender;
        private Button btnAction, btnSwitch;
        private Label lblTitle, lblStatus, lblStrength;
        private bool isRegisterMode = false;

        public Login()
        {
            InitializeComponent();
            SetupModernUI();
            SetMode(false);
        }

        private void SetupModernUI()
        {
            this.Text = "Ofek Uno | Authentication";
            this.Size = new Size(400, 450);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 18);

            container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(40) };

            lblTitle = new Label
            {
                Text = "WELCOME BACK",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter
            };

            txtUser = CreateStyledTextBox("Username");
            txtEmail = CreateStyledTextBox("Email (example@mail.com)");

            comboCountry = new ComboBox
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 0, 0, 15),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboCountry.Items.AddRange(new string[] { "Israel", "USA", "UK", "Canada", "Germany", "France", "Japan" });
            comboCountry.SelectedIndex = 0;

            comboGender = new ComboBox
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 0, 0, 15),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboGender.Items.AddRange(new string[] { "Male", "Female", "Other" });
            comboGender.SelectedIndex = 0;

            txtPass = CreateStyledTextBox("Password", true);
            lblStrength = new Label { Text = "", Font = new Font("Segoe UI", 8), ForeColor = Color.Gray, Height = 20, Dock = DockStyle.Top };

            btnAction = new Button
            {
                Text = "LOGIN",
                Dock = DockStyle.Top,
                Height = 45,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAction.Click += (s, e) => HandleAuth();

            btnSwitch = new Button
            {
                Text = "Don't have an account? Register",
                Dock = DockStyle.Bottom,
                ForeColor = Color.Gray,
                FlatStyle = FlatStyle.Flat,
                Height = 40
            };
            btnSwitch.Click += (s, e) => SetMode(!isRegisterMode);

            lblStatus = new Label { Text = "Ready", ForeColor = Color.DarkGray, Dock = DockStyle.Bottom, TextAlign = ContentAlignment.MiddleCenter, Height = 30 };

            container.Controls.Add(btnAction);
            container.Controls.Add(lblStrength);
            container.Controls.Add(txtPass);
            container.Controls.Add(comboGender);
            container.Controls.Add(comboCountry);
            container.Controls.Add(txtEmail);
            container.Controls.Add(txtUser);
            container.Controls.Add(lblTitle);

            this.Controls.Add(lblStatus);
            this.Controls.Add(btnSwitch);
            this.Controls.Add(container);
        }

        private TextBox CreateStyledTextBox(string placeholder, bool isPass = false)
        {
            TextBox tb = new TextBox
            {
                Text = placeholder,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 11),
                Dock = DockStyle.Top,
                Margin = new Padding(0, 0, 0, 15),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(30, 30, 30)
            };

            if (isPass)
            {
                tb.TextChanged += (s, e) => UpdateStrengthUI(tb.Text);
            }

            tb.Enter += (s, e) => {
                if (tb.ForeColor == Color.Gray)
                {
                    tb.Text = "";
                    tb.ForeColor = Color.White;
                    if (isPass) tb.PasswordChar = '●';
                }
            };
            return tb;
        }

        private void SetMode(bool register)
        {
            isRegisterMode = register;
            txtEmail.Visible = register;
            comboCountry.Visible = register;
            comboGender.Visible = register;
            lblStrength.Visible = register;

            lblTitle.Text = register ? "CREATE ACCOUNT" : "WELCOME BACK";
            btnAction.Text = register ? "REGISTER" : "LOGIN";
            btnSwitch.Text = register ? "Already have an account? Login" : "Don't have an account? Register";

            this.Height = register ? 600 : 400;
        }

        private bool IsPasswordStrong(string pass)
        {
            return Regex.IsMatch(pass, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$");
        }

        private void UpdateStrengthUI(string pass)
        {
            if (string.IsNullOrEmpty(pass) || pass == "Password") return;
            if (IsPasswordStrong(pass))
            {
                lblStrength.Text = "Strong Password ✔";
                lblStrength.ForeColor = Color.Lime;
            }
            else
            {
                lblStrength.Text = "Weak: Need 8+ chars, 1 Uppercase, 1 Number";
                lblStrength.ForeColor = Color.Tomato;
            }
        }

        private void HandleAuth()
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text) || txtUser.Text == "Username" ||
                string.IsNullOrWhiteSpace(txtPass.Text) || txtPass.Text == "Password")
            {
                MessageBox.Show("Please fill in all basic fields.");
                return;
            }

            if (isRegisterMode)
            {
                if (string.IsNullOrWhiteSpace(txtEmail.Text) || txtEmail.Text == "Email (example@mail.com)")
                {
                    MessageBox.Show("Email is required for registration.");
                    return;
                }
                if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    MessageBox.Show("Please enter a valid email address.");
                    return;
                }
                if (!IsPasswordStrong(txtPass.Text))
                {
                    MessageBox.Show("Password is not strong enough!\nRequirement: 8+ characters, at least one uppercase letter and one number.");
                    return;
                }
            }

            try
            {
                ClientSocket.Connect(ServerIP);

                string data = isRegisterMode
                    ? $"REGISTER|{txtUser.Text}|{txtPass.Text}|{txtEmail.Text}|{comboCountry.SelectedItem}|{comboGender.SelectedItem}"
                    : $"LOGIN|{txtUser.Text}|{txtPass.Text}";

                ClientSocket.Send(data);
                string response = ClientSocket.Reader.ReadLine();

                if (response != null && response.StartsWith("AUTH_SUCCESS"))
                {
                    MyPlayerId = int.Parse(response.Split('|')[1]);
                    new Lobby(new Player(txtUser.Text)).Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Access Denied: " + response);
                }
            }
            catch (Exception ex) { MessageBox.Show("Connection Error: " + ex.Message); }
        }

        private void Login_Load(object sender, EventArgs e) { }
    }
}