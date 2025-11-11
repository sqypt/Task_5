using System;
using System.Collections.Generic;
using System.Linq;

namespace задача5_сем3
{
    internal class Program
    {
        private static dynamic heap;
        private static Type currentHeapType;

        static void Main(string[] args)
        {
            heap = new Heap<int>(0);
            currentHeapType = typeof(int);
            bool enter = true;

            try
            {
                while (enter)
                {
                    Console.WriteLine("Меню для работы с кучей");
                    Console.WriteLine("1. Выбрать тип элементов");
                    Console.WriteLine("2. Создать кучу");
                    Console.WriteLine("3. Найти максимальный элемент");
                    Console.WriteLine("4. Удалить максимальный элемент");
                    Console.WriteLine("5. Изменить ключ");
                    Console.WriteLine("6. Добавить ключ");
                    Console.WriteLine("7. Слияние двух куч");
                    Console.WriteLine("8. Информация о текущей куче");
                    Console.WriteLine("0. Выход");
                    Console.WriteLine("\nВыберите команду");

                    string choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            SelectElementType();
                            break;
                        case "2":
                            CreateHeap();
                            break;
                        case "3":
                            PeekMax();
                            break;
                        case "4":
                            ExtractMax();
                            break;
                        case "5":
                            IncreaseKey();
                            break;
                        case "6":
                            AddElement();
                            break;
                        case "7":
                            MergeHeaps();
                            break;
                        case "8":
                            ShowHeapInfo();
                            break;
                        default:
                            enter = false;
                            break;
                    }

                    if (enter)
                    {
                        Console.WriteLine("\nНажмите любую клавишу ");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неожиданная ошибка: {ex.Message}");
                Console.ReadKey();
            }
        }

        private static void SelectElementType()
        {
            Console.WriteLine("\nВыберите тип элементов:");
            Console.WriteLine("1. int (целые числа)");
            Console.WriteLine("2. double (вещественные числа)");
            Console.WriteLine("3. string (строки)");
            Console.Write("Ваш выбор: ");

            string typeChoice = Console.ReadLine();
            switch (typeChoice)
            {
                case "1":
                    heap = new Heap<int>(0);
                    currentHeapType = typeof(int);
                    Console.WriteLine("Тип элементов : int");
                    break;
                case "2":
                    heap = new Heap<double>(0);
                    currentHeapType = typeof(double);
                    Console.WriteLine("Тип элементов : double");
                    break;
                case "3":
                    heap = new Heap<string>(0, (x, y) => x.Length.CompareTo(y.Length));
                    currentHeapType = typeof(string);
                    Console.WriteLine("Тип элементов : string (сравнение по длине)");
                    break;
                default:
                    Console.WriteLine("Неверный выбор, используется тип int");
                    heap = new Heap<int>(0);
                    currentHeapType = typeof(int);
                    break;
            }
        }

        private static void CreateHeap()
        {
            Console.WriteLine($"\nТекущий тип элементов: {currentHeapType.Name}");
            Console.WriteLine("Введите количество элементов:");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите элементы через пробел:");
            string input = Console.ReadLine();

            if (currentHeapType == typeof(int))
            {
                int[] array = input.Split(' ').Select(int.Parse).ToArray();
                heap = new Heap<int>(array);
            }
            else if (currentHeapType == typeof(double))
            {
                double[] array = input.Split(' ').Select(double.Parse).ToArray();
                heap = new Heap<double>(array);
            }
            else if (currentHeapType == typeof(string))
            {
                string[] array = input.Split(' ');
                heap = new Heap<string>(array, (x, y) => x.Length.CompareTo(y.Length));
            }

            Console.WriteLine("Куча создана:");
            heap.Print();
            Console.WriteLine($"\nРазмер: {heap.Count}, Ёмкость: {heap.Capacity}");
            Console.WriteLine($"Свойство кучи: {heap.IsValidHeap()}");
        }

        private static void PeekMax()
        {
            try
            {
                dynamic maxElement = heap.PeekMax();
                Console.WriteLine($"\nМаксимальный элемент: {maxElement}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        private static void ExtractMax()
        {
            try
            {
                dynamic maxElement = heap.ExtractMax();
                Console.WriteLine($"\nУдален максимальный элемент: {maxElement}");
                Console.WriteLine($"Осталось элементов: {heap.Count}");
                Console.WriteLine("Куча после удаления:");
                heap.Print();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        private static void IncreaseKey()
        {
            Console.WriteLine("\nВведите элемент для изменения: ");
            string currentValueInput = Console.ReadLine();

            dynamic currentValue = ConvertToCurrentType(currentValueInput);
            int index = heap.IndexOf(currentValue);

            if (index != -1)
            {
                Console.WriteLine("Введите новое значение: ");
                string newValueInput = Console.ReadLine();
                dynamic newValue = ConvertToCurrentType(newValueInput);

                try
                {
                    heap.IncreaseKey(index, newValue);
                    Console.WriteLine("Куча после изменения ключа:");
                    heap.Print();
                    Console.WriteLine($"Свойство кучи: {heap.IsValidHeap()}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Элемент не найден");
            }
        }

        private static void AddElement()
        {
            Console.WriteLine("Введите элемент для добавления: ");
            string input = Console.ReadLine();
            dynamic value = ConvertToCurrentType(input);

            heap.Add(value);
            Console.WriteLine("Куча после добавления:");
            heap.Print();
            Console.WriteLine($"\nРазмер: {heap.Count}, Емкость: {heap.Capacity}");
        }

        private static void MergeHeaps()
        {
            Console.WriteLine($"\nТекущий тип элементов: {currentHeapType.Name}");
            Console.WriteLine("Ввод второй кучи для слияния:");
            Console.WriteLine("Введите количество элементов:");
            int n2 = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите элементы через пробел:");
            string input2 = Console.ReadLine();

            try
            {
                if (currentHeapType == typeof(int))
                {
                    int[] array2 = input2.Split(' ').Select(int.Parse).ToArray();
                    var heap2 = new Heap<int>(array2);
                    var mergedHeap = heap.Merge(heap2);
                    ShowMergeResult(heap2, mergedHeap);
                }
                else if (currentHeapType == typeof(double))
                {
                    double[] array2 = input2.Split(' ').Select(double.Parse).ToArray();
                    var heap2 = new Heap<double>(array2);
                    var mergedHeap = heap.Merge(heap2);
                    ShowMergeResult(heap2, mergedHeap);
                }
                else if (currentHeapType == typeof(string))
                {
                    string[] array2 = input2.Split(' ');
                    var heap2 = new Heap<string>(array2, (x, y) => x.Length.CompareTo(y.Length));
                    var mergedHeap = heap.Merge(heap2);
                    ShowMergeResult(heap2, mergedHeap);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при слиянии: {ex.Message}");
            }
        }

        private static void ShowMergeResult(dynamic heap2, dynamic mergedHeap)
        {
            Console.WriteLine("Куча 1: ");
            heap.Print();
            Console.WriteLine("\nКуча 2: ");
            heap2.Print();
            Console.WriteLine("\nОбъединенная куча: ");
            mergedHeap.Print();
            Console.WriteLine($"\nСвойство кучи: {mergedHeap.IsValidHeap()}");
        }

        private static void ShowHeapInfo()
        {
            Console.WriteLine($"\nИнформация о текущей куче:");
            Console.WriteLine($"Тип элементов: {currentHeapType.Name}");
            Console.WriteLine($"Размер: {heap.Count}");
            Console.WriteLine($"Ёмкость: {heap.Capacity}");
            Console.WriteLine($"Пустая: {heap.IsEmpty}");
            Console.WriteLine($"Свойство кучи выполняется: {heap.IsValidHeap()}");

            if (!heap.IsEmpty)
            {
                Console.WriteLine("Содержимое кучи:");
                heap.Print();
            }
        }

        private static dynamic ConvertToCurrentType(string input)
        {
            if (currentHeapType == typeof(int))
                return int.Parse(input);
            else if (currentHeapType == typeof(double))
                return double.Parse(input);
            else if (currentHeapType == typeof(string))
                return input;
            else
                return input;
        }
    }
}