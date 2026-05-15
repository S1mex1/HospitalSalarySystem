using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HospitalApp.Models;
using HospitalApp.Enums;
using HospitalApp.Departments;

namespace HospitalApp
{
    public class EmployeeForm : Form
    {
        private string _fullName;
        private RichTextBox txtInfo;
        private Button btnShowSalary;
        private Button btnLogout;
        private Сотрудник _currentEmployee;
        private Panel headerPanel;
        private Label lblWelcome;
        private Label lblPosition;

        public EmployeeForm(string fullName)
        {
            _fullName = fullName;
            this.Text = $"Личный кабинет - {_fullName}";
            this.Size = new Size(700, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            FindEmployee();
            CreateControls();
            ShowEmployeeInfo();
        }

        private void FindEmployee()
        {
            var employees = new Сотрудник[]
            {
                new Врач("Иванов", "Иван", "Иванович", 50000, "Хирург", КатегорияВрача.ВЫСШАЯ, "Томск"),
                new Врач("Петрова", "Мария", "Сергеевна", 45000, "Терапевт", КатегорияВрача.ПЕРВАЯ, "Томск"),
                new Врач("Сидоров", "Алексей", "Петрович", 42000, "Ортопед", КатегорияВрача.ВТОРАЯ, "Томск"),
                new Медсестра("Козлова", "Анна", "Сергеевна", 35000, "Хирургия", КатегорияМедсестры.ВЫСШАЯ, "Томск"),
                new Медсестра("Новикова", "Елена", "Владимировна", 30000, "Терапия", КатегорияМедсестры.ПЕРВАЯ, "Томск")
            };

            _currentEmployee = employees.FirstOrDefault(e => e.ФИО == _fullName);

            if (_currentEmployee != null)
            {
                if (_currentEmployee is Врач врач)
                {
                    врач.ПровестиОперацию();
                    врач.ПровестиОперацию();
                    врач.ДобавитьНочнуюСмену(8);
                    врач.ДобавитьНочнуюСмену(8);
                    врач.ОтработанныеЧасы = 165;
                    врач.НормаЧасов = 160;
                }
                else if (_currentEmployee is Медсестра медсестра)
                {
                    медсестра.УчаствоватьВОперации();
                    медсестра.УчаствоватьВОперации();
                    медсестра.ДобавитьНочнуюСмену(8);
                    медсестра.ОтработанныеЧасы = 160;
                    медсестра.НормаЧасов = 160;
                }
            }
        }

        private void CreateControls()
        {
            // Верхняя панель
            headerPanel = new Panel();
            headerPanel.Height = 120;
            headerPanel.Dock = DockStyle.Top;
            headerPanel.BackColor = Color.FromArgb(52, 73, 94);
            this.Controls.Add(headerPanel);

            // Приветствие
            lblWelcome = new Label();
            lblWelcome.Text = $"Добро пожаловать, {GetShortName(_fullName)}!";
            lblWelcome.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(130, 25);
            lblWelcome.Size = new Size(450, 40);
            headerPanel.Controls.Add(lblWelcome);

            // Должность
            lblPosition = new Label();
            lblPosition.Text = _currentEmployee is Врач ? " Врач" : " Медицинская сестра";
            lblPosition.Font = new Font("Segoe UI", 12);
            lblPosition.ForeColor = Color.FromArgb(200, 200, 200);
            lblPosition.Location = new Point(130, 70);
            lblPosition.Size = new Size(300, 30);
            headerPanel.Controls.Add(lblPosition);

            // Карточка сотрудника
            GroupBox grpCard = new GroupBox();
            grpCard.Text = "📋 ЛИЧНАЯ КАРТОЧКА СОТРУДНИКА";
            grpCard.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            grpCard.ForeColor = Color.FromArgb(52, 73, 94);
            grpCard.Location = new Point(20, 140);
            grpCard.Size = new Size(640, 360);
            grpCard.BackColor = Color.White;
            this.Controls.Add(grpCard);

            txtInfo = new RichTextBox();
            txtInfo.Location = new Point(15, 30);
            txtInfo.Size = new Size(610, 310);
            txtInfo.Font = new Font("Consolas", 11);
            txtInfo.ReadOnly = true;
            txtInfo.BackColor = Color.WhiteSmoke;
            txtInfo.BorderStyle = BorderStyle.None;
            grpCard.Controls.Add(txtInfo);

            // Кнопки
            btnShowSalary = new Button();
            btnShowSalary.Text = " РАССЧИТАТЬ ЗАРПЛАТУ";
            btnShowSalary.Location = new Point(180, 520);
            btnShowSalary.Size = new Size(200, 45);
            btnShowSalary.BackColor = Color.FromArgb(46, 204, 113);
            btnShowSalary.ForeColor = Color.White;
            btnShowSalary.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnShowSalary.FlatStyle = FlatStyle.Flat;
            btnShowSalary.Cursor = Cursors.Hand;
            btnShowSalary.Click += BtnShowSalary_Click;
            this.Controls.Add(btnShowSalary);

            btnLogout = new Button();
            btnLogout.Text = "ВЫЙТИ";
            btnLogout.Location = new Point(400, 520);
            btnLogout.Size = new Size(120, 45);
            btnLogout.BackColor = Color.FromArgb(231, 76, 60);
            btnLogout.ForeColor = Color.White;
            btnLogout.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Click += (s, e) => this.Close();
            this.Controls.Add(btnLogout);
        }

        private Image GetDefaultAvatar()
        {
            Bitmap bmp = new Bitmap(80, 80);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(200, 200, 200));
                g.DrawString("👤", new Font("Segoe UI", 40), Brushes.Gray, new PointF(15, 15));
            }
            return bmp;
        }

