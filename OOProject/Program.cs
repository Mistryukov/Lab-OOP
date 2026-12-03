using PersonLib;

internal class Program
{
    private static void Main(string[] args)
    {
        //Демонстрация правильности работы
       Person PersonOne = new Person(true);
       Person PersonTwo = new Person("Илья", "Муромец", 52, Sex.Male);
       Person PersonThree = new Person("Хилари", "Клинтон", 66, Sex.Female);
       Person PersonFour = new Person("Змей", "Тугарин", 28, Sex.Male);
       Person PersonFive = new Person("Добрыня", "Никитич", 48, Sex.Male);
       Person PersonSix = new Person("Джейн", "Доу", 30, Sex.Female);
        
        //Создание списков персон   
        PersonList FirstList = new PersonList();
        FirstList.Add(PersonOne);
        FirstList.Add(PersonTwo);
        FirstList.Add(PersonThree);
        
        PersonList SecondList = new PersonList();
        SecondList.Add(PersonFour);
        SecondList.Add(PersonFive);
        SecondList.Add(PersonSix);

        //Вывод содержимого списков на экран
        Console.WriteLine(
            "Нажмите любую клавишу " +
            "для отображения содержимого списков"
            );
        Console.ReadKey();
        Console.WriteLine();
        Console.Clear();
        
        Console.WriteLine(
            "В первом списке " + FirstList.Count + " человека: "
            );
        ListInfo(FirstList);
        Console.WriteLine(
            "Во втором списке " + SecondList.Count + " человека: "
            );
        ListInfo(SecondList);
        
        //Добавление нового человека в первый список
        Console.WriteLine(
            "Нажмите любую клавишу для добавления человека в 1 список"
            );
        Console.ReadKey();
        Console.WriteLine();
        Console.Clear();
        
        Person PersonSeven = new Person("Тест", "Тестова", 67, Sex.Female);
        FirstList.Add(PersonSeven);
        
        Console.WriteLine("В первый список добавлен следующий человек:");
        Console.WriteLine(FirstList[3].GetInfo());
        Console.WriteLine("Состав первого списка:");
        ListInfo(FirstList);
        
        //Копирование второго человека из 1 списка в конец 2 списка
        Console.WriteLine(
            "Нажмите любую клавишу для копирования человека из 1 списка"
            );
        Console.ReadKey();
        Console.WriteLine();
        Console.Clear();
        
        SecondList.Add(FirstList[1]);
        
        Console.WriteLine("Проверка копирования человека");
        Console.WriteLine("Первый список: ");
        ListInfo(FirstList);
        Console.WriteLine("Второй список: ");
        ListInfo(SecondList);
        
        //Удаление второго человека из 1 списка
        Console.WriteLine(
            "Нажмите любую клавишу для удаления человека из 1 списка"
            );
        Console.ReadKey();
        Console.WriteLine();
        Console.Clear();
        
        FirstList.RemoveAt(1);
        
        Console.WriteLine("Проверка удаления человека");
        Console.WriteLine("Первый список: ");
        ListInfo(FirstList);
        Console.WriteLine("Второй список: ");
        ListInfo(SecondList);
        
        //Очистка второго списка
        Console.WriteLine("Нажмите любую клавишу для очистки 2 списка");
        Console.ReadKey();
        Console.WriteLine();
        Console.Clear();
        
        SecondList.ClearList();
        Console.WriteLine("Проверка очистки списка");
        Console.WriteLine(
            "Во втором списке " + SecondList.Count + " человек: "
            );
        ListInfo(SecondList);
        
        //Создание персоны через консольный ввод
        Person NewPerson = CreatePerson();
        Console.WriteLine(NewPerson.GetInfo());
        
        //Создание рандомной персоны
        Person RandomPerson = Person.GetRandomPerson();
        Console.WriteLine(RandomPerson.GetInfo());
    }


    /// <summary>
    /// Создает персону путем заполнения всех полей поочередно 
    /// через консольный ввод
    /// </summary>
    /// <returns>Заполненный объект класса Person</returns>
    static Person CreatePerson()
    {
        //TODO: RSDN+
        Person temporaryPerson = new();

        var actionList = new List<Tuple<string, Action<string>>>()
        {
            new("Введите имя (только ru/eng символы): ",
                (input) =>
                {
                    temporaryPerson.Name = input;
                }),
            new("Введите фамилию (только ru/eng символы): ",
                (input) =>
                {
                    temporaryPerson.Surname = input;
                }),
            new($"Введите возраст от {Person.MinAge} до {Person.MaxAge}: ",
                (input) =>
                {
                    int parsedAge = int.Parse(input);
                    temporaryPerson.Age = parsedAge;
                }),
            new("Введите пол (0 - Мужчина, 1 - Женщина): ",
                (input) =>
                {
                    string innerInput = input ?? string.Empty;
                    switch (innerInput)
                    {
                        case "0":
                        {
                            temporaryPerson.Sex = Sex.Male;
                            break;
                        }

                        case "1":
                        {
                            temporaryPerson.Sex = Sex.Female;
                            break;
                        }

                        default:
                        {
                            throw new ArgumentException(
                                "Ошибка, введите 0 или 1");
                        }
                    }
                }),
        };

        foreach (var action in actionList)
        {
            ActionHandler(action.Item1, action.Item2);
        }

        return temporaryPerson;
    }


    /// <summary>
    /// Выводит в консоль данные о всех персонах, находящихся в списке
    /// </summary>
    /// <param name="list"></param>
    public static void ListInfo(PersonList list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Console.WriteLine(list[i].GetInfo());
        }
    }


    /// <summary>
    /// Метод проверки вводимых данных
    /// </summary>
    /// <param name="message">
    /// Аргумент для передачи строки в метод при его вызове
    /// </param>
    /// <param name="action">
    /// Сохраняет и передает введеное в консоли значение
    /// </param>
    private static void ActionHandler(string message, Action<string> action)
    {
        while (true)
        {
            Console.Write(message);

            try
            {
                string input = Console.ReadLine();
                action(input);
                return;
            }
            catch (Exception exception)
            {
                if (exception.GetType() == typeof(ArgumentException)
                    || exception.GetType() == typeof(FormatException)
                    || exception.GetType() == 
                    typeof(ArgumentOutOfRangeException))
                {
                    Console.WriteLine($"Ошибка: {exception.Message}");
                }
            }
        }
    }
}
    