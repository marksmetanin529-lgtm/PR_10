//*****************************************************************************
//* Практическая работа № 10
//* Выполнил: Сметанин М.В., группа 2-ИСП
//* Задание: составить программу работы алгоритма обработки двумерного массива
//*****************************************************************************
using System;

namespace PR_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Практическая работа № 10";
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
            Console.WriteLine("Здравствуйте!");
            string? answer;
            do
            {
                try
                {
                    const uint row = 3, col = 3;
                    int[,] array = new int[row, col];
                    bool error = false;
                    long prod = 1; 
                    bool found = false; 
                    int i = 0, j = 0;
                    for (i = 0; i < array.GetLength(0); i++)
                    {
                        for (j = 0; j < array.GetLength(1); j++)
                        {
                            error = false;
                            Console.Write("Введите [" + i + "," + j + "] элемент массива: ");
                            string element = Console.ReadLine();
                            error = Int32.TryParse(element, out array[i, j]);
                            if (!error)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Некорректное значение! Повторите ввод.");
                                Console.ForegroundColor = ConsoleColor.Black;
                                j--;
                            }
                        }
                    }
                    checked
                    {
                        for (i = 0; i < array.GetLength(0); i++)
                        {
                            for (j = 0; j < array.GetLength(1); j++)
                            {
                                if (array[i, j] != 0)
                                {
                                    prod *= array[i, j];
                                    found = true;
                                }
                            }
                        }
                    }

                    Console.WriteLine("Введенный массив:");
                    for (i = 0; i < array.GetLength(0); i++)
                    {
                        for (j = 0; j < array.GetLength(1); j++)
                        {
                            Console.Write(array[i, j] + "\t");
                        }
                        Console.WriteLine();
                    }
                    if (found)
                        Console.WriteLine("Произведение ненулевых элементов = " + prod);
                    else
                        Console.WriteLine("Ненулевых элементов нет.");
                }
                catch (OverflowException OEx)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Что-то пошло не так. {OEx.Message}");
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                catch (IndexOutOfRangeException IOREx)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Что-то пошло не так. {IOREx.Message}");
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Что-то пошло не так. {ex.Message}");
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                Console.Write("Повторить программу? (1 - да, любая другая клавиша - нет): ");
                answer = Console.ReadLine();
            } while (answer == "1");
            Console.ReadKey();
        }
    }
}