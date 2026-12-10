using System.Collections;

namespace Algorithms_and_data_structures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //0.1. Используя массив, реализовать стек, т.е. разработать функции pop(), push(), peek().  
            #region Стек
            int[] stack = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }; // стек

            int intInput = Convert.ToInt32(Console.ReadLine()); // ввод
            stack = Push(stack, intInput); // метод - Push

            int top = Peek(stack); // метод - Peek

            int[,] arrayOfPopData = Pop(stack); // массив, хранящий в себе изменнёный стек и его вешину, которую удалили из стека
            stack = new int[arrayOfPopData.GetLength(1)]; // тот же стек, но другой длины
            for (int i = 0; i < arrayOfPopData.GetLength(1); i++)
            {
                stack[i] = arrayOfPopData[0, i];
            }
            top = arrayOfPopData[1, 0]; // возвращённая вершина предыдущей версии стека
            #endregion

            //0.2. Используя массив, реализовать очередь, т.е. разработать функции pop(), push(), peek().
            #region Очередь
            int[] queue = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }; // очередь

            intInput = Convert.ToInt32(Console.ReadLine()); // ввод
            queue = Enqueue(queue, intInput); // метод - Enqueue

            int head = Peek1(queue); // Метод - Peek

            int[,] arrayOfDequeueData = Dequeue(queue); // массив, хранящий в себе изменнёную очередь и её вершину, которую удалили из очереди
            queue = new int[arrayOfDequeueData.GetLength(1)]; // та, же очередь но другой длины
            for (int i = 0; i < arrayOfDequeueData.GetLength(1); i++)
            {
                queue[i] = arrayOfDequeueData[0, i];
            }
            head = arrayOfDequeueData[1, 0]; // возвращённая вершина предыдущей версии очереди
            #endregion

            //0.3. Используя массив, реализовать дек (двустороннюю очередь),
            //т.е. разработать функции pop(), push(), peek(), backpop(), backpush(), backpeek().
            #region Дек
            int[] deque = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }; // дек

            intInput = Convert.ToInt32(Console.ReadLine()); // ввод
            deque = Enqueue(deque, intInput); // Метод - Push

            intInput = Convert.ToInt32(Console.ReadLine()); // ввод
            deque = Backpush(deque, intInput); // Метод - Backpush

            head = Backpeek(deque); // голова дека
            
            int tail = Peek(deque); // хвост дека

            int[,] arrayOfDequeData = Dequeue(deque); // массив, хранящий в себе изменнёный дек и его голову, которую удалили
            deque = new int[arrayOfDequeData.GetLength(1)]; // тот же дек, но другой длины
            for (int i = 0; i < arrayOfDequeData.GetLength(1); i++)
            {
                deque[i] = arrayOfDequeData[0, i];
            }
            head = arrayOfDequeData[1, 0]; // голова дека

            int[,] arrayOfBackDequeData = Backpop(deque); // массив, хранящий в себе изменнёный дек и его хвост, который удалили
            deque = new int[arrayOfBackDequeData.GetLength(1)]; // тот же дек, но другой длины
            for (int i = 0; i < arrayOfBackDequeData.GetLength(1); i++)
            {
                deque[i] = arrayOfBackDequeData[0, i];
            }
            tail = arrayOfBackDequeData [1, 0]; // хвост дека
            #endregion

            //0.4. Написать функцию, которая заполняет стек (очередь, дек)
            //случайным количеством случайных чисел.
            #region 4 задание
            int[] StackOrQueueOrDeque = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }; // коллекция
            StackOrQueueOrDeque = PushRandom(StackOrQueueOrDeque); // функция, добавляющая случайные числа случайное число раз
            #endregion

            //7. Найти максимальный элемент очереди и вставить после него -1.
            #region инд. задание
            int[] queue7 = { 14, 27, 31, 45, 99, 52, 68, 73, 86, 90 }; // очередь
            queue7 = PasteMinusOne(queue7); // функция, вставляющая в очередь -1 после максимального элемента
            #endregion
        }
        #region Методы для стека

        #region Метод - Push
        static int[] Push(int[] array, int intInput)
        {
            int len = array.Length;
            int[] newArray = new int[len + 1];
            for (int i = 0; i < len; i++)
            {
                newArray[i] = array[i];
            }
            newArray[len] = intInput;
            return newArray;
        }
        #endregion

        #region Метод - Peek
        static int Peek(int[] array)
        {
            int len = array.Length;
            return array[len - 1];
        }
        #endregion

        #region Метод - Pop
        static int[,] Pop(int[] array)
        {
            int len = array.Length;
            int[,] result = new int[2, len - 1];

            for (int i = 0; i < len - 1; i++)
            {
                result[0, i] = array[i];
            }

            result[1, 0] = array[len - 1];

            return result;
        }
        #endregion

        #endregion

        #region Методы для очереди

        #region Метод - Enqueue
        static int[] Enqueue(int[] array, int input)
        {
            int len = array.Length;

            int[] newArray = new int[len + 1];
            for (int i = 0; i < len; i++)
            {
                newArray[i] = array[i];
            }
            newArray[len] = input;

            return newArray;
        }
        #endregion

        #region Метод - Peek (для очереди)
        static int Peek1(int[] array)
        {
            int head = array[0];
            return head;
        }
        #endregion

        #region Метод - Dequeue
        static int[,] Dequeue(int[] array)
        {
            int len = array.Length;

            int[,] result = new int[2, len - 1];

            for (int i = 1; i < len; i++)
            {
                result[0, i - 1] = array[i];
            }

            result[1, 0] = array[0];

            return result;
        }
        #endregion

        #endregion

        #region Методы для дека

        #region Метод - Backpush
        static int[] Backpush(int[] array, int input)
        {
            int len = array.Length;
            int[] newArray = new int[len + 1];

            newArray[0] = input;

            for (int i = 0; i < len; i++)
            {
                newArray[i + 1] = array[i];
            }

            return newArray;
        }
        #endregion

        #region Метод - Backpeek
        static int Backpeek(int[] array)
        {
            int head = array[0];
            return head;
        }
        #endregion

        #region Метод - Backpop
        static int[,] Backpop(int[] array)
        {
            int len = array.Length;
            int[,] result = new int[2, len - 1];

            for (int i = 1; i < len; i++)
            {
                result[0, i - 1] = array[i];
            }

            result[1, 0] = array[0];

            return result;
        }
        #endregion

        #endregion

        #region PushRandom
        static int[] PushRandom(int[] array)
        {
            var rnd = new Random();
            int limith = rnd.Next(1, 21);
            for (int i = 0; i < limith; i++)
            {
                int len = array.Length;
                int[] copyArray = new int[len];

                for (int j = 0; j < len; j++)
                {
                    copyArray[j] = array[j];
                }

                array = new int[len + 1];
                for (int j = 0; j < len; j++)
                {
                    array[j] = copyArray[j];
                }
                array[len] = rnd.Next(1, 21);
            }
            return array;
        }
        #endregion

        #region PasteMinusOne
        static int[] PasteMinusOne(int[] array)
        {
            int len = array.Length;
            int indMax = 0;

            for (int i = 1; i < len; i++)
            {
                if (array[indMax] < array[i])
                {
                    indMax = i;
                }
            }

            int[] fixArray = new int[len];
            for (int i = 0; i < len; i++)
            {
                fixArray[i] = array[i];
            }

            array = new int[len + 1];
            for (int i = 0; i <= indMax; i++)
            {
                array[i] = fixArray[i];
            }

            array[indMax + 1] = -1;

            for (int i = indMax + 2; i <= len; i++)
            {
                array[i] = fixArray[(i - 1)];
            }
            return array;
        }
        #endregion
    }
}