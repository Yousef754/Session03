namespace Demo;

public delegate bool FiltrationDelegate<T>(T v);
internal static class Filtration<T>
{
    //Predicate<int>  bool (int)
    public static List<T> GetElements(List<T> list, Predicate<T> filtration)
    {
        List<T> result = new();
        foreach (T item in list)
            if (filtration.Invoke(item)) // bool (int)
                result.Add(item);
        return result;
    }


}
public static class ListFilters
{
    public static bool Even(int v) => v % 2 == 0;
    public static bool Odd(int v) => v % 2 != 0;
    public static bool DivisibleBy3(int v) => v % 3 == 0;
    public static bool DivisibleBy5(int v) => v % 5 == 0;

    public static bool MoreThan4Char(string v) => v.Length > 4;

}