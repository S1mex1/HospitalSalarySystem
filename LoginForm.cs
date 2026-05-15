using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace HospitalApp
{
    public class LoginForm : Form
    {
        private ComboBox cmbRole;
        private TextBox txtName;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblRole, lblName, lblPassword;

        private static Dictionary<string, string> _employeePasswords = new Dictionary<string, string>();
        private static Dictionary<string, string> _managerPasswords = new Dictionary<string, string>();
        private List<string> _employeeNames = new List<string>();

        public LoginForm()
        {
            this.Text = "Вход в систему";
            this.Size = new Size(450, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            // Список сотрудников
            _employeeNames.AddRange(new string[]
            {
                "Иванов Иван Иванович",
                "Петрова Мария Сергеевна",
                "Сидоров Алексей Петрович",
                "Козлова Анна Сергеевна",
                "Новикова Елена Владимировна"
            });

            // Пароли сотрудников по умолчанию
            foreach (var name in _employeeNames)
                if (!_employeePasswords.ContainsKey(name))
                    _employeePasswords[name] = "111111";

            // Менеджеры
            _managerPasswords["Петров Петр Петрович"] = "admin123";
            _managerPasswords["Смирнова Ольга Владимировна"] = "manager456";
            _managerPasswords["Иванова Екатерина Дмитриевна"] = "director789";

            CreateControls();
        }

        // Публичные методы для доступа из ManagerForm
        public static void AddEmployeePassword(string fullName, string password)
        {
            if (!_employeePasswords.ContainsKey(fullName))
                _employeePasswords.Add(fullName, password);
        }

        public static bool EmployeeExists(string fullName) => _employeePasswords.ContainsKey(fullName);
        public static void RemoveEmployeePassword(string fullName)
        {
            if (_employeePasswords.ContainsKey(fullName))
                _employeePasswords.Remove(fullName);
        }

        public static bool CheckEmployeePassword(string fullName, string password)
        {
            return _employeePasswords.ContainsKey(fullName) && _employeePasswords[fullName] == password;
        }

        public static bool CheckManagerPassword(string fullName, string password)
        {
            return _managerPasswords.ContainsKey(fullName) && _managerPasswords[fullName] == password;
        }

        private void CreateControls()
        {
            int centerX = (this.Width - 340) / 2;
            int y = 40;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "🏥 Больничная система";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location = new Point(centerX - 20, y);
            lblTitle.Size = new Size(380, 45);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);
            y += 70;

            // Разделительная линия
            Panel line = new Panel();
            line.Height = 2;
            line.Width = 340;
            line.BackColor = Color.FromArgb(200, 200, 200);
            line.Location = new Point(centerX, y);
            this.Controls.Add(line);
            y += 20;

            // Роль
            lblRole = new Label();
            lblRole.Text = "Выберите роль:";
            lblRole.Font = new Font("Segoe UI", 11);
            lblRole.ForeColor = Color.FromArgb(44, 62, 80);
            lblRole.Location = new Point(centerX, y);
            lblRole.Size = new Size(340, 25);
            this.Controls.Add(lblRole);
            y += 30;

            cmbRole = new ComboBox();
            cmbRole.Location = new Point(centerX, y);
            cmbRole.Size = new Size(340, 32);
            cmbRole.Font = new Font("Segoe UI", 11);
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(new string[] { "👔 Менеджер", "👩‍⚕️ Сотрудник" });
            cmbRole.SelectedIndex = 0;
            cmbRole.SelectedIndexChanged += CmbRole_SelectedIndexChanged;
            this.Controls.Add(cmbRole);
            y += 55;

            // ФИО
            lblName = new Label();
            lblName.Text = "ФИО:";
            lblName.Font = new Font("Segoe UI", 11);
            lblName.ForeColor = Color.FromArgb(44, 62, 80);
            lblName.Location = new Point(centerX, y);
            lblName.Size = new Size(340, 25);
            this.Controls.Add(lblName);
            y += 28;

            txtName = new TextBox();
            txtName.Location = new Point(centerX, y);
            txtName.Size = new Size(340, 32);
            txtName.Font = new Font("Segoe UI", 11);
            // Валидация: только буквы, пробел, дефис
            txtName.KeyPress += (s, ev) =>
            {
                if (!char.IsLetter(ev.KeyChar) && ev.KeyChar != ' ' && ev.KeyChar != '-' && ev.KeyChar != 8)
                    ev.Handled = true;
            };
            this.Controls.Add(txtName);
            y += 55;

            // Пароль
            lblPassword = new Label();
            lblPassword.Text = "Пароль:";
            lblPassword.Font = new Font("Segoe UI", 11);
            lblPassword.ForeColor = Color.FromArgb(44, 62, 80);
            lblPassword.Location = new Point(centerX, y);
            lblPassword.Size = new Size(340, 25);
            this.Controls.Add(lblPassword);
            y += 28;

            txtPassword = new TextBox();
            txtPassword.Location = new Point(centerX, y);
            txtPassword.Size = new Size(340, 32);
            txtPassword.Font = new Font("Segoe UI", 11);
            txtPassword.UseSystemPasswordChar = true;
            this.Controls.Add(txtPassword);
            y += 50;

            // Кнопка входа
            btnLogin = new Button();
            btnLogin.Text = "🔐 Войти в систему";
            btnLogin.Location = new Point(centerX + 70, y);
            btnLogin.Size = new Size(200, 45);
            btnLogin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnLogin.BackColor = Color.FromArgb(46, 204, 113);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += BtnLogin_Click;
            this.Controls.Add(btnLogin);
        }

        private void CmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isEmployee = cmbRole.SelectedItem.ToString().Contains("Сотрудник");
            if (isEmployee)
            {
                txtName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtName.AutoCompleteSource = AutoCompleteSource.CustomSource;
                var source = new AutoCompleteStringCollection();
                source.AddRange(_employeeNames.ToArray());
                txtName.AutoCompleteCustomSource = source;
                txtName.Text = "";
            }
            else
            {
                txtName.AutoCompleteMode = AutoCompleteMode.None;
                txtName.Text = "";
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string role = cmbRole.SelectedItem.ToString();
            string fullName = txtName.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Введите ФИО!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (role.Contains("Менеджер"))
            {
                if (CheckManagerPassword(fullName, password))
                {
                    this.Hide();
                    new ManagerForm(fullName).ShowDialog();
                    this.Close();
                }
                else
                    MessageBox.Show("Неверное ФИО или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (!_employeeNames.Contains(fullName))
                {
                    MessageBox.Show("Сотрудник с таким ФИО не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (CheckEmployeePassword(fullName, password))
                {
                    this.Hide();
                    new EmployeeForm(fullName).ShowDialog();
                    this.Close();
                }
                else
                    MessageBox.Show("Неверный пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}