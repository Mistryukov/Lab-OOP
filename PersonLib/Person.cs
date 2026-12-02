using System;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Text.RegularExpressions;

namespace PersonLib
{
    /// <summary>
    /// Хранит и предоставляет доступ к набору личной информации о человеке
    /// </summary>
    public class Person
    {        
        //TODO: RSDN +
        /// <summary>
        /// Максимальный возраст
        /// </summary>
        public const int MaxAge = 120;

        //TODO: RSDN +
        /// <summary>
        /// Минимальный   возраст
        /// </summary>
        public const int MinAge = 0;

        /// <summary>
        /// Приватное поле, обозначающее имя персоны
        /// </summary>
        private string _name;

        /// <summary>
        /// Приватное поле, обозначающее фамилию персоны
        /// </summary>
        private string _surname;

        /// <summary>
        /// Приватное поле, обозначающее возраст персоны
        /// </summary>
        private int _age;

        /// <summary>
        /// Свойство объекта класса Person "Имя"
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                //TODO: validation см. след. +
                string verifiedName = StringFormat.Verificate(value, "Имя");
                StringFormat.CompareLanguage(verifiedName, _surname);
                _name = verifiedName;
            }
        }

        /// <summary>
        /// Свойство объекта класса Person "Фамилия"
        /// </summary>
        public string Surname
        {
            get
            {
                return _surname;
            }
            set
            {
                //TODO: validation добавить в стрингформат метод,
                //который будет сравнивать два поступающих значения
                //(имя фамилия в любом порядке) на раскладку (ру/англ) +
                string verifiedSurname = 
                    StringFormat.Verificate(value, "Фамилия");
                StringFormat.CompareLanguage(verifiedSurname, _name);
                _surname = verifiedSurname;
            }
        }

        /// <summary>
        /// Свойство объекта класса Person "Возраст"
        /// </summary>
        public int Age
        {
            get
            {
                return _age;
            }
            set
            {
                if (value > MaxAge || value < MinAge)
                {
                    //TODO: RSDN +
                    //TODO: duplication +
                    throw new ArgumentException(
                        $"Возраст вне допустимого диапазона " +
                        $"({MinAge}-{MaxAge})"
                        );
                }
                _age = value;
            }
        }

        /// <summary>
        /// Свойство объекта класса Person "Пол"
        /// </summary>
        public Sex Sex { get; set; }

        /// <summary>
        /// Конструктор объекта класса Person
        /// </summary>
        /// <param name="name"></param>
        /// <param name="surname"></param>
        /// <param name="age"></param>
        /// <param name="sex"></param>
        public Person(string name, string surname, int age, Sex sex)
        {
            Name = name;
            Surname = surname;
            Age = age;
            Sex = sex;
        }

        //TODO: RSDN+
        /// <summary>
        /// Конструктор пустого объекта класса Person
        /// </summary>
        public Person() {}

        /// <summary>
        /// Конструктор объекта класса Person с параметрами по умолчанию
        /// </summary>
        /// <param name="useDefaults"></param>
        public Person(bool useDefaults)
            : this("Владимир", "Путин", 74, Sex.Male)
        {}

        /// <summary>
        /// Предоставляет все данные о персоне
        /// </summary>
        /// <returns>Строка с информацией из полей персоны</returns>
        public string GetInfo()
        {
            return $" {Name}; {Surname}; {Age}; {Sex}";
        }

        /// <summary>
        /// Создает условно случайную персону из набора имен и фамилий
        /// </summary>
        /// <returns>Заполненный объект класса Person</returns>
        public static Person GetRandomPerson()
        {
            Random random = new Random();
            string[] names = { 
                "Боб", 
                "Джек", 
                "Марти", 
                "Розалия", 
                "Лусия" 
            };
            string[] surnames = { 
                "Браун", 
                "Гонзалес", 
                "Саламанка", 
                "Ричардс", 
                "Трамп" 
            };

            string name = names[random.Next(names.Length)];
            string surname = surnames[random.Next(surnames.Length)];
            int age = random.Next(MinAge, MaxAge);
            Sex sex = (Sex)random.Next(0, 2);

            return new Person(name, surname, age, sex);
        }
    }
}
