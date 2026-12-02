using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;

namespace PersonLib
{
    /// <summary>
    /// Предоставляет набор методов взаимодействия со строками и 
    /// приведением их к определенному формату
    /// </summary>
    public static class StringFormat
    {
        /// <summary>
        /// Русский формат для имен-фамилий
        /// </summary>
        public const string RussianPattern = 
            @"^[А-Яа-яЁё]+(?:[ -][А-Яа-яЁё]+)*$";

        /// <summary>
        /// Английский формат для имен-фамилий
        /// </summary>
        public const string EnglishPattern = 
            @"^[A-Za-z]+(?:[ -][A-Za-z]+)*$";

        /// <summary>
        /// Обрабатывает входную строку, приводя ее к заданному формату 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="fieldName"></param>
        /// <returns>Строка, приведенная под формат одного языка</returns>
        /// <exception cref="ArgumentException"></exception>
        public static string Verificate(string value, string fieldName)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException(
                    $"{fieldName} не может быть пустым");
            }

            if (!Regex.IsMatch(value, RussianPattern)
                && !Regex.IsMatch(value, EnglishPattern))
            {
                throw new ArgumentException(
                    "Введенные данные не соответствуют формату"
                    );
            }

            string[] words = value.ToLower().Split(' ', '-');

            for (int i = 0; (i < words.Length); i++)
            {
                char[] letters = words[i].ToCharArray();
                letters[0] = Char.ToUpper(letters[0]);
                words[i] = string.Join("", letters);
            }
            return string.Join("-", words);
        }
        
        /// <summary>
        /// Проверка совпадения языка имени и фамилии
        /// </summary>
        /// <param name="name"></param>
        /// <param name="surname"></param>
        /// <exception cref="ArgumentException"></exception>
        public static void CompareLanguage(string name, string surname)
        {
            if (!string.IsNullOrEmpty(name) &&
                !string.IsNullOrEmpty(surname))
            {
                if (Regex.IsMatch(name, RussianPattern) !=
                    Regex.IsMatch(surname, RussianPattern))
                {
                    throw new ArgumentException(
                        "Язык имени и фамилии не совпадают");
                }
            }
            
        }      
    }
}
