using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Text;
using HospitalApp.Models;
using HospitalApp.Enums;
using HospitalApp.Departments;
using HospitalApp.Accounting;

namespace HospitalApp
{
    public class ManagerForm : Form
    {
        private string _managerName;
        private Отделение хирургия;
        private Отделение терапия;
        private Бухгалтерия бухгалтерия;
        private TabControl tabControl;
        private ListView listViewEmployees;
        private RichTextBox txtLog;
        private RichTextBox txtSalaryLog;

        // Элементы управления вкладки "Управление"
        private TextBox txtFullName;
        private CheckBox chkNoPatronymic;
        private TextBox txtSalaryInput;    // ручной ввод оклада (только цифры)
        private TextBox txtHoursInput;     // ручной ввод отработанных часов (только цифры)
        private TextBox txtNormInput;      // ручной ввод нормы часов (только цифры)
        private ComboBox cmbPosition, cmbCategory, cmbDepartment;
        private Button btnAdd, btnEdit, btnDelete, btnSave;
        private int _selectedEmployeeId = -1;

        public ManagerForm(string managerName)
        {
            _managerName = managerName;
            this.Text = $"Панель управления - Директор: {_managerName}";
            this.Size = new Size(1300, 900);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            InitSystem();
            CreateControls();
            LoadEmployees();
        }

        private void InitSystem()
        {
            бухгалтерия = new Бухгалтерия();
            хирургия = new Отделение("Хирургическое отделение");
            терапия = new Отделение("Терапевтическое отделение");

            if (хирургия.КоличествоСотрудников == 0 && терапия.КоличествоСотрудников == 0)
            {
                var врачХирург = new Врач("Иванов", "Иван", "Иванович", 50000, "Хирург", КатегорияВрача.ВЫСШАЯ, "Томск");
                var врачТерапевт = new Врач("Петрова", "Мария", "Сергеевна", 45000, "Терапевт", КатегорияВрача.ПЕРВАЯ, "Томск");
                var врачОртопед = new Врач("Сидоров", "Алексей", "Петрович", 42000, "Ортопед", КатегорияВрача.ВТОРАЯ, "Томск");
                var медсестраХирург = new Медсестра("Козлова", "Анна", "Сергеевна", 35000, "Хирургия", КатегорияМедсестры.ВЫСШАЯ, "Томск");
                var медсестраТерапия = new Медсестра("Новикова", "Елена", "Владимировна", 30000, "Терапия", КатегорияМедсестры.ПЕРВАЯ, "Томск");

                хирургия.ДобавитьСотрудника(врачХирург);
                хирургия.ДобавитьСотрудника(медсестраХирург);
                терапия.ДобавитьСотрудника(врачТерапевт);
                терапия.ДобавитьСотрудника(врачОртопед);
                терапия.ДобавитьСотрудника(медсестраТерапия);

                врачХирург.ПровестиОперацию();
                врачХирург.ПровестиОперацию();
                врачХирург.ДобавитьНочнуюСмену(8);
                врачХирург.ДобавитьНочнуюСмену(8);
                врачХирург.ОтработанныеЧасы = 165;
                врачХирург.НормаЧасов = 160;

                медсестраХирург.УчаствоватьВОперации();
                медсестраХирург.УчаствоватьВОперации();
                медсестраХирург.ДобавитьНочнуюСмену(8);
                медсестраХирург.ОтработанныеЧасы = 160;
                медсестраХирург.НормаЧасов = 160;

                врачТерапевт.ПровестиОперацию();
                врачТерапевт.ОтработанныеЧасы = 155;
                врачОртопед.ПровестиОперацию();
                врачОртопед.ОтработанныеЧасы = 158;
                медсестраТерапия.ОтработанныеЧасы = 150;

                // Генерация паролей для существующих сотрудников
                var all = хирургия.ПолучитьСотрудников().Concat(терапия.ПолучитьСотрудников()).ToList();
                foreach (var emp in all)
                {
                    if (!LoginForm.EmployeeExists(emp.ФИО))
                        LoginForm.AddEmployeePassword(emp.ФИО, new Random().Next(100000, 999999).ToString());
                }
            }
        }

