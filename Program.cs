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



int score = -2;

string result = score switch
{
    >= 35 => "Очень жарко",
    >= 25 => "Жарко",
    >= 15 => "Комфортно",
    >= 0 => "Прохладно",
    <0 => "Мороз",
};
Console.WriteLine(result);