using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MyVectorNamespace
{
    public class MyVector<T> : IEnumerable<T>
    {
        private T[] elementData;
        private int elementCount;
        private int capacityIncrement;

        public MyVector(int initialCapacity, int capacityIncrement)
        {
            if (initialCapacity < 0)
                throw new ArgumentException("Начальная емкость не может быть отрицательной");

            this.elementData = new T[initialCapacity];
            this.elementCount = 0;
            this.capacityIncrement = capacityIncrement;
        }

        public MyVector(int initialCapacity) : this(initialCapacity, 0) { }

        public MyVector() : this(10, 0) { }

        public MyVector(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            this.elementData = new T[a.Length];
            a.CopyTo(this.elementData, 0);
            this.elementCount = a.Length;
            this.capacityIncrement = 0;
        }

        public void Add(T e)
        {
            EnsureCapacity(elementCount + 1);
            elementData[elementCount] = e;
            elementCount++;
        }

        public void AddAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));
            EnsureCapacity(elementCount + a.Length);
            Array.Copy(a, 0, elementData, elementCount, a.Length);
            elementCount += a.Length;
        }

        public void Clear()
        {
            Array.Clear(elementData, 0, elementCount);
            elementCount = 0;
        }

        public bool Contains(object o)
        {
            return IndexOf(o) != -1;
        }

        public bool ContainsAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));
            foreach (var item in a)
            {
                if (IndexOf(item) == -1)
                    return false;
            }
            return true;
        }

        public bool IsEmpty()
        {
            return elementCount == 0;
        }

        public bool Remove(object o)
        {
            int index = IndexOf(o);
            if (index != -1)
            {
                RemoveAt(index);
                return true;
            }
            return false;
        }

        public bool RemoveAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));
            bool modified = false;
            foreach (var item in a)
            {
                while (Remove(item))
                {
                    modified = true;
                }
            }
            return modified;
        }

        public bool RetainAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));
            bool modified = false;
            HashSet<T> set = new HashSet<T>(a);
            for (int i = elementCount - 1; i >= 0; i--)
            {
                if (!set.Contains(elementData[i]))
                {
                    RemoveAt(i);
                    modified = true;
                }
            }
            return modified;
        }

        public int Size()
        {
            return elementCount;
        }

        public object[] ToArray()
        {
            object[] result = new object[elementCount];
            Array.Copy(elementData, 0, result, 0, elementCount);
            return result;
        }

        public T[] ToArray(T[] a)
        {
            if (a == null)
            {
                T[] result = new T[elementCount];
                Array.Copy(elementData, 0, result, 0, elementCount);
                return result;
            }
            if (a.Length < elementCount)
            {
                T[] result = new T[elementCount];
                Array.Copy(elementData, 0, result, 0, elementCount);
                return result;
            }
            Array.Copy(elementData, 0, a, 0, elementCount);

            if (a.Length > elementCount)
            {
                a[elementCount] = default(T);
            }
            return a;
        }

        public void Add(int index, T e)
        {
            if (index < 0 || index > elementCount)
                throw new ArgumentOutOfRangeException(nameof(index));
            EnsureCapacity(elementCount + 1);
            if (index < elementCount)
            {
                Array.Copy(elementData, index, elementData, index + 1, elementCount - index);
            }
            elementData[index] = e;
            elementCount++;
        }

        public void AddAll(int index, T[] a)
        {
            if (index < 0 || index > elementCount)
                throw new ArgumentOutOfRangeException(nameof(index));
            if (a == null)
                throw new ArgumentNullException(nameof(a));
            if (a.Length == 0)
                return;
            EnsureCapacity(elementCount + a.Length);
            if (index < elementCount)
            {
                Array.Copy(elementData, index, elementData, index + a.Length, elementCount - index);
            }
            Array.Copy(a, 0, elementData, index, a.Length);
            elementCount += a.Length;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= elementCount)
                throw new ArgumentOutOfRangeException(nameof(index));
            return elementData[index];
        }

        public int IndexOf(object o)
        {
            if (o == null)
            {
                for (int i = 0; i < elementCount; i++)
                {
                    if (elementData[i] == null)
                        return i;
                }
            }
            else
            {
                for (int i = 0; i < elementCount; i++)
                {
                    if (o.Equals(elementData[i]))
                        return i;
                }
            }
            return -1;
        }

        public int LastIndexOf(object o)
        {
            if (o == null)
            {
                for (int i = elementCount - 1; i >= 0; i--)
                {
                    if (elementData[i] == null)
                        return i;
                }
            }
            else
            {
                for (int i = elementCount - 1; i >= 0; i--)
                {
                    if (o.Equals(elementData[i]))
                        return i;
                }
            }
            return -1;
        }

        public T RemoveAt(int index)
        {
            if (index < 0 || index >= elementCount)
                throw new ArgumentOutOfRangeException(nameof(index));
            T oldValue = elementData[index];

            int numMoved = elementCount - index - 1;
            if (numMoved > 0)
            {
                Array.Copy(elementData, index + 1, elementData, index, numMoved);
            }

            elementData[--elementCount] = default(T);
            return oldValue;
        }

        public T Set(int index, T e)
        {
            if (index < 0 || index >= elementCount)
                throw new ArgumentOutOfRangeException(nameof(index));
            T oldValue = elementData[index];
            elementData[index] = e;
            return oldValue;
        }

        public MyVector<T> SubList(int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || toIndex > elementCount || fromIndex > toIndex)
                throw new ArgumentException("Некорректные индексы");
            MyVector<T> subVector = new MyVector<T>(toIndex - fromIndex);
            for (int i = fromIndex; i < toIndex; i++)
            {
                subVector.Add(elementData[i]);
            }
            return subVector;
        }

        public T FirstElement()
        {
            if (elementCount == 0)
                throw new InvalidOperationException("Вектор пуст");
            return elementData[0];
        }

        public T LastElement()
        {
            if (elementCount == 0)
                throw new InvalidOperationException("Вектор пуст");
            return elementData[elementCount - 1];
        }

        public void RemoveElementAt(int pos)
        {
            RemoveAt(pos);
        }

        public void RemoveRange(int begin, int end)
        {
            if (begin < 0 || end > elementCount || begin > end)
                throw new ArgumentException("Некорректные индексы");
            if (begin == end)
                return;
            int numMoved = elementCount - end;
            Array.Copy(elementData, end, elementData, begin, numMoved);
            int newCount = elementCount - (end - begin);
            Array.Clear(elementData, newCount, end - begin);
            elementCount = newCount;
        }

        private void EnsureCapacity(int minCapacity)
        {
            if (minCapacity > elementData.Length)
            {
                int newCapacity;
                if (capacityIncrement > 0)
                {
                    newCapacity = elementData.Length + capacityIncrement;
                }
                else
                {
                    newCapacity = elementData.Length * 2;
                }
                if (newCapacity < minCapacity)
                {
                    newCapacity = minCapacity;
                }
                T[] newArray = new T[newCapacity];
                Array.Copy(elementData, 0, newArray, 0, elementCount);
                elementData = newArray;
            }
        }

        public int Capacity => elementData.Length;
        public int CapacityIncrement => capacityIncrement;

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < elementCount; i++)
            {
                yield return elementData[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public T this[int index]
        {
            get => Get(index);
            set => Set(index, value);
        }

        public void Display()
        {
            Console.WriteLine($"Размер: {Size()}, Емкость: {Capacity}");
            Console.Write("Элементы: [");
            for (int i = 0; i < elementCount; i++)
            {
                Console.Write(elementData[i]);
                if (i < elementCount - 1)
                    Console.Write(", ");
            }
            Console.WriteLine("]");
        }
    }

    class IPAddressProcessor
    {
        private static bool IsValidIPv4(string ip)
        {
            if (string.IsNullOrEmpty(ip))
                return false;
            if (ip.Length < 7 || ip.Length > 15)
                return false;
            string[] parts = ip.Split('.');
            if (parts.Length != 4)
                return false;
            foreach (string part in parts)
            {
                if (string.IsNullOrEmpty(part))
                    return false;
                if (part.Length > 1 && part[0] == '0')
                    return false;

                foreach (char c in part)
                {
                    if (!char.IsDigit(c))
                        return false;
                }
                if (!int.TryParse(part, out int num))
                    return false;
                if (num < 0 || num > 255)
                    return false;
            }

            return true;
        }

        private static MyVector<string> FindIPAddressesInString(string text)
        {
            MyVector<string> ips = new MyVector<string>();

            if (string.IsNullOrEmpty(text))
                return ips;

            int length = text.Length;

            for (int i = 0; i < length; i++)
            {
                for (int j = i + 7; j <= i + 15 && j <= length; j++)
                {
                    string substring = text.Substring(i, j - i);

                    if (IsValidIPv4(substring))
                    {
                        bool validBoundaries = true;
                        if (i > 0)
                        {
                            char before = text[i - 1];
                            if (char.IsDigit(before) || before == '.')
                                validBoundaries = false;
                        }
                        if (j < length)
                        {
                            char after = text[j];
                            if (char.IsDigit(after) || after == '.')
                                validBoundaries = false;
                        }
                        if (validBoundaries)
                        {
                            ips.Add(substring);
                            i = j - 1;
                            break;
                        }
                    }
                }
            }
            return ips;
        }

        public static void ProcessFile(string inputFile, string outputFile)
        {
            try
            {
                Console.WriteLine($"Чтение файла {inputFile}...");
                if (!File.Exists(inputFile))
                {
                    Console.WriteLine($"Ошибка: Файл {inputFile} не найден!");
                    Console.WriteLine("Создайте файл input.txt в директории программы.");
                    return;
                }
                string[] lines = File.ReadAllLines(inputFile, Encoding.UTF8);
                Console.WriteLine($"Прочитано {lines.Length} строк из файла.");
                MyVector<string> linesVector = new MyVector<string>();
                foreach (string line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        linesVector.Add(line);
                    }
                }
                Console.WriteLine($"Добавлено {linesVector.Size()} строк в вектор.");
                MyVector<string> ipVector = new MyVector<string>();

                for (int i = 0; i < linesVector.Size(); i++)
                {
                    string line = linesVector.Get(i);
                    MyVector<string> ipsInLine = FindIPAddressesInString(line);

                    for (int j = 0; j < ipsInLine.Size(); j++)
                    {
                        ipVector.Add(ipsInLine.Get(j));
                    }
                }
                Console.WriteLine($"Найдено {ipVector.Size()} корректных IP-адресов.");

                using (StreamWriter writer = new StreamWriter(outputFile, false, Encoding.UTF8))
                {
                    if (ipVector.Size() == 0)
                    {
                        writer.WriteLine("Корректные IP-адреса не найдены.");
                    }
                    else
                    {
                        for (int i = 0; i < ipVector.Size(); i++)
                        {
                            writer.WriteLine(ipVector.Get(i));
                        }
                    }
                }
                Console.WriteLine($"Результаты записаны в файл {outputFile}");

                if (ipVector.Size() > 0)
                {
                    Console.WriteLine("\nНайденные IP-адреса:");
                    ipVector.Display();
                }

                Console.WriteLine("\nПримеры проверки:");
                Console.WriteLine("121.121.121.121.2 - НЕ является IP (есть лишняя часть)");
                Console.WriteLine("111.111.111.1111 - НЕ является IP (последняя часть > 255)");
                Console.WriteLine("192.168.1.1 - является корректным IP");
                Console.WriteLine("10.0.0.1 - является корректным IP");
                Console.WriteLine("256.256.256.256 - НЕ является IP (части > 255)");
                Console.WriteLine("01.02.03.04 - НЕ является IP (лидирующие нули)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обработке файла: {ex.Message}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("~~~ ОБРАБОТКА IP-АДРЕСОВ ИЗ ФАЙЛА ~~~");

            string inputFile = "C:\\Users\\София\\source\\repos\\Task11\\Task11\\input.txt";
            string outputFile = "C:\\Users\\София\\source\\repos\\Task11\\Task11\\output.txt";

            if (!File.Exists(inputFile))
            {
                Console.WriteLine($"Файл {inputFile} не найден. Создаю пример файла...");
                CreateSampleInputFile(inputFile);
                Console.WriteLine($"Пример файла {inputFile} создан.");
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
            IPAddressProcessor.ProcessFile(inputFile, outputFile);
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        private static void CreateSampleInputFile(string fileName)
        {
            string[] sampleLines = {
                "Примеры строк с IP-адресами:",
                "Сервер 192.168.1.1 доступен, а 192.168.1.256 нет",
                "IP 10.0.0.1 и 10.0.0.2 работают, но 10.0.0.01 недопустим",
                "Адрес 121.121.121.121.2 содержит лишнюю часть",
                "111.111.111.1111 слишком большое число",
                "Корректные адреса: 8.8.8.8, 8.8.4.4, 1.1.1.1",
                "Некорректные: 256.0.0.1, 0.01.2.3, 1.2.3.4.5",
                "Проверка пересечений: 192.168.1.12 - здесь 1.12 не отдельный IP",
                "Еще тесты: 172.16.254.1 нормально, но 172.16.254.01 нет"
            };
            File.WriteAllLines(fileName, sampleLines, Encoding.UTF8);
        }
    }
}