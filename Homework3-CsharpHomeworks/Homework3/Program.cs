using System;
using System.Diagnostics;

public delegate int[] SortingStrategy(int[] array);

public class ArraySorter
{
    private int[] array;
    private SortingStrategy sortingStrategy;

    public ArraySorter(SortingStrategy strategy)
    {
        // Add random numbers to the array
        Random r = new Random();
        array = new int[20000];
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = r.Next();
        }
        this.sortingStrategy = strategy;
    }

    public void ExecuteSort()
    {
        sortingStrategy(array);
    }
}

public static class SortingAlgorithms
{
    public static int[] InsertionSort(int[] array)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        Console.WriteLine("Insertion Sort");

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

        stopwatch.Stop();
        Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms");
        return array;
    }

    public static int[] SelectionSort(int[] array)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        Console.WriteLine("Selection Sort");

        for (int i = 0; i < array.Length - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < array.Length; j++)
            {
                if (array[j] < array[minIndex])
                {
                    minIndex = j;
                }
            }

            if (minIndex != i)
            {
                int temp = array[i];
                array[i] = array[minIndex];
                array[minIndex] = temp;
            }
        }

        stopwatch.Stop();
        Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms");
        return array;
    }

    public static int[] MergeSort(int[] array)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        Console.WriteLine("Merge Sort");

        MergeSortRecursive(array, 0, array.Length - 1);

        stopwatch.Stop();
        Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms");
        return array;
    }

    private static void MergeSortRecursive(int[] array, int left, int right)
    {
        if (left < right)
        {
            int mid = left + (right - left) / 2;

            MergeSortRecursive(array, left, mid);
            MergeSortRecursive(array, mid + 1, right);

            Merge(array, left, mid, right);
        }
    }

    private static void Merge(int[] array, int left, int mid, int right)
    {
        int n1 = mid - left + 1;
        int n2 = right - mid;

        int[] leftArray = new int[n1];
        int[] rightArray = new int[n2];

        Array.Copy(array, left, leftArray, 0, n1);
        Array.Copy(array, mid + 1, rightArray, 0, n2);

        int i = 0, j = 0, k = left;

        while (i < n1 && j < n2)
        {
            if (leftArray[i] <= rightArray[j])
            {
                array[k] = leftArray[i];
                i++;
            }
            else
            {
                array[k] = rightArray[j];
                j++;
            }
            k++;
        }

        while (i < n1)
        {
            array[k] = leftArray[i];
            i++;
            k++;
        }

        while (j < n2)
        {
            array[k] = rightArray[j];
            j++;
            k++;
        }
    }

    public static int[] ShellSort(int[] array)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        Console.WriteLine("Shell Sort");

        int n = array.Length;
        int gap = n / 2;

        while (gap > 0)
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
            gap /= 2;
        }

        stopwatch.Stop();
        Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms");
        return array;
    }
}

class Program
{
    static void Main(string[] args)
    {
        ArraySorter sorter;

        Console.WriteLine("Comparing sorting algorithms with Strategy pattern:");
        Console.WriteLine("------------------------------------------------");

        // Test Insertion Sort
        SortingStrategy insertion = new SortingStrategy(SortingAlgorithms.InsertionSort);
        sorter = new ArraySorter(insertion);
        sorter.ExecuteSort();

        // Test Selection Sort
        SortingStrategy selection = new SortingStrategy(SortingAlgorithms.SelectionSort);
        sorter = new ArraySorter(selection);
        sorter.ExecuteSort();

        // Test Merge Sort
        SortingStrategy merge = new SortingStrategy(SortingAlgorithms.MergeSort);
        sorter = new ArraySorter(merge);
        sorter.ExecuteSort();

        // Test Shell Sort
        SortingStrategy shell = new SortingStrategy(SortingAlgorithms.ShellSort);
        sorter = new ArraySorter(shell);
        sorter.ExecuteSort();

        Console.WriteLine("\nSorting comparison complete.");
    }
}