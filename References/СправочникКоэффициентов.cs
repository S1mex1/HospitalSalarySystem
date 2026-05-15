using System;
using System.Collections.Generic;
using HospitalApp.Enums;

namespace HospitalApp.References
{
    public class СправочникКоэффициентов
    {
        private static СправочникКоэффициентов _instance;
        private static readonly object _lock = new object();

        private СправочникКоэффициентов() { }

        public static СправочникКоэффициентов GetInstance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new СправочникКоэффициентов();
                }
            }
            return _instance;
        }

        public double ПолучитьКоэфПереработки(ТипСотрудника тип)
        {
            return тип == ТипСотрудника.ВРАЧ ? 1.5 : 1.5;
        }

        public double ПолучитьКоэфНочных(ТипСотрудника тип)
        {
            return тип == ТипСотрудника.ВРАЧ ? 1.35 : 1.25;
        }

        public double ПолучитьПремиюЗаКатегорию(ТипСотрудника тип, object категория)
        {
            if (тип == ТипСотрудника.ВРАЧ && категория is КатегорияВрача врачКат)
            {
                return врачКат switch
                {
                    КатегорияВрача.ВЫСШАЯ => 3400,
                    КатегорияВрача.ПЕРВАЯ => 1100,
                    КатегорияВрача.ВТОРАЯ => 750,
                    _ => 0
                };
            }
            else if (тип == ТипСотрудника.МЕДСЕСТРА && категория is КатегорияМедсестры медсКат)
            {
                return медсКат switch
                {
                    КатегорияМедсестры.ВЫСШАЯ => 1913,
                    КатегорияМедсестры.ПЕРВАЯ => 525,
                    КатегорияМедсестры.ВТОРАЯ => 375,
                    _ => 0
                };
            }
            return 0;
        }

        public double РассчитатьПремиюЗаОперации(int количество) => количество * 1000;
        public double РассчитатьПремиюЗаПроцедуры(int количество) => количество * 200;

        public void УстановитьКоэффициенты(double врачПерераб, double врачНочн, double медсПерераб, double медсНочн) { }
        public void УстановитьПланы(int операции, int процедуры) { }
        public void ПоказатьНастройки() { }
    }
}