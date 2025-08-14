
namespace Demo;

//public delegate bool SortingDelegate(int v1, int v2);
public delegate bool SortingDelegate<T>(T v1, T v2);
internal static class SortingAlgorithms<T>
{

    // Func => 17 Overload 
    // Func => TResult (0) 
    // Func => TResult (16 T) 
    //Func<string> =>  string (0)
    public static void BubbleSort(T[] array, Func<T, T, bool> sorting)
    {
        // Steps => N 
        for (int i = 0; i < array.Length; i++)
            // Iterations => N - 1 - i
            for (int j = 0; j < array.Length - i - 1; j++)
                if (sorting.Invoke(array[j], array[j + 1])) // bool (TElement , TElement)
                    Swap(ref array[j], ref array[j + 1]);

    }

    private static void Swap(ref T v1, ref T v2)
    {
        (v1, v2) = (v2, v1);
    }
}
