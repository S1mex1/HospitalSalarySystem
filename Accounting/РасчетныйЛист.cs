using System;

namespace HospitalApp.Accounting
{
    public class РасчетныйЛист
    {
        private int _idСотрудника;
        private string _фио;
        private int _месяц;
        private int _год;
        private double _базоваяОплата;
        private double _оплатаЗаПереработку;
        private double _оплатаЗаНочные;
        private double _премия;
        private double _итогоЗарплата;

        public РасчетныйЛист(int id, string фио, int месяц, int год)
        {
            _idСотрудника = id;
            _фио = фио;
            _месяц = месяц;
            _год = год;
        }

        public int IdСотрудника => _idСотрудника;
        public string ФИО => _фио;
        public int Месяц => _месяц;
        public int Год => _год;
        public double БазоваяОплата => _базоваяОплата;
        public double Премия => _премия;
        public double ОплатаНочные => _оплатаЗаНочные;
        public double ИтогоЗарплата => _итогоЗарплата;

        public void SetБазоваяОплата(double сумма) => _базоваяОплата = сумма;
        public void SetОплатаЗаПереработку(double сумма) => _оплатаЗаПереработку = сумма;
        public void SetОплатаЗаНочные(double сумма) => _оплатаЗаНочные = сумма;
        public void SetПремия(double сумма) => _премия = сумма;

        public void РассчитатьИтогоЗарплату()
        {
            _итогоЗарплата = _базоваяОплата + _оплатаЗаПереработку + _оплатаЗаНочные + _премия;
        }

        private string ПолучитьНазваниеМесяца()
        {
            string[] месяцы = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
                                "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
            if (_месяц >= 1 && _месяц <= 12)
                return месяцы[_месяц - 1];
            return "Неизвестно";
        }

        public void РаспечататьЛист()
        {
            Console.WriteLine($"\nРасчётный лист: {_фио}");
            Console.WriteLine($"Период: {ПолучитьНазваниеМесяца()} {_год}");
            Console.WriteLine($"Базовая оплата: {_базоваяОплата:C}");
            Console.WriteLine($"Премия: {_премия:C}");
            Console.WriteLine($"Оплата ночных: {_оплатаЗаНочные:C}");
            Console.WriteLine($"ИТОГО: {_итогоЗарплата:C}");
        }
    }
}