using System.Collections;

namespace Algorithms_and_data_structures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Число Фибоначчи
            Console.Write("Введите номер числа Фибоначчи: ");
            int n = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Число Фибоначчи: " + Fibonacci(n));


            // 2. Сумма элементов массива
            int[] array = { 1, 2, 3, 4, 5 };

            Console.WriteLine("Сумма элементов массива: " + ArraySum(array, 0));


            // 3. Сумма цифр числа
            Console.Write("Введите натуральное число: ");
            int number = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Сумма цифр: " + SumDigits(number));


            // 4. Число в обратном порядке
            Console.WriteLine("Число наоборот: " + ReverseNumber(number));


            // 5. Вычисление определителя
            double[,] matrix =
            {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };

            Console.WriteLine("Определитель: " + DeterminantCalculation(matrix));


            // 6. Перевод в систему счисления
            Console.Write("Введите десятичное число: ");
            int decimalNumber = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите основание системы счисления: ");
            int numberSystem = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Результат: " + ConvertToBase(decimalNumber, numberSystem));


            // 7. Переворот массива
            ReverseArray(array, 0, array.Length - 1);

            Console.WriteLine("Перевёрнутый массив:");

            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i] + " ");
            }
        }


        // 1. Вычисление n-го числа Фибоначчи
        static long Fibonacci(int n)
        {
            if (n == 0)
            {
                return 0;
            }

            if (n == 1)
            {
                return 1;
            }

            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }


        // 2. Сумма элементов массива
        static int ArraySum(int[] array, int index)
        {
            if (index == array.Length)
            {
                return 0;
            }

            return array[index] + ArraySum(array, index + 1);
        }


        // 3. Сумма цифр числа
        static int SumDigits(int number)
        {
            if (number == 0)
            {
                return 0;
            }

            return number % 10 + SumDigits(number / 10);
        }


        // 4. Запись числа в обратном порядке
        static string ReverseNumber(int number)
        {
            if (number < 10)
            {
                return number.ToString();
            }

            return (number % 10).ToString() + ReverseNumber(number / 10);
        }


        // 5. Вычисление определителя матрицы
        static double DeterminantCalculation(double[,] matrix)
        {
            int size = matrix.GetLength(0);

            if (size == 1)
            {
                return matrix[0, 0];
            }

            if (size == 2)
            {
                return matrix[0, 0] * matrix[1, 1]
                     - matrix[0, 1] * matrix[1, 0];
            }

            double determinant = 0;

            for (int j = 0; j < size; j++)
            {
                double[,] minor = new double[size - 1, size - 1];

                for (int i = 1; i < size; i++)
                {
                    int column = 0;

                    for (int k = 0; k < size; k++)
                    {
                        if (k != j)
                        {
                            minor[i - 1, column] = matrix[i, k];
                            column++;
                        }
                    }
                }

                determinant += Math.Pow(-1, j)
                              * matrix[0, j]
                              * DeterminantCalculation(minor);
            }

            return determinant;
        }


        // 6. Перевод десятичного числа в другую систему счисления
        static string ConvertToBase(int number, int numberSystem)
        {
            string digits = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            if (number < 0 || numberSystem < 2 || numberSystem > 36)
            {
                return "Ошибка ввода";
            }

            if (number < numberSystem)
            {
                return digits[number].ToString();
            }

            return ConvertToBase(number / numberSystem, numberSystem)
                   + digits[number % numberSystem];
        }


        // 7. Переворот массива
        static void ReverseArray(int[] array, int left, int right)
        {
            if (left >= right)
            {
                return;
            }

            int temporary = array[left];

            array[left] = array[right];
            array[right] = temporary;

            ReverseArray(array, left + 1, right - 1);
        }
    }
}