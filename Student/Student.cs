using System;
using System.Windows.Controls;

namespace Student
{
    // Интерфейсную ссылку нельзя использовать для доступа к любым другим переменным и методам
    // Клонирование - создание копии объекта. Копия объекта называется клоном.
    // Содержит всего один метод CompareTo(), возвращающий результат сравнения двух объектов – текущего и переданного ему в качестве параметра
    // override используется для изменения поведения виртуальных методов, определенных в базовом классе.
    public class StudentRSSK : IPerson, IPrint, IComparable, ICloneable
    {
        private string _firstName;    // Имя
        private string _lastName;    // Фамилия
        private int _age;           // Возраст
        private int _studentID;    // Номер студ. зачётки 


        public string First //свойство 1
        { get { return _firstName; } 
          set { if(value == _firstName) throw new ArgumentNullException("Проверить Имя студента!");
                if (value.Any(char.IsDigit)) throw new ArgumentException("Имя студента не должно содержать цифры!"); _firstName = value; }
        }

        public string Last //свойство 2
        { get { return _lastName; }
          set { if (value == null) throw new ArgumentNullException("Проверить Фамилию студента!");
                if (value.Any(char.IsDigit)) throw new ArgumentException("Фамилия студента не должна содержать цифры!"); _lastName = value; } 
        }

        public int Age //свойство 3
        { get { return _age; } 
          set { if (value >= 16 && value <= 45) _age = value;  else throw new ArgumentException("Возраст должен быть от 16 до 45 лет");} 
        }

        public int StudentId //свойство 4
        { get { return _studentID; } 
          set { if (value == 0) throw new ArgumentNullException("ID студента должен быть положительным числом!"); 
               string idString = value.ToString(); if (idString.Length != 7) throw new ArgumentException("ID студента должен содержать ровно 7 цифр!"); _studentID = value; }
        }

        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public StudentRSSK()
        {
            _firstName = "Не указано";
            _lastName = "Не указано";
            _age = 0;
            _studentID = 0000000;
        }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        /// <param name="firstName"></param>
        /// <param name="lastName"></param>
        /// <param name="age"></param>
        /// <param name="studentId"></param>
        public StudentRSSK(string firstName, string lastName, int age, int studentId)
        {
            First = firstName;
            Last = lastName;
            Age = age;
            StudentId = studentId;
        }


        /// <summary>
        /// Реализация интерфейса IPrint Формирование строки информации о студенте
        /// </summary>
        /// <returns></returns>
        public string GetInfo()
        {
            return $"Студент: {Last} {First}\nВозраст: {Age}\nСтуденческий билет: {StudentId}.";
        }

        /// <summary>
        /// Реализация интерфейса IComparable cравнение студентов по фамилии
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public int CompareTo(object obj)
        {
            StudentRSSK temp = (StudentRSSK)obj;
            if (String.Compare(this._lastName, temp._lastName) > 0) return 1;
            if (String.Compare(this._lastName, temp._lastName) < 0) return -1;
            return 0;
        }

        /// <summary>
        /// Реализация интерфейса ICloneable создание клона объекта (глубокое копирование)
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            StudentRSSK clone = new StudentRSSK();
            clone._firstName = this._firstName;
            clone._lastName = this._lastName;
            clone._age = this._age;
            clone._studentID = this._studentID;
            return clone;
        }

        /// <summary>
        /// Переопределение метода Object Строковое представление
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return Last + " " + First + " (" + StudentId + ")";
        }

    }

}
