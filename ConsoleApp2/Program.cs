using System;

 class Program
 {
     static void Main()
     {
         Console.WriteLine("Программа-календарь для мая.");
         Console.WriteLine("Введите номер дня недели, с которого начинается май:");
         Console.WriteLine("1 - понедельник, 2 - вторник, ..., 7 - воскресенье");

         // Чтение первого дня недели
         int startDay;
         while (!int.TryParse(Console.ReadLine(), out startDay) || startDay < 1 || startDay > 7)
         {
             Console.WriteLine("Ошибка. Введите число от 1 до 7.");
         }

         Console.WriteLine("Введите номер дня мая (от 1 до 31):");

         int day;
         while (!int.TryParse(Console.ReadLine(), out day) || day < 1 || day > 31)
         {
             Console.WriteLine("Ошибка. Введите число от 1 до 31.");
         }

         // Определение дня недели
         // смещение = (день - 1), прибавляем к начальному дню недели
         int dayOfWeek = (startDay + (day - 1)) % 7;
         if (dayOfWeek == 0) dayOfWeek = 7; // воскресенье

         string[] days = { "понедельник", "вторник", "среда", "четверг", "пятница", "суббота", "воскресенье" };
         string dayName = days[dayOfWeek - 1];

         // Проверка выходного
         bool isHoliday = (day >= 1 && day <= 5) || (day >= 8 && day <= 10);
         bool isWeekend = (dayOfWeek == 6 || dayOfWeek == 7);

         Console.WriteLine($"День {day} мая — {dayName}.");

         if (isHoliday || isWeekend)
             Console.WriteLine("Это выходной день.");
         else
             Console.WriteLine("Это рабочий день.");
     }
 }
