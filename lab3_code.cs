using System;
using System.Diagnostics;

namespace Lab3
{
    class Program
    {
        static void Main()
        {
            bool exitTheProgram = false;

            while (!exitTheProgram)
            {
                Console.WriteLine("--- Главное меню ---");
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите действие: ");

                string userInput = Console.ReadLine();

                switch (userInput)
                {
                    case "1":
                        PlayGuessGame();
                        break;

                    case "2":
                        ShowInfo();
                        break;

                    case "3":
                        SortArray();
                        break;

                    case "4":
                        exitTheProgram = ConfirmExit();
                        break;

                    default:
                        Console.WriteLine("Ошибка! Введите число от 1 до 4");
                        break;
                }
            }
        }



        static void PlayGuessGame()
        {
            double a = ReadInputDouble("Введите значение a: ", val => Math.Abs(Math.Sin(val) + 1) < 1e-9, "Ошибка! Деление на ноль, введите другое значение a");
            double b = ReadInputDouble("Введите значение b: ", val => val <= 0, "Ошибка! Аргумент логарифма должен быть больше нуля (b > 0)");
            double res = CalculateFunction(a, b);
            Console.WriteLine("Функция вычислена! Попробуйте угадать ответ");
            PlayGuessGameLogic(res);
        }



        static void ShowInfo()
        {
            Console.WriteLine("--- Об авторе ---");
            Console.WriteLine("ФИО студента: Белый Михаил Михайлович");
            Console.WriteLine("Группа: 6104-090301D");
        }



        static void SortArray()
        {
            int arrayLengthInput = ReadArrayLength();
            int[] origArray = CreateArray(arrayLengthInput);

            Console.WriteLine("Исходный массив:");
            PrintArray(origArray);

            int[] ArrayForBubble = CopyArray(origArray);
            int[] ArrayForInsertion = CopyArray(origArray);

            Stopwatch timeBubble = Stopwatch.StartNew();
            int[] sortedBubble = BubbleSort(ArrayForBubble);
            timeBubble.Stop();
            Stopwatch timeInsertion = Stopwatch.StartNew();
            int[] sortedInsertion = InsertionSort(ArrayForInsertion);
            timeInsertion.Stop();

            Console.WriteLine("Массив, отсортированный пузырьком:");
            PrintArray(sortedBubble);
            Console.WriteLine("Массив, отсортированный вставками:");
            PrintArray(sortedInsertion);

            Console.WriteLine("Результаты замера времени:");
            Console.WriteLine($"Сортировка пузырьком: {timeBubble.Elapsed.TotalMilliseconds:F2} мс");
            Console.WriteLine($"Сортировка вставками: {timeInsertion.Elapsed.TotalMilliseconds:F2} мс");

            if (timeBubble.Elapsed.TotalMilliseconds < timeInsertion.Elapsed.TotalMilliseconds)
            {
                Console.WriteLine("Сортировка пузырьком была быстрее");
            }
            else if (timeBubble.Elapsed.TotalMilliseconds > timeInsertion.Elapsed.TotalMilliseconds)
            {
                Console.WriteLine("Сортировка вставками была быстрее");
            }
            else
            {
                Console.WriteLine("Обе сортировки заняли одинаковое время");
            }
        }

        static bool ConfirmExit()
        {
            while (true)
            {
                Console.Write("Вы уверены, что хотите выйти? (д/н): ");
                string yesOrNo = Console.ReadLine();

                if (yesOrNo == "д")
                {
                    return true;
                }
                else if (yesOrNo == "н")
                {
                    return false;
                }
                else
                {
                    Console.WriteLine("Ошибка ввода! Введите д или н");
                }
            }
        }



        static double ReadInputDouble(string prompt, Func<double, bool> condition = null, string errorMessage = "Ошибка! Значение не соответствует условию")
        {
            double result;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out result))
                {
                    if (condition == null || !condition(result))
                    {
                        return result;
                    }
                }
                Console.WriteLine(errorMessage);
            }
        }



        static int ReadInputInt(string prompt, Func<int, bool> condition = null, string errorMessage = "Ошибка! Значение не соответствует условию")
        {
            int result;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out result))
                {
                    if (condition == null || !condition(result))
                    {
                        return result;
                    }
                }
                Console.WriteLine(errorMessage);
            }
        }



        static double CalculateFunction(double a, double b)
        {
            const double PI = Math.PI;
            double res = PI * (5 * Math.Log(b) / (Math.Sin(a) + 1));
            return Math.Round(res, 2);
        }



        static void PlayGuessGameLogic(double correctAnswer)
        {
            int attempts = 3;
            bool isGuessed = false;

            while (attempts > 0 && !isGuessed)
            {
                double userRes = ReadInputDouble($"Введите ваш ответ (осталось попыток: {attempts}): ");
                userRes = Math.Round(userRes, 2);

                if (userRes == correctAnswer)
                {
                    Console.WriteLine("Ответ верный, вы выиграли!");
                    isGuessed = true;
                }
                else
                {
                    attempts--;
                    Console.WriteLine("Ответ неверный");

                    if (attempts > 0)
                    {
                        if (userRes < correctAnswer)
                        {
                            Console.WriteLine("Загаданное число больше вашего");
                        }
                        else
                        {
                            Console.WriteLine("Загаданное число меньше вашего");
                        }
                        Console.WriteLine($"Осталось попыток: {attempts}");
                    }
                    else
                    {
                        Console.WriteLine("Осталось попыток: 0");
                        Console.WriteLine($"Вы проиграли! Правильный ответ: {correctAnswer}");
                    }
                }
            }
        }



        static int ReadArrayLength()
        {
            return ReadInputInt("Введите длину массива n: ", val => val <= 0, "Ошибка! Длина массива не может быть меньше 1");
        }



        static int[] CreateArray(int length)
        {
            int[] array = new int[length];
            Random random = new Random();
            for (int i = 0; i < length; i++)
            {
                array[i] = random.Next(-9, 10);
            }
            return array;
        }



        static int[] CopyArray(int[] sourceArray)
        {
            int[] copy = new int[sourceArray.Length];
            for (int i = 0; i < sourceArray.Length; i++)
            {
                copy[i] = sourceArray[i];
            }
            return copy;
        }



        static void PrintArray(int[] array)
        {
            if (array.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
                return;
            }
            Console.WriteLine(string.Join(" ", array));
        }



        static int[] BubbleSort(int[] array)
        {
            bool swapped = true;
            int i = 0;

            while (i < array.Length - 1 && swapped)
            {
                swapped = false;

                for (int j = 0; j < array.Length - i - 1; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        int temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                        swapped = true;
                    }
                }

                i++;
            }

            return array;
        }


        static int[] InsertionSort(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                int key = array[i];
                int j = i - 1;
                while (j >= 0 && array[j] > key)
                {
                    array[j + 1] = array[j];
                    j--;
                }
                array[j + 1] = key;
            }
            return array;
        }
    }
}
