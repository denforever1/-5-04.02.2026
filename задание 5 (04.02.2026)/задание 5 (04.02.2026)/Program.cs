using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("ПРОГРАММА ДЛЯ ОПРЕДЕЛЕНИЯ НОМЕРА ДНЯ НЕДЕЛИ");
        Console.WriteLine("Введите название дня недели на русском языке.");
        Console.WriteLine("Например: понедельник, вторник, среда и т.д.");      

        bool programCompleted = false; // Флаг завершения программы

        while (!programCompleted)
        {
            Console.Write("Введите название дня недели: ");
            string dayName = Console.ReadLine();

            // Приводим ввод к нижнему регистру для удобства сравнения
            string dayNameLower = dayName.ToLower();

            // Убираем лишние пробелы в начале и конце
            dayNameLower = dayNameLower.Trim();

            // ПЕРВЫЙ ВАРИАНТ: с помощью вложенных условных операторов if-else
            Console.WriteLine("ВАРИАНТ 1: С использованием if-else");

            int dayNumberIf = 0; // Номер дня для if-else варианта
            bool dayFoundIf = false; // Найден ли день для if-else варианта

            if (dayNameLower == "понедельник")
            {
                dayNumberIf = 1;
                dayFoundIf = true;
            }
            else if (dayNameLower == "вторник")
            {
                dayNumberIf = 2;
                dayFoundIf = true;
            }
            else if (dayNameLower == "среда")
            {
                dayNumberIf = 3;
                dayFoundIf = true;
            }
            else if (dayNameLower == "четверг")
            {
                dayNumberIf = 4;
                dayFoundIf = true;
            }
            else if (dayNameLower == "пятница")
            {
                dayNumberIf = 5;
                dayFoundIf = true;
            }
            else if (dayNameLower == "суббота")
            {
                dayNumberIf = 6;
                dayFoundIf = true;
            }
            else if (dayNameLower == "воскресенье")
            {
                dayNumberIf = 7;
                dayFoundIf = true;
            }

            // Вывод результата для if-else варианта
            if (dayFoundIf)
            {
                Console.WriteLine($"День недели: {dayName}");
                Console.WriteLine($"Порядковый номер: {dayNumberIf}");
            }
            else
            {
                Console.WriteLine($"Ошибка: '{dayName}' - такого дня недели нет!");
                Console.WriteLine("Пожалуйста, введите правильное название.");
            }

            // ВТОРОЙ ВАРИАНТ: с помощью оператора switch
            Console.WriteLine("ВАРИАНТ 2: С использованием switch");

            int dayNumberSwitch = 0; // Номер дня для switch варианта
            bool dayFoundSwitch = false; // Найден ли день для switch варианта

            // Используем оператор switch для определения номера дня
            switch (dayNameLower)
            {
                case "понедельник":
                    dayNumberSwitch = 1;
                    dayFoundSwitch = true;
                    break;

                case "вторник":
                    dayNumberSwitch = 2;
                    dayFoundSwitch = true;
                    break;

                case "среда":
                    dayNumberSwitch = 3;
                    dayFoundSwitch = true;
                    break;

                case "четверг":
                    dayNumberSwitch = 4;
                    dayFoundSwitch = true;
                    break;

                case "пятница":
                    dayNumberSwitch = 5;
                    dayFoundSwitch = true;
                    break;

                case "суббота":
                    dayNumberSwitch = 6;
                    dayFoundSwitch = true;
                    break;

                case "воскресенье":
                    dayNumberSwitch = 7;
                    dayFoundSwitch = true;
                    break;

                default:
                    // Если день не найден, dayFoundSwitch останется false
                    break;
            }

            // Вывод результата для switch варианта
            if (dayFoundSwitch)
            {
                Console.WriteLine($"День недели: {dayName}");
                Console.WriteLine($"Порядковый номер: {dayNumberSwitch}");
            }
            else
            {
                Console.WriteLine($"Ошибка: '{dayName}' - такого дня недели нет!");
                Console.WriteLine("Пожалуйста, введите правильное название.");
            }

            // Проверяем, совпали ли результаты обоих методов
            if (dayFoundIf && dayFoundSwitch)
            {
                if (dayNumberIf == dayNumberSwitch)
                {
                    Console.WriteLine("Оба метода дали одинаковый результат!");
                }

                // Дополнительная информация о дне
                Console.WriteLine("ДОПОЛНИТЕЛЬНАЯ ИНФОРМАЦИЯ:");
                Console.WriteLine($"День недели: {dayName}");
                Console.WriteLine($"Порядковый номер: {dayNumberIf}");

                // Определяем, рабочий это день или выходной
                if (dayNumberIf >= 1 && dayNumberIf <= 5)
                {
                    Console.WriteLine("Это рабочий день.");

                    // Сколько дней до выходных
                    int daysToWeekend = 6 - dayNumberIf;
                    Console.WriteLine($"До выходных осталось: {daysToWeekend} дней");

                    if (daysToWeekend == 1)
                    {
                        Console.WriteLine("Завтра уже пятница!");
                    }
                }
                else if (dayNumberIf == 6 || dayNumberIf == 7)
                {
                    Console.WriteLine("Это выходной день!");

                    if (dayNumberIf == 6)
                    {
                        Console.WriteLine("Суббота - первый день выходных.");
                    }
                    else
                    {
                        Console.WriteLine("Воскресенье - последний день выходных.");
                        Console.WriteLine("Завтра снова понедельник...");
                    }
                }

                // Спрашиваем пользователя, хочет ли он продолжить
                Console.Write("Хотите проверить еще один день? (да/нет): ");
                string answer = Console.ReadLine().ToLower().Trim();

                if (answer == "да" || answer == "д" || answer == "yes" || answer == "y")
                {
                    Console.WriteLine("Отлично! Проверим еще один день.");
                }
                else
                {
                    programCompleted = true;
                    Console.WriteLine("Спасибо за использование программы!");
                }
            }
            else
            {
                // Если день не найден, предлагаем попробовать снова
                Console.WriteLine("СОВЕТЫ:");
                Console.WriteLine("1. Проверьте правильность написания");
                Console.WriteLine("2. Убедитесь, что используете русский язык");
                Console.WriteLine("3. Примеры правильных названий: понедельник, вторник, среда");

                Console.Write("Попробовать снова? (да/нет): ");
                string answer = Console.ReadLine().ToLower().Trim();

                if (answer == "да" || answer == "д" || answer == "yes" || answer == "y")
                {
                    Console.WriteLine("Попробуем еще раз!");
                }
                else
                {
                    programCompleted = true;
                    Console.WriteLine("Программа завершена.");
                }
            }
        }
        Console.WriteLine("ПРОГРАММА ЗАВЕРШЕНА");
        Console.Write("Нажмите любую клавишу, чтобы выйти...");
        Console.ReadKey();
    }
}