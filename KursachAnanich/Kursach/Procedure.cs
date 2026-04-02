using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursach
{
    internal class Procedure
    {
        string procedure1 = "Осмотр";
        string procedure2;
        string procedure3;
        string procedure4;
        string procedure5;
        public string Procedure1
        { get { return procedure1; }}
        public string Procedure2
        { get { return procedure2; } set { procedure2 = value; } }

        public string Procedure3
        { get { return procedure3; } set { procedure3 = value; } }
        public string Procedure4
        { get { return procedure4; } set { procedure4 = value; } }
        public string Procedure5
        { get { return procedure5; } set { procedure5 = value; } }

        public Procedure() : this("Стоматолог")
        { }
        public Procedure(string spesiality)
        {
            if (spesiality == "Стоматолог")
            {
                procedure2 = "Удаление зубного камня";
                procedure3 = "Установление зубной пломбы";
                procedure4 = "Установка зубных протезов";
                procedure5 = "Отбеливание зубов";
            }
            else
            {
                if (spesiality == "Оториноларинголог")
                {
                    procedure2 = "Промывание слухового прохода";
                    procedure3 = "Продувание слуховых труб";
                    procedure4 = "Пневмомассаж барабанной перепонки";
                    procedure5 = "Введение лекарств в полость среднего уха";
                }
                else
                {
                    if (spesiality == "Травматолог")
                    {
                        procedure2 = "Резекция костей";
                        procedure3 = "Стеосинтез переломов костей ";
                        procedure4 = "Артроскопия плечевого сустава";
                        procedure5 = "Эндопротезирование суставов";
                    }
                    else
                    {
                        if (spesiality == "Хирург")
                        {
                            procedure2 = "Проведение операции";
                            procedure3 = "Установка имплантов";
                            procedure4 = "Резекция опухолей";
                            procedure5 = "Удаление тромба";
                        }
                        else { throw new Exception("Такого врача нет"); }
                    }
                }
            }

        }
        public string this[int index]
        {
            get
            {
                if (index == 0)
                { return procedure1; }
                else
                {
                    if (index == 1)
                    { return procedure2; }
                    else
                    {
                        if (index == 2)
                        { return procedure3; }
                        else
                        {
                            if (index == 3)
                            {
                                return procedure4;
                            }
                            else
                            {
                                if (index == 4)
                                { return procedure5; }
                                else { return ""; }
                            }
                        }
                    }
                }
            }
        }

    }
}
