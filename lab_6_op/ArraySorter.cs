using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace lab_6_op
{
    /// <summary>
    /// Класс для генерации, хранения и сравнительного анализа скорости сортировок массивов вещественных чисел.
    /// </summary>
    public class ArraySorter
    {
        private int _size;
        private double[] _array;


        /// <summary>
        /// Свойство для получения размера текущего массива.
        /// </summary>
        public int Size
        {
            get { return _size; }
            set { _size = value; }
        }

        /// <summary>
        /// Свойство доступа к элементам внутреннего массива.
        /// </summary>
        public double[] Array
        {
            get { return _array; }
        }


        /// <summary>
        /// Конструктор без параметров. Задаёт размер по умолчанию равным 10 элементам и заполняет его случайными числами.
        /// </summary>
        public ArraySorter()
        {
            _size = 10;
            _array = new double[_size];
            RandomArray();
        }

        /// <summary>
        /// Конструктор с параметрами. Инициализирует массив переданного размера.
        /// </summary>
        /// <param name="size">Желаемый размер массива.</param>
        public ArraySorter(int size)
        {
            _size = size < 0 ? 0 : size;
            _array = new double[_size];
            RandomArray();
        }

        /// <summary>
        /// Выполняет Гномью и Шейк сортировки на копиях массива, замеряет время выполнения и выводит статистику.
        /// </summary>
        public string MassivSort(out string startMass, out string gnomSortMass, out string shakeSortMasa, out string time)
        {
            startMass = null;
            gnomSortMass = null;
            shakeSortMasa = null;
            time = null;
            if (_size == 0)
            {
                MessageBox.Show("Массив пуст.");
                return "";
            }

            if (_size == 1)
            {
                MessageBox.Show("Массив из 1 символа не сортируется.");
                return "";
            }

            double[] a1 = (double[])_array.Clone();
            double[] a2 = (double[])_array.Clone();

            Stopwatch sw = Stopwatch.StartNew();
            Gnomesort(a1);
            sw.Stop();
            double timegn = sw.Elapsed.TotalMilliseconds;

            sw.Restart();
            Shakesort(a2);
            sw.Stop();
            double timesh = sw.Elapsed.TotalMilliseconds;

            if (_size <= 10)
            {
                startMass = MassivToString(_array);


                gnomSortMass = MassivToString(a1);


                shakeSortMasa = MassivToString(a2);
                
            }

            if (timegn < timesh)
            {
               time = $"Гномья сортировка быстрее.  Гномья: {timegn} мс  Перемешиванием: {timesh} мс";
            }
            else
            {
                 time = $"Сортировка перемешиванием быстрее.  Гномья: {timegn} мс  Перемешиванием: {timesh} мс";
            }

            
            return "";
        }
        private void RandomArray()
        {
            Random rnd = new Random();
            for (int i = 0; i < _size; i++)
            {
                _array[i] = rnd.Next(-100, 100);
            }
        }

        private static string MassivToString(double[] a)
        {
            string s = (string.Join(", ", a));
            return s;
        }

        private static void Swap(ref double a, ref double b)
        {
            double temp = a;
            a = b;
            b = temp;
        }

        private static void Gnomesort(double[] a)
        {
            int rasm = a.Length;
            int i = 0;

            while (i < rasm)
            {
                if (i == 0)
                {
                    i++;
                }
                if (a[i] >= a[i - 1])
                {
                    i++;
                }
                else
                {
                    Swap(ref a[i], ref a[i - 1]);
                    i--;
                }
            }
        }

        private static void Shakesort(double[] a)
        {
            int beg = 0;
            int end = a.Length - 1;
            bool swapped = true;

            while (beg < end && swapped)
            {
                swapped = false;

                for (int i = beg; i < end; i++)
                {
                    if (a[i] > a[i + 1])
                    {
                        Swap(ref a[i], ref a[i + 1]);
                        swapped = true;
                    }
                }
                end--;

                for (int i = end; i > beg; i--)
                {
                    if (a[i - 1] > a[i])
                    {
                        Swap(ref a[i - 1], ref a[i]);
                        swapped = true;
                    }
                }
                beg++;
            }
        }

    }
}