        private string GetShortName(string fullName)
        {
            string[] parts = fullName.Split(' ');
            if (parts.Length >= 1)
                return parts[0];
            return fullName;
        }

        private void AppendToLog(RichTextBox rtb, string text)
        {
            rtb.AppendText(text + Environment.NewLine);
        }

        private void ShowEmployeeInfo()
        {
            txtInfo.Clear();

            if (_currentEmployee == null)
            {
                AppendToLog(txtInfo, " Сотрудник не найден в системе.");
                AppendToLog(txtInfo, "Обратитесь к менеджеру для добавления ваших данных.");
                return;
            }

            AppendToLog(txtInfo, "╔══════════════════════════════════════════════════╗");
            AppendToLog(txtInfo, "                ОСНОВНАЯ ИНФОРМАЦИЯ                 ");
            AppendToLog(txtInfo, "╚══════════════════════════════════════════════════╝");
            AppendToLog(txtInfo, "");

            AppendToLog(txtInfo, $" ФИО:              {_currentEmployee.ФИО}");
            AppendToLog(txtInfo, $" Должность:        {(_currentEmployee is Врач ? "Врач" : "Медицинская сестра")}");
            AppendToLog(txtInfo, $" Ставка (оклад):   {_currentEmployee.Ставка:C}");
            AppendToLog(txtInfo, $" Регион:           Томск (районный коэффициент: 1.3)");
            AppendToLog(txtInfo, $" Норма часов:      {_currentEmployee.НормаЧасов} ч");
            AppendToLog(txtInfo, $" Отработано часов: {_currentEmployee.ОтработанныеЧасы} ч");

            if (_currentEmployee is Врач врач)
            {
                AppendToLog(txtInfo, "");
                AppendToLog(txtInfo, " СПЕЦИАЛИЗАЦИЯ:");
                AppendToLog(txtInfo, $"   • Специализация: {врач.Специализация}");
                AppendToLog(txtInfo, $"   • Категория: {врач.Категория}");

                double katBonus = врач.Категория == КатегорияВрача.ВЫСШАЯ ? 3400 :
                                 (врач.Категория == КатегорияВрача.ПЕРВАЯ ? 1100 : 750);
                AppendToLog(txtInfo, $"   • Надбавка за категорию: {katBonus:C}");
                AppendToLog(txtInfo, $"   • Премия за качество: 20% от оклада");
                AppendToLog(txtInfo, $"   • Стоимость операции: 1 000 руб");
            }
            else if (_currentEmployee is Медсестра медсестра)
            {
                AppendToLog(txtInfo, "");
                AppendToLog(txtInfo, " ИНФОРМАЦИЯ:");
                AppendToLog(txtInfo, $"   • Отделение: {медсестра.Отделение}");
                AppendToLog(txtInfo, $"   • Категория: {медсестра.Категория}");

                double katBonus = медсестра.Категория == КатегорияМедсестры.ВЫСШАЯ ? 1913 :
                                 (медсестра.Категория == КатегорияМедсестры.ПЕРВАЯ ? 525 : 375);
                AppendToLog(txtInfo, $"   • Надбавка за категорию: {katBonus:C}");
                AppendToLog(txtInfo, $"   • Премия за качество: 15% от оклада");
                AppendToLog(txtInfo, $"   • Надбавка за интенсивность: 20% от оклада");
                AppendToLog(txtInfo, $"   • Стоимость участия в операции: 300 руб");
            }

            AppendToLog(txtInfo, "");
            AppendToLog(txtInfo, " НОЧНЫЕ СМЕНЫ:");
            AppendToLog(txtInfo, $"   • Процент доплаты: {(_currentEmployee is Врач ? "35%" : "25%")} (ст.154 ТК РФ)");
            AppendToLog(txtInfo, $"   • Ночных смен: {_currentEmployee.НочныеСмены}");
            AppendToLog(txtInfo, $"   • Ночных часов: {_currentEmployee.НочныеЧасы}");

            AppendToLog(txtInfo, "");
            AppendToLog(txtInfo, " ПОВЫШЕНИЕ 2026:");
            AppendToLog(txtInfo, $"   • Повышение зарплаты на 7.5% (майские указы президента)");
        }

        private void BtnShowSalary_Click(object sender, EventArgs e)
        {
            if (_currentEmployee == null)
            {
                MessageBox.Show("Данные сотрудника не найдены!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double salary;
            string должность;

            if (_currentEmployee is Врач врач)
            {
                salary = врач.РассчитатьЗарплату();
                должность = "Врач";
            }
            else if (_currentEmployee is Медсестра медсестра)
            {
                salary = медсестра.РассчитатьЗарплату();
                должность = "Медсестра";
            }
            else
            {
                salary = _currentEmployee.Ставка + _currentEmployee.РассчитатьПремию();
                должность = "Сотрудник";
            }

            string message = $"\n";
            message += $"                        РАСЧЁТ ЗАРПЛАТЫ                       \n";
            message += $"\n\n";
            message += $"Сотрудник: {_currentEmployee.ФИО}\n";
            message += $"Должность: {должность}\n";
            message += $"Оклад: {_currentEmployee.Ставка:C}\n";
            message += $"Премия: {_currentEmployee.РассчитатьПремию():C}\n";
            message += $"Доплата за ночные: {_currentEmployee.РассчитатьДоплатуЗаНочные():C}\n";
            message += $"Районный коэффициент: 1.3\n";
            message += $"Повышение 2026: +7.5%\n";
            message += $"\n ИТОГОВАЯ ЗАРПЛАТА: {salary:C}\n";

            MessageBox.Show(message, "Расчёт зарплаты",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}