using System;
using System.Diagnostics;

abstract class SortingAlgorithm
{
    public void Sort(int[] array)
    {
        Initialize();
        PerformSort(array);
        FinalizeSort();
    }

    protected virtual void Initialize() { }
    protected abstract void PerformSort(int[] array);
    protected virtual void FinalizeSort() { }


    // Swap method for Bubble and Selection sorting algorithms
    protected void Swap(int[] array, int i, int j)
    {
        int temp = array[i];
        array[i] = array[j];
        array[j] = temp;
    }
}

class BubbleSort : SortingAlgorithm
{
    protected override void PerformSort(int[] array)
    {
        int n = array.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (array[j] > array[j + 1])
                {
                    Swap(array, j, j + 1);
                }
            }
        }
    }
}

class InsertionSort : SortingAlgorithm
{
    protected override void PerformSort(int[] array)
    {
        int n = array.Length;
        for (int i = 1; i < n; i++)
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
    }
}

class SelectionSort : SortingAlgorithm
{
    protected override void PerformSort(int[] array)
    {
        int n = array.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < n; j++)
            {
                if (array[j] < array[minIndex])
                {
                    minIndex = j;
                }
            }
            Swap(array, minIndex, i);
        }
    }
}


class Program
{
    static void Main()
    {
        int[] array = { 64, 25, 12, 22, 11, 90, 3, 4, 55, 10 };

        SortingAlgorithm ob;

        ob = new BubbleSort();
        int[] copyArray = (int[])array.Clone();
        Stopwatch stopwatch = Stopwatch.StartNew();
        ob.Sort(copyArray);
        stopwatch.Stop();
        Console.WriteLine("Bubble Sort execution time: " + stopwatch.ElapsedTicks + " ticks");
        Console.WriteLine("Sorted array: " + string.Join(", ", copyArray));
        Console.WriteLine();

        ob = new InsertionSort();
        copyArray = (int[])array.Clone();
        stopwatch = Stopwatch.StartNew();
        ob.Sort(copyArray);
        stopwatch.Stop();
        Console.WriteLine("Insertion Sort execution time: " + stopwatch.ElapsedTicks + " ticks");
        Console.WriteLine("Sorted array: " + string.Join(", ", copyArray));
        Console.WriteLine();

        ob = new SelectionSort();
        copyArray = (int[])array.Clone();
        stopwatch = Stopwatch.StartNew();
        ob.Sort(copyArray);
        stopwatch.Stop();
        Console.WriteLine("Selection Sort execution time: " + stopwatch.ElapsedTicks + " ticks");
        Console.WriteLine("Sorted array: " + string.Join(", ", copyArray));
        Console.WriteLine();
    }
}