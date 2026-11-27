// int dayNumber = 7;

// switch (dayNumber)
// {
//     case 6 or 7:
//         Console.WriteLine("Выходной");
//         break;

//     default:
//         Console.WriteLine("Будний");
//         break;
// }



// int score = -2;

// string result = score switch
// {
//     >= 35 => "Очень жарко",
//     >= 25 => "Жарко",
//     >= 15 => "Комфортно",
//     >= 0 => "Прохладно",
//     <0 => "Мороз",
// };
// Console.WriteLine(result);


// string role = "user";

// string result = role switch
// {
//     "teacher" => "Доступ преподавателя",
//     "admin" => "Полный доступ",
//     not "admin" => "Ограниченный доступ"
// };

// Console.WriteLine(result);



// int age = 16;
// bool hasTicket = false;

// switch(age)
// {
//     case >= 18 when hasTicket:
//         Console.WriteLine("Вход разрешен");
//         break;
//     case >= 18:
//         Console.WriteLine("Нет билета");
//         break;
//     default:
//         Console.WriteLine("Возраст не подходит");
//         break;
// }


// int level = 2;

// switch (level)
// {
//     case 1:
//         Console.WriteLine("Начальный уровень");
//         break;
//     case 2:
//         Console.WriteLine("Средний уровень");
//         goto case 1;
//     case 3:
//         Console.WriteLine("Продвинутый уровень");
//         break;
// }


// Console.WriteLine("Задача Б.Категория возраста");

// int age2 = -34;
// string result2 = age2 switch
// {
//     >= 65 => ("Пенсионер"),
//     >= 18 => ("Взрослый"),
//     >= 7 => ("Подросток"),
//     >= 0 => ("Ребенок"),
//     < 0 => ("Ошибка"),
// };
// Console.WriteLine(result2);


// Console.WriteLine("Задача А");
// int month = 13;

// string season = month switch
// {
//     12 or 1 or 2 => "Зима",
//     3 or 4 or 5 => "Весна",
//     6 or 7 or 8 => "Лето",
//     9 or 10 or 11 => "Осень",
//     _ => "Неверный месяц"
// };

// Console.WriteLine(season);


// Console.Write("Введите свою фамилию: "); 
// string surname = Console.ReadLine()!.Trim(); 

// if (string.IsNullOrEmpty(surname)) { 
//     Console.WriteLine("Фамилия не введена. Завершение работы."); 
//     return; 
// } 

// Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear); 

// var assigned = Enumerable.Range(1, 10) 
//     .OrderBy(_ => rnd.Next()) 
//     .Take(2) 
//     .OrderBy(x => x) 
//     .ToList();

// Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");

// Console.WriteLine("Вариант 5");

// int temperature = -14;
// string result3 = temperature switch
// {
//     >= 30 => ("Жарко"),
//     >= 20 => ("Тепло"),
//     >= 10 => ("Комфортно"),
//     >= 0 => ("Прохладно"),
//     < 0  ("Мороз"),
// };

// Console.WriteLine(result3);


// Console.WriteLine("Вариант 9");

// int hour = 6;
// string tariff = hour switch
// {
//     >= 0 and <= 5 => ("Ночной тариф"),
//     >= 6 and <= 9 => ("Утренний тариф"),
//     >= 10 and <= 17 => ("Дневной тариф"),
//     >= 18 and <= 23 => ("Вечерний тариф"),
//     _ => "Некорректный час"
// };
// Console.WriteLine(tariff);

int number = 422;
string result4 = number switch
{
    1 or 2 or 3 => ("Маленькое число"),
    < 0 => ("Отрицательное"),
    <= 9 => ("Однозначное"),
    <= 99 => ("Двухзначное"),
    _ => ("Трехзначное или больше"),
};
Console.WriteLine(result4);