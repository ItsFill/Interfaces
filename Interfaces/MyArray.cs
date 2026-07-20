using Interfaces.Example_2;
using Interfaces.Example_3;

namespace Interfaces;

public class MyArray : IOutput, IMath, ISort
{
    private int[] array;

    public MyArray(int[] arr)
    {
        array = arr;
    }

    public void Show()
    {
        foreach (var i in array)
        {
            Console.Write($"{i} ");
        }
        Console.WriteLine();
    }

    public void Show(string message)
    {
        Console.Write($"{message} ");
        Console.WriteLine();
        Show();
    }

    public int Min()
    {
        int min = array[0];
        foreach (var i in array)
        {
            if (i < min)
            {
                min = i;
            }
        }
        return min;
    }

    public int Max()
    {
        int max = array[0];
        foreach (var i in array)
        {
            if (i > max)
            {
                max = i;
            }
        }
        return max;
    }

    public float Avg()
    {
        int avg = 0;
        foreach (var i in array)
        {
            avg += i;
        }
        avg /= array.Length;
        return avg;
    }

    public bool Search(int valueToSearch)
    {
        bool isFound = Array.Exists(array, value => value == valueToSearch);
        return isFound;
    }


    public void SortAsc()
    {
        Array.Sort(array);
    }

    public void SortDesc()
    {
        Array.Reverse(array);
    }

    public void SortByParam(bool isAsc)
    {
        if (isAsc)
        {
            Array.Sort(array);
        }
        else
        {
            Array.Reverse(array);
        }
    }
    
}