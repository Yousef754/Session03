namespace Demo;
internal class SortingMethods
{
    public static bool Ascending(int v1, int v2)
    {
        return v1 > v2;
    }
    public static bool Descending(int v1, int v2)
    {
        return v1 < v2;
    }

    public static bool Ascending(string v1, string v2)
    {
        return v1.Length > v2.Length;
    }
    public static bool Descending(string v1, string v2)
    {
        return v1.Length < v2.Length;
    }
}
