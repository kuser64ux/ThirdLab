using System;
using System.Diagnostics;

namespace Lab3
{
    internal class Program
    {
        static int ReadInt()
        {
            int number;
            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Введите целое число: ");
            }
            return number;
        }

        static double ReadDouble()
        {
            double number;
            while (!double.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Введите число: ");
            }
            return number;
        }

        static int[] CreateAndInitializeArray(int arraySize)
        {
            // initialize array
            int[] array = new int[arraySize];
            // filling array
            int[] randomArray = RandomArray(array, arraySize);
            return randomArray;
        }

        static int[] CloneArray(int[] array) {
            int[] copy = new int[array.Length];
            Array.Copy(array, copy, array.Length);
            return copy;
        }

        static int[] RandomArray(int[] array, int arraySize)
        {
            Random rnd = new Random();
            for (int i = 0; i < arraySize; i++)
                array[i] = rnd.Next(-20, 21);
            return array;
        }

        static void OutputArray(int[] array)
        {
            if (array.Length > 0 && array.Length <= 10)
            {
                Console.WriteLine($"[{string.Join(", ", array)}]");
            }
            if (array.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10. ");
            }
        }

        static int[] BubbleSort(int[] array)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = 0; j < array.Length - 1 - i; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        int temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
                }
            }

            return array;
        }

        static int[] ShellSort(int[] array)
        {
            int n = array.Length;
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = array[i];
                    int j;

                    for (j = i; j >= gap && array[j - gap] > temp; j -= gap)
                    {
                        array[j] = array[j - gap];
                    }

                    array[j] = temp;
                }
            }

            return array;
        }

        static void SortArray()
        {
            int arraySize = 0;
            bool isValid = false;

            Stopwatch sw = new Stopwatch();
            long bubbleSortingElapsedTicks;
            long shellSortingElapsedTicks;

            // arraySize
            Console.Write("Введите размерность массива: ");
            while (!isValid)
            {
                if (int.TryParse(Console.ReadLine(), out arraySize))
                {
                    if (arraySize <= 0)
                    {
                        Console.Write("Размерность массива не может быть <= 0! Введите значение еще раз: ");
                    }
                    else
                    {
                        isValid = true;
                    }
                }
                else
                {
                    Console.Write("Ошибка конвертации! Введите значение \"arraySize\" еще раз: ");
                }
            }

            // create and initialize array
            int[] unsortedArray = CreateAndInitializeArray(arraySize);

            // sort arrays and count elapsed ticks
            sw.Start();
            int[] bubbleSortedArray = BubbleSort(CloneArray(unsortedArray));
            sw.Stop();
            bubbleSortingElapsedTicks = sw.ElapsedTicks;
            

            sw.Restart();
            int[] shellSortedArray = ShellSort(CloneArray(unsortedArray));
            sw.Stop();
            shellSortingElapsedTicks = sw.ElapsedTicks;

            // output
            Console.Write("Массив до сортировки: ");
            OutputArray(unsortedArray);

            Console.Write("Массив, отсортированный пузырьком: ");
            OutputArray(bubbleSortedArray);
            Console.WriteLine($"Время, затраченное на сортировку пузырьком (в тиках): {bubbleSortingElapsedTicks}");

            Console.Write("Массив, отсортированный шеллом: ");
            OutputArray(shellSortedArray);
            Console.WriteLine($"Время, затраченное на сортировку шеллом (в тиках): {shellSortingElapsedTicks}");

            Console.Write("Нажмите любую клавишу для продолжения... ");
            Console.ReadKey();
        }

        static double CalculateFunction(double a, double b)
        {
            return Math.Round(((Math.Pow(Math.Cos(Math.PI), 7) + Math.Sqrt(Math.Log(Math.Pow(b, 4)))) / (Math.Sin(Math.PI / 2 + a))), 2); ;
        }

        static void GuessTheAnswer()
        {
            double result;

            double a = 0;
            double b = 0;

            // a
            Console.Write("Введите значение a (в радианах): ");
            a = ReadDouble();
            a /= 180 / Math.PI;
            while (Math.Sin(Math.PI / 2 + a) == 0)
            {
                Console.WriteLine("Функции не существует! Введите значение \"a\" еще раз: ");
                a = ReadDouble();
                a /= 180 / Math.PI;
            }

            // b
            Console.Write("Введите значение b: ");
            b = ReadDouble();
            while (b <= 0)
            {
                Console.WriteLine("Функции не существует! Введите значение \"a\" еще раз: ");
                b = ReadDouble();
            }

            result = CalculateFunction(a, b);

            byte attemptsLeft = 3;
            bool isCorrect = false;

            while (!isCorrect && attemptsLeft > 0)
            {
                float guess;
                Console.Write("Введите предполагаемый результат: ");
                while (!float.TryParse(Console.ReadLine(), out guess))
                {
                    Console.Write("Ошибка конвертации! Введите предполагаемый результат еще раз: ");
                }

                if (result == guess)
                {
                    Console.WriteLine("Вы угадали! ");
                    isCorrect = true;
                    Console.Write("Нажмите любое число для продолжения... ");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("Неверно! ");
                    attemptsLeft--;
                    if (attemptsLeft > 0)
                        Console.WriteLine($"Осталось попыток: {attemptsLeft}");
                }
            }

            if (!isCorrect)
            {
                Console.WriteLine($"Вы проиграли! Ответ был: {result}");
                Console.Write("Нажмите любое число для продолжения... ");
                Console.ReadKey();
            }
        }

        static void AboutTheAuthor()
        {
            Console.WriteLine("Бочкарев Иван Денисович, 6104-090301D");
            Console.Write("Нажмите любую клавишу для продолжения... ");
            Console.ReadKey();
        }

        static bool Exit()
        {
            // exit
            char quitChar;
            Console.Write("Вы уверены, что хотите выйти? (д/н): ");
            while (!char.TryParse(Console.ReadLine(), out quitChar))
                Console.Write("Команда не распознана, введите \"д\" или \"н\": ");

            switch (quitChar)
            {
                case 'д':
                    // quit
                    return false;
                case 'н':
                    // stay
                    break;
            }
            return true;
        }

        static void Main(string[] args)
        {
            bool isContinue = true;
            while (isContinue)
            {
                // clear
                Console.Clear();
                // menuMessage
                Console.WriteLine("\nМеню.\n1. Отгадай ответ \n2. Об авторе \n3. Сортировка массива \n4. Выход\n");

                Console.Write("Введите число: ");
                int menuNum = ReadInt();

                // handling menu
                switch (menuNum)
                {
                    case 1:
                        GuessTheAnswer();
                        break;
                    case 2:
                        AboutTheAuthor();
                        break;
                    case 3:
                        SortArray();
                        break;
                    case 4:
                        isContinue = Exit();
                        break;
                    default:
                        Console.WriteLine("Введите число от 1 до 4!");
                        Console.Write("Нажмите любую клавишу для продолжения... ");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