        private void CreateControls()
        {
            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            this.Controls.Add(tabControl);

            TabPage empPage = new TabPage("👥 Сотрудники");
            TabPage managePage = new TabPage("✏️ Управление");
            TabPage reportPage = new TabPage("📊 Отчёты");
            TabPage salaryPage = new TabPage("💰 Зарплата");

            tabControl.TabPages.Add(empPage);
            tabControl.TabPages.Add(managePage);
            tabControl.TabPages.Add(reportPage);
            tabControl.TabPages.Add(salaryPage);

            SetupEmployeesPage(empPage);
            SetupManagePage(managePage);
            SetupReportsPage(reportPage);
            SetupSalaryPage(salaryPage);
        }

        private void SetupEmployeesPage(TabPage page)
        {
            Panel pnlButtons = new Panel { Height = 35, Dock = DockStyle.Top, BackColor = Color.FromArgb(240, 248, 255) };
            Button btnRefresh = new Button { Text = "🔄 Обновить", Location = new Point(10, 5), Size = new Size(100, 25) };
            btnRefresh.Click += (s, e) => LoadEmployees();
            pnlButtons.Controls.Add(btnRefresh);
            page.Controls.Add(pnlButtons);

            listViewEmployees = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 10),
                MultiSelect = false
            };
            listViewEmployees.Columns.Add("№", 40);
            listViewEmployees.Columns.Add("ФИО", 250);
            listViewEmployees.Columns.Add("Должность", 100);
            listViewEmployees.Columns.Add("Отделение", 130);
            listViewEmployees.Columns.Add("Оклад", 120);
            listViewEmployees.Columns.Add("Отработано", 100);
            listViewEmployees.Columns.Add("Норма", 80);
            listViewEmployees.SelectedIndexChanged += (s, e) => LoadSelectedEmployee();
            page.Controls.Add(listViewEmployees);
        }

        private void SetupManagePage(TabPage page)
        {
            GroupBox grp = new GroupBox { Text = "Данные сотрудника", Location = new Point(20, 20), Size = new Size(550, 530), Font = new Font("Segoe UI", 10) };
            int y = 35, spacing = 50;

            // ФИО
            Label lblFullName = new Label { Text = "ФИО (Фамилия Имя Отчество):", Location = new Point(20, y), Size = new Size(250, 25) };
            grp.Controls.Add(lblFullName);
            txtFullName = new TextBox { Location = new Point(20, y + 25), Size = new Size(350, 25) };
            txtFullName.KeyPress += (s, ev) =>
            {
                if (!char.IsLetter(ev.KeyChar) && ev.KeyChar != ' ' && ev.KeyChar != '-' && ev.KeyChar != 8)
                    ev.Handled = true;
            };
            grp.Controls.Add(txtFullName);
            chkNoPatronymic = new CheckBox { Text = "Без отчества", Location = new Point(380, y + 25), Size = new Size(120, 25) };
            grp.Controls.Add(chkNoPatronymic);
            y += spacing + 10;

            // Должность
            grp.Controls.Add(new Label { Text = "Должность:", Location = new Point(20, y), Size = new Size(100, 25) });
            cmbPosition = new ComboBox { Location = new Point(120, y), Size = new Size(200, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPosition.Items.AddRange(new string[] { "Врач", "Медсестра" });
            cmbPosition.SelectedIndex = 0;
            cmbPosition.SelectedIndexChanged += (s, e) => UpdateCategoryList();
            grp.Controls.Add(cmbPosition);
            y += spacing;

            // Категория
            grp.Controls.Add(new Label { Text = "Категория:", Location = new Point(20, y), Size = new Size(100, 25) });
            cmbCategory = new ComboBox { Location = new Point(120, y), Size = new Size(200, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cmbCategory);
            y += spacing;

            // Отделение
            grp.Controls.Add(new Label { Text = "Отделение:", Location = new Point(20, y), Size = new Size(100, 25) });
            cmbDepartment = new ComboBox { Location = new Point(120, y), Size = new Size(200, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDepartment.Items.AddRange(new string[] { "Хирургия", "Терапия" });
            cmbDepartment.SelectedIndex = 0;
            grp.Controls.Add(cmbDepartment);
            y += spacing;

            // Оклад (TextBox с валидацией цифр)
            grp.Controls.Add(new Label { Text = "Оклад (руб):", Location = new Point(20, y), Size = new Size(100, 25) });
            txtSalaryInput = new TextBox { Location = new Point(120, y), Size = new Size(150, 25), Text = "35000" };
            txtSalaryInput.KeyPress += (s, ev) => { if (!char.IsDigit(ev.KeyChar) && ev.KeyChar != 8) ev.Handled = true; };
            grp.Controls.Add(txtSalaryInput);
            y += spacing;

            // Отработано часов
            grp.Controls.Add(new Label { Text = "Отработано (ч):", Location = new Point(20, y), Size = new Size(120, 25) });
            txtHoursInput = new TextBox { Location = new Point(140, y), Size = new Size(100, 25), Text = "160" };
            txtHoursInput.KeyPress += (s, ev) => { if (!char.IsDigit(ev.KeyChar) && ev.KeyChar != 8) ev.Handled = true; };
            grp.Controls.Add(txtHoursInput);
            // Норма часов
            grp.Controls.Add(new Label { Text = "Норма (ч):", Location = new Point(260, y), Size = new Size(80, 25) });
            txtNormInput = new TextBox { Location = new Point(340, y), Size = new Size(100, 25), Text = "160" };
            txtNormInput.KeyPress += (s, ev) => { if (!char.IsDigit(ev.KeyChar) && ev.KeyChar != 8) ev.Handled = true; };
            grp.Controls.Add(txtNormInput);
            y += spacing + 10;

            // Кнопки
            btnAdd = new Button { Text = "➕ Добавить", Location = new Point(20, y), Size = new Size(100, 35), BackColor = Color.LightGreen };
            btnAdd.Click += BtnAdd_Click;
            btnEdit = new Button { Text = "✏️ Ред.", Location = new Point(130, y), Size = new Size(80, 35), BackColor = Color.LightBlue };
            btnEdit.Click += BtnEdit_Click;
            btnDelete = new Button { Text = "🗑️ Удалить", Location = new Point(220, y), Size = new Size(90, 35), BackColor = Color.LightCoral };
            btnDelete.Click += BtnDelete_Click;
            btnSave = new Button { Text = "💾 Сохранить", Location = new Point(320, y), Size = new Size(100, 35), BackColor = Color.LightYellow, Visible = false };
            btnSave.Click += BtnSave_Click;
            grp.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnSave });
            page.Controls.Add(grp);
            UpdateCategoryList();
        }

        private void UpdateCategoryList()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(new string[] { "ВЫСШАЯ", "ПЕРВАЯ", "ВТОРАЯ", "БЕЗ_КАТЕГОРИИ" });
            cmbCategory.SelectedIndex = 0;
        }

        private void LoadEmployees()
        {
            listViewEmployees.Items.Clear();
            var all = хирургия.ПолучитьСотрудников().Concat(терапия.ПолучитьСотрудников()).OrderBy(e => e.Id).ToList();
            int i = 1;
            foreach (var emp in all)
            {
                ListViewItem item = new ListViewItem(i.ToString());
                item.SubItems.Add(emp.ФИО);
                item.SubItems.Add(emp is Врач ? "Врач" : "Медсестра");
                item.SubItems.Add(хирургия.ПолучитьСотрудников().Contains(emp) ? "Хирургия" : "Терапия");
                item.SubItems.Add($"{emp.Ставка:N0}");
                item.SubItems.Add(emp.ОтработанныеЧасы.ToString());
                item.SubItems.Add(emp.НормаЧасов.ToString());
                item.Tag = emp.Id;
                item.BackColor = emp is Врач ? Color.FromArgb(230, 240, 255) : Color.FromArgb(255, 245, 230);
                listViewEmployees.Items.Add(item);
                i++;
            }
        }

        private void LoadSelectedEmployee()
        {
            if (listViewEmployees.SelectedItems.Count == 0) return;
            var item = listViewEmployees.SelectedItems[0];
            _selectedEmployeeId = (int)item.Tag;
            var emp = хирургия.ПолучитьСотрудников().Concat(терапия.ПолучитьСотрудников()).FirstOrDefault(e => e.Id == _selectedEmployeeId);
            if (emp == null) return;

            txtFullName.Text = emp.ФИО;
            txtSalaryInput.Text = emp.Ставка.ToString();
            txtHoursInput.Text = emp.ОтработанныеЧасы.ToString();
            txtNormInput.Text = emp.НормаЧасов.ToString();
            chkNoPatronymic.Checked = emp.ФИО.Split(' ').Length < 3;

            if (emp is Врач врач)
            {
                cmbPosition.SelectedItem = "Врач";
                cmbCategory.SelectedItem = врач.Категория.ToString();
            }
            else if (emp is Медсестра мс)
            {
                cmbPosition.SelectedItem = "Медсестра";
                cmbCategory.SelectedItem = мс.Категория.ToString();
            }

            cmbDepartment.SelectedItem = хирургия.ПолучитьСотрудников().Contains(emp) ? "Хирургия" : "Терапия";
            btnSave.Visible = false;
            btnEdit.Enabled = btnDelete.Enabled = btnAdd.Enabled = true;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string full = txtFullName.Text.Trim();
                if (string.IsNullOrEmpty(full)) throw new Exception("Введите ФИО!");
                string[] parts = full.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string lastName, firstName, middleName;
                if (chkNoPatronymic.Checked)
                {
                    if (parts.Length < 2) throw new Exception("Введите фамилию и имя");
                    lastName = parts[0]; firstName = parts[1]; middleName = "";
                }
                else
                {
                    if (parts.Length < 3) throw new Exception("Введите Фамилию, Имя и Отчество");
                    lastName = parts[0]; firstName = parts[1]; middleName = parts[2];
                }

                if (!double.TryParse(txtSalaryInput.Text, out double salary)) throw new Exception("Неверный оклад!");
                if (!int.TryParse(txtHoursInput.Text, out int hours)) hours = 160;
                if (!int.TryParse(txtNormInput.Text, out int norm)) norm = 160;

                string position = cmbPosition.SelectedItem.ToString();
                string category = cmbCategory.SelectedItem.ToString();
                string department = cmbDepartment.SelectedItem.ToString();

                Сотрудник newEmployee;
                if (position == "Врач")
                {
                    var cat = (КатегорияВрача)Enum.Parse(typeof(КатегорияВрача), category);
                    newEmployee = new Врач(lastName, firstName, middleName, salary, department == "Хирургия" ? "Хирург" : "Терапевт", cat, "Томск");
                }
                else
                {
                    var cat = (КатегорияМедсестры)Enum.Parse(typeof(КатегорияМедсестры), category);
                    newEmployee = new Медсестра(lastName, firstName, middleName, salary, department, cat, "Томск");
                }
                newEmployee.ОтработанныеЧасы = hours;
                newEmployee.НормаЧасов = norm;

                if (department == "Хирургия") хирургия.ДобавитьСотрудника(newEmployee);
                else терапия.ДобавитьСотрудника(newEmployee);

                string password = new Random().Next(100000, 999999).ToString();
                LoginForm.AddEmployeePassword(newEmployee.ФИО, password);

                LoadEmployees();
                ClearForm();
                MessageBox.Show($"✅ Сотрудник {full} добавлен!\n\n🔐 Пароль: {password}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedEmployeeId == -1)
            {
                MessageBox.Show("Выберите сотрудника!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            btnSave.Visible = true;
            btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = false;
            txtFullName.ReadOnly = true;
            cmbDepartment.Enabled = false;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var emp = хирургия.ПолучитьСотрудников().Concat(терапия.ПолучитьСотрудников()).FirstOrDefault(e => e.Id == _selectedEmployeeId);
                if (emp == null) throw new Exception("Сотрудник не найден");

                if (!double.TryParse(txtSalaryInput.Text, out double salary)) throw new Exception("Неверный оклад!");
                if (!int.TryParse(txtHoursInput.Text, out int hours)) hours = 160;
                if (!int.TryParse(txtNormInput.Text, out int norm)) norm = 160;

                var ставкаField = typeof(Сотрудник).GetField("_ставка", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var часыField = typeof(Сотрудник).GetField("_отработанныеЧасы", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var нормаField = typeof(Сотрудник).GetField("_нормаЧасов", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                ставкаField?.SetValue(emp, salary);
                часыField?.SetValue(emp, hours);
                нормаField?.SetValue(emp, norm);

                string category = cmbCategory.SelectedItem.ToString();
                if (emp is Врач врач)
                {
                    var catField = typeof(Врач).GetField("_категория", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    var cat = (КатегорияВрача)Enum.Parse(typeof(КатегорияВрача), category);
                    catField?.SetValue(врач, cat);
                }
                else if (emp is Медсестра мс)
                {
                    var catField = typeof(Медсестра).GetField("_категория", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    var cat = (КатегорияМедсестры)Enum.Parse(typeof(КатегорияМедсестры), category);
                    catField?.SetValue(мс, cat);
                }

                LoadEmployees();
                ClearForm();
                MessageBox.Show("✅ Данные обновлены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedEmployeeId == -1)
            {
                MessageBox.Show("Выберите сотрудника!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Удалить сотрудника?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var emp = хирургия.ПолучитьСотрудников().Concat(терапия.ПолучитьСотрудников()).FirstOrDefault(e => e.Id == _selectedEmployeeId);
                if (emp != null)
                {
                    if (хирургия.ПолучитьСотрудников().Contains(emp)) хирургия.УдалитьСотрудника(emp.Id);
                    else терапия.УдалитьСотрудника(emp.Id);
                    if (LoginForm.EmployeeExists(emp.ФИО))
                        LoginForm.RemoveEmployeePassword(emp.ФИО);
                    LoadEmployees();
                    ClearForm();
                    MessageBox.Show("✅ Сотрудник удалён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void ClearForm()
        {
            txtFullName.Text = "";
            txtFullName.ReadOnly = false;
            txtSalaryInput.Text = "35000";
            txtHoursInput.Text = "160";
            txtNormInput.Text = "160";
            cmbPosition.SelectedIndex = 0;
            cmbDepartment.SelectedIndex = 0;
            cmbDepartment.Enabled = true;
            chkNoPatronymic.Checked = false;
            _selectedEmployeeId = -1;
            btnSave.Visible = false;
            btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = true;
            UpdateCategoryList();
        }

        private void SetupReportsPage(TabPage page)
        {
            Panel pnlButtons = new Panel { Height = 45, Dock = DockStyle.Top, BackColor = Color.FromArgb(240, 248, 255) };
            Button btnHirurgia = new Button { Text = "🏥 Хирургия", Location = new Point(10, 8), Size = new Size(120, 30), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnHirurgia.Click += (s, e) => ShowReport("хирургия");
            Button btnTerapia = new Button { Text = "🏥 Терапия", Location = new Point(140, 8), Size = new Size(120, 30), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnTerapia.Click += (s, e) => ShowReport("терапия");
            Button btnAll = new Button { Text = "📊 Общий отчёт", Location = new Point(270, 8), Size = new Size(140, 30), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnAll.Click += (s, e) => ShowReport("все");
            pnlButtons.Controls.AddRange(new Control[] { btnHirurgia, btnTerapia, btnAll });
            page.Controls.Add(pnlButtons);

            txtLog = new RichTextBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 11), ReadOnly = true, BackColor = SystemColors.Control, BorderStyle = BorderStyle.None };
            page.Controls.Add(txtLog);
        }

        private void SetupSalaryPage(TabPage page)
        {
            Panel pnlButtons = new Panel { Height = 45, Dock = DockStyle.Top, BackColor = Color.FromArgb(240, 248, 255) };
            Button btnCalculate = new Button { Text = "💰 Рассчитать", Location = new Point(10, 8), Size = new Size(120, 30), BackColor = Color.LightGreen, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnCalculate.Click += (s, e) => CalculateSalary();
            Button btnExport = new Button { Text = "📎 Экспорт в Excel", Location = new Point(140, 8), Size = new Size(120, 30), BackColor = Color.LightBlue, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnExport.Click += (s, e) => ExportToExcel();
            Button btnOpen = new Button { Text = "📊 Открыть Excel", Location = new Point(270, 8), Size = new Size(120, 30), BackColor = Color.LightYellow, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnOpen.Click += (s, e) => OpenExcelFile();
            pnlButtons.Controls.AddRange(new Control[] { btnCalculate, btnExport, btnOpen });
            page.Controls.Add(pnlButtons);

            txtSalaryLog = new RichTextBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 11), ReadOnly = true, BackColor = SystemColors.Control, BorderStyle = BorderStyle.None };
            page.Controls.Add(txtSalaryLog);
        }

        private void ShowReport(string department)
        {
            txtLog.Clear();
            if (department == "хирургия" || department == "все")
                AppendToLog(txtLog, GetDepartmentReport(хирургия));
            if (department == "терапия" || department == "все")
                AppendToLog(txtLog, GetDepartmentReport(терапия));
            if (department == "все")
            {
                var all = хирургия.ПолучитьСотрудников().Concat(терапия.ПолучитьСотрудников()).ToList();
                double total = хирургия.РассчитатьОбщуюЗарплату() + терапия.РассчитатьОбщуюЗарплату();
                AppendToLog(txtLog, "\n" + new string('═', 85));
                AppendToLog(txtLog, "📊 ОБЩАЯ СВОДКА ПО БОЛЬНИЦЕ");
                AppendToLog(txtLog, new string('─', 85));
                AppendToLog(txtLog, $"👥 Всего сотрудников: {all.Count}");
                AppendToLog(txtLog, $"💰 Фонд оплаты труда: {total:C}");
                AppendToLog(txtLog, $"📊 Средняя зарплата: {total / all.Count:C}");
                AppendToLog(txtLog, $"📍 Районный коэффициент: 1.3 (Томск)");
                AppendToLog(txtLog, $"📈 Повышение 2026: +7.5%");
                AppendToLog(txtLog, new string('═', 85));
            }
        }

        private string GetDepartmentReport(Отделение отделение)
        {
            var sb = new StringBuilder();
            sb.AppendLine(new string('═', 85));
            sb.AppendLine($"🏥 {отделение.Название}");
            sb.AppendLine(new string('═', 85));
            sb.AppendLine($"{"№",-4} {"ФИО",-35} {"Должность",-12} {"Зарплата",15}");
            sb.AppendLine(new string('─', 85));
            int i = 1;
            double total = 0;
            foreach (var врач in отделение.ПолучитьВрачей())
            {
                double s = врач.РассчитатьЗарплату();
                total += s;
                sb.AppendLine($"{i,-4} {врач.ФИО,-35} {"Врач",-12} {s,15:C}");
                i++;
            }
            foreach (var мс in отделение.ПолучитьМедсестёр())
            {
                double s = мс.РассчитатьЗарплату();
                total += s;
                sb.AppendLine($"{i,-4} {мс.ФИО,-35} {"Медсестра",-12} {s,15:C}");
                i++;
            }
            sb.AppendLine(new string('─', 85));
            sb.AppendLine($"💰 ИТОГО: {total,73:C}");
            sb.AppendLine($"📊 СРЕДНЯЯ: {(i > 1 ? total / (i - 1) : 0),71:C}");
            sb.AppendLine(new string('═', 85));
            return sb.ToString();
        }

        private void AppendToLog(RichTextBox rtb, string text) => rtb.AppendText(text + Environment.NewLine);

        private void CalculateSalary()
        {
            Form dialog = new Form();
            dialog.Text = "Выберите период";
            dialog.Size = new Size(300, 200);
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;

            ComboBox cmbMonth = new ComboBox { Location = new Point(20, 30), Size = new Size(200, 25) };
            cmbMonth.Items.AddRange(new string[] { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
                                                   "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" });
            cmbMonth.SelectedIndex = DateTime.Now.Month - 1;
            dialog.Controls.Add(cmbMonth);

            NumericUpDown nudYear = new NumericUpDown { Location = new Point(20, 80), Size = new Size(100, 25), Minimum = 2020, Maximum = 2030, Value = 2026 };
            dialog.Controls.Add(nudYear);

            Button btnOk = new Button { Text = "Рассчитать", Location = new Point(100, 120), Size = new Size(100, 35), DialogResult = DialogResult.OK };
            dialog.Controls.Add(btnOk);

            if (dialog.ShowDialog() != DialogResult.OK) return;

            int month = cmbMonth.SelectedIndex + 1;
            int year = (int)nudYear.Value;

            бухгалтерия = new Бухгалтерия();
            бухгалтерия.РассчитатьЗарплатуДляОтделения(хирургия, month, year);
            бухгалтерия.РассчитатьЗарплатуДляОтделения(терапия, month, year);

            txtSalaryLog.Clear();
            AppendToLog(txtSalaryLog, new string('═', 85));
            AppendToLog(txtSalaryLog, $"РАСЧЁТ ЗАРПЛАТЫ ЗА {cmbMonth.Text} {year}");
            AppendToLog(txtSalaryLog, new string('═', 85));
            AppendToLog(txtSalaryLog, "");

            var all = хирургия.ПолучитьСотрудников().Concat(терапия.ПолучитьСотрудников()).ToList();
            AppendToLog(txtSalaryLog, $"{"№",-4} {"ФИО",-35} {"Должность",-12} {"Зарплата",15}");
            AppendToLog(txtSalaryLog, new string('─', 85));
            int i = 1;
            double total = 0;
            foreach (var emp in all)
            {
                double s = emp is Врач v ? v.РассчитатьЗарплату() : (emp is Медсестра m ? m.РассчитатьЗарплату() : 0);
                total += s;
                AppendToLog(txtSalaryLog, $"{i,-4} {emp.ФИО,-35} {(emp is Врач ? "Врач" : "Медсестра"),-12} {s,15:C}");
                i++;
            }
            AppendToLog(txtSalaryLog, new string('─', 85));
            AppendToLog(txtSalaryLog, $"ИТОГО: {total,76:C}");
            AppendToLog(txtSalaryLog, $"СРЕДНЯЯ: {(total / (i - 1)),73:C}");
            AppendToLog(txtSalaryLog, new string('═', 85));
        }

        private void ExportToExcel()
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "CSV|*.csv";
            dlg.FileName = $"Зарплата_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                var sb = new StringBuilder();
                sb.AppendLine("ID;ФИО;Должность;Отделение;Оклад;Отработано;Норма;Зарплата");
                var all = хирургия.ПолучитьСотрудников().Concat(терапия.ПолучитьСотрудников()).ToList();
                foreach (var e in all)
                {
                    double s = e is Врач v ? v.РассчитатьЗарплату() : (e is Медсестра m ? m.РассчитатьЗарплату() : 0);
                    string d = хирургия.ПолучитьСотрудников().Contains(e) ? "Хирургия" : "Терапия";
                    sb.AppendLine($"{e.Id};{e.ФИО};{(e is Врач ? "Врач" : "Медсестра")};{d};{e.Ставка:F2};{e.ОтработанныеЧасы};{e.НормаЧасов};{s:F2}");
                }
                File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("✅ Экспорт выполнен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void OpenExcelFile()
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "CSV|*.csv";
            if (dlg.ShowDialog() == DialogResult.OK)
                System.Diagnostics.Process.Start(dlg.FileName);
        }
    }
}