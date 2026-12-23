/*
Банковская задача
Входные данные: сумма и срок
Выходные данные: банковская надбавка и сумма вклада в конце срока
 */
using System;

namespace ConsoleBankApp
{
    internal class Program
    {
        /// <summary>
        /// Точка входа/выхода из программы
        /// </summary>
        /// <param name="args">Параметры командной строки</param>
        static void Main(string[] args)
        {
            //Объявление величин
            double summa=0, profitDay, profitTotal;
            string temp;
            bool isNotError;
            int depPer=0;

            //Ввод данных
            do
            {
                Console.Write("Введите сумму вклада: ");
                temp = Console.ReadLine();
                try
                {
                    summa = Convert.ToDouble(temp);
                    isNotError = true;

                }
                catch (FormatException)
                {
                    Console.WriteLine("Вы ввели некорректную сумму.");
                    isNotError= false;
                }
            } while (isNotError==false);

            do
            {
                Console.Write("Введите срок вклада: ");
                temp = Console.ReadLine();
                try
                {
                    depPer = Convert.ToInt32(temp);
                    isNotError = true;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Вы ввели некорректный срок.");
                    isNotError = false;
                }
            } while (isNotError==false);

            Console.WriteLine("Ваши данные приняты.");

            //Получение банковского процента через ДСЧ
            Random random = new Random();
            double perc = 5.25 + random.NextDouble() * 11.61;
            Console.WriteLine("Ваш банковский процент = {0:N2}", perc);
            //Банковские расчеты
            profitDay = perc / (100 * 365) * summa;
            profitTotal = profitDay * depPer;
            summa += profitTotal;
            Console.WriteLine("Ваш процент в день = {0:N2}", profitDay);
            Console.WriteLine("Ваш суммарный процент = {0:N2}", profitTotal);
            Console.WriteLine("Ваша сумма в конце срока = {0:N2}", summa);
            //Вывод результата

            Console.ReadKey();  //Остановить консоль
        }
    }
}
