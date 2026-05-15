using System;
using System.Drawing;
using System.Windows.Forms;
using HospitalApp.Models;
using HospitalApp.Enums;
using HospitalApp.Departments;
using HospitalApp.Accounting;

namespace HospitalApp
{
    public class Form1 : Form
    {
        private Отделение хирургия;
        private Бухгалтерия бухгалтерия;
        private RichTextBox txtLog;
        private Button btnEmployees;
        private Button btnCalculate;
        private Button btnReport;
        private Button btnClear;

        public Form1()
        {
            this.Text = "Больничная система (Томск, 2026)";
            this.Size = new Size(850, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            CreateControls();
            InitSystem();
        }

        private void CreateControls()
        {
            int y = 20;
            int btnWidth = 180;
            int btnHeight = 40;

            btnEmployees = new Button();
            btnEmployees.Text = "📋 Сотрудники";
            btnEmployees.Location = new Point(20, y);
            btnEmployees.Size = new Size(btnWidth, btnHeight);
            btnEmployees.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnEmployees.BackColor = Color.LightBlue;
            btnEmployees.Click += BtnEmployees_Click;
            this.Controls.Add(btnEmployees);

            btnCalculate = new Button();
            btnCalculate.Text = "💰 Рассчитать зарплату";
            btnCalculate.Location = new Point(20 + btnWidth + 10, y);
            btnCalculate.Size = new Size(btnWidth, btnHeight);
            btnCalculate.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCalculate.BackColor = Color.LightGreen;
            btnCalculate.Click += BtnCalculate_Click;
            this.Controls.Add(btnCalculate);

            btnReport = new Button();
            btnReport.Text = "📊 Отчёт";
            btnReport.Location = new Point(20 + (btnWidth + 10) * 2, y);
            btnReport.Size = new Size(btnWidth, btnHeight);
            btnReport.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnReport.BackColor = Color.LightYellow;
            btnReport.Click += BtnReport_Click;
            this.Controls.Add(btnReport);

            btnClear = new Button();
            btnClear.Text = "🗑️ Очистить";
            btnClear.Location = new Point(20 + (btnWidth + 10) * 3, y);
            btnClear.Size = new Size(btnWidth, btnHeight);
            btnClear.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClear.BackColor = Color.LightGray;
            btnClear.Click += BtnClear_Click;
            this.Controls.Add(btnClear);

            txtLog = new RichTextBox();
            txtLog.Location = new Point(20, y + btnHeight + 10);
            txtLog.Size = new Size(btnWidth * 4 + 30, 450);
            txtLog.Font = new Font("Consolas", 10);
            txtLog.ReadOnly = true;
            txtLog.BackColor = Color.White;
            this.Controls.Add(txtLog);
        }

        private void InitSystem()
        {
            бухгалтерия = new Бухгалтерия();
            хирургия = new Отделение("Хирургическое отделение");

            var врач = new Врач("Иванов", "Иван", "Иванович", 50000,
                                 "Хирург", КатегорияВрача.ВЫСШАЯ, "Томск");
            var медсестра = new Медсестра("Козлова", "Анна", "Сергеевна", 35000,
                                            "Хирургия", КатегорияМедсестры.ВЫСШАЯ, "Томск");

            врач.ПровестиОперацию();
            врач.ПровестиОперацию();
            врач.ДобавитьНочнуюСмену(8);
            врач.ДобавитьНочнуюСмену(8);
            врач.ОтработанныеЧасы = 165;
            врач.НормаЧасов = 160;

            медсестра.УчаствоватьВОперации();
            медсестра.УчаствоватьВОперации();
            медсестра.ДобавитьНочнуюСмену(8);
            медсестра.ОтработанныеЧасы = 160;
            медсестра.НормаЧасов = 160;

            хирургия.ДобавитьСотрудника(врач);
            хирургия.ДобавитьСотрудника(медсестра);
        }

        private void ClearLog() => txtLog.Clear();
        private void AddLog(string text) => txtLog.AppendText(text + Environment.NewLine);

        private void BtnEmployees_Click(object sender, EventArgs e)
        {
            ClearLog();
            AddLog("========== СОТРУДНИКИ ==========\n");

            foreach (var врач in хирургия.ПолучитьВрачей())
            {
                AddLog($"ВРАЧ: {врач.ФИО}");
                AddLog($"  Специализация: {врач.Специализация}");
                AddLog($"  Категория: {врач.Категория}");
                AddLog($"  Ставка: {врач.Ставка:C}");
                AddLog($"  Премия: {врач.РассчитатьПремию():C}");
                AddLog($"  Итого: {врач.РассчитатьЗарплату():C}\n");
            }

            foreach (var медсестра in хирургия.ПолучитьМедсестёр())
            {
                AddLog($"МЕДСЕСТРА: {медсестра.ФИО}");
                AddLog($"  Отделение: {медсестра.Отделение}");
                AddLog($"  Категория: {медсестра.Категория}");
                AddLog($"  Ставка: {медсестра.Ставка:C}");
                AddLog($"  Премия: {медсестра.РассчитатьПремию():C}");
                AddLog($"  Итого: {медсестра.РассчитатьЗарплату():C}\n");
            }
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            ClearLog();
            AddLog("========== ФОРМИРОВАНИЕ РАСЧЁТНЫХ ЛИСТОВ ==========\n");
            бухгалтерия.РассчитатьЗарплатуДляОтделения(хирургия, 3, 2026);
            AddLog("\n========== РАСЧЁТНЫЕ ЛИСТЫ ==========\n");
            бухгалтерия.ПоказатьВсеРасчетныеЛисты();
            AddLog($"\nСредняя зарплата: {бухгалтерия.ПолучитьСреднююЗарплату():C}");
        }

        private void BtnReport_Click(object sender, EventArgs e)
        {
            ClearLog();
            AddLog(хирургия.ПолучитьОтчётПоЗарплатамКакСтроку());
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearLog();
        }
    }
}