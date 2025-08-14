namespace Demo;


public delegate bool StringDelegate(char c);

internal static class StringFunctions
{

    public static int CountUpperCaseLetters(string value)
    {
        if (value is null)
            return 0;
        int c = 0;
        foreach (var item in value)
            if (char.IsUpper(item))
                c++;
        return c;
    }


    public static int CountLowerCaseLetters(string value)
    {
        if (value is null)
            return 0;
        int c = 0;
        foreach (var item in value)
            if (char.IsLower(item))
                c++;
        return c;
    }


    public static int CountLetters(string value, StringDelegate dlg)
    {

        if (value is null)
            return 0;
        int c = 0;
        foreach (var item in value)
            //if (char.IsLower(item)) // bool (char)
            if (dlg.Invoke(item)) // bool (char)
                c++;
        return c;
    }


    public static bool IsVowel(char c)
    {
        if (!char.IsLetter(c))
            return false;
        if (c is ('A' or 'a' or 'o' or 'O'))
            return true;
        return false;
    }
}
