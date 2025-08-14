namespace Demo;

internal class Program
{


    private static void Main()
    {
        #region Delegate
        //  method (method)
        //Console.WriteLine( /*Method*/ );

        // Invoke                =>   Console.WriteLine()  
        //  pass As a parameter  =>   Console.WriteLine 


        //string s; 

        /// Delegate
        /// Pointer to Function Or More 
        /// Static || object Member || Anonymous Method 
        /// 

        //Console.WriteLine(StringFunctions.CountUpperCaseLetters("AaAaAaA"));

        //
        //string s = "A";
        //s += "B";

        //StringDelegate dlg = StringFunctions.IsVowel;
        //dlg += char.IsUpper;
        //dlg += char.IsLower;
        //dlg += char.IsLetter;


        //Console.WriteLine(StringFunctions.CountLetters("AaAaAaAttt#@!123"
        //    , StringFunctions.IsVowel));


        /// MultiCast Delegate => Pointer to more than one function 
        ///  Event 
        #endregion

        #region Bubble Sort

        //int[] numbers = [9, 2, 7, 3, 1, 5, 6, 0, 8];

        //SortingAlgorithms<int>.BubbleSort(numbers, (x, y) => x > y);

        //foreach (var item in numbers)
        //{
        //Console.WriteLine(item);
        //}

        //string[] names = ["Mahmoud", "Mohammad", "Ahmed", "Omar", "Amr"];

        //SortingAlgorithms<string>.BubbleSort(names, SortingMethods.Ascending);

        //foreach (var item in names)
        //{
        //    Console.WriteLine(item);
        //}
        #endregion

        #region Filtration
        //List<int> numbers = Enumerable.Range(1, 100).ToList(); // 1 => 100 

        //// Get Even Numbers  => List<int>

        //List<int> Even = Filtration<int>.GetElements(numbers, x => x % 2 == 0);
        //List<int> Odd = Filtration<int>.GetElements(numbers, ListFilters.Odd);
        //List<int> By3 = Filtration<int>.GetElements(numbers, ListFilters.DivisibleBy3);
        //List<int> By5 = Filtration<int>.GetElements(numbers, ListFilters.DivisibleBy5);
        // Get Odd Numbers 
        // Get Divisible By 3  Numbers 
        // Get Divisible By 5  Numbers 

        //List<string> names = ["Mahmoud", "Mohammad", "Ahmed", "Omar", "Amr"];


        //List<string> filteredNames = Filtration<string>.GetElements(names,
        //    ListFilters.MoreThan4Char);

        //foreach (var item in filteredNames)
        //{
        //    Console.WriteLine(item);
        //}
        #endregion

        #region Anonymous Method & Lambda Expression

        //int[] numbers = [9, 2, 7, 3, 1, 5, 6, 0, 8];


        //SortingAlgorithms<int>.BubbleSort(numbers, (v1, v2) => v1 > v2);

        //foreach (var item in numbers)
        //{
        //    Console.WriteLine(item);
        //}

        //string[] names = ["Mahmoud", "Mohammad", "Ahmed", "Omar", "Amr"];

        //SortingAlgorithms<string>.BubbleSort(names, (n1, n2) => n1.Length > n2.Length);

        //foreach (var item in names)
        //{
        //    Console.WriteLine(item);
        //}

        #endregion

        #region built-In Delegates
        //Converter<>

        //List<int> numbers = [9, 2, 7, 3, 1, 5, 6, 0, 8];



        //numbers.ForEach(Console.WriteLine);
        //numbers.

        #endregion
        //Console.ReadLine();



        #region assignment
        List<Book> books = new List<Book>
        {
            new Book("1", "math", new string[] { "yousef", "esam" }, new DateTime(2020, 5, 10), 15000),
            new Book("2", "art C#", new string[] { "omar, malak" }, new DateTime(2021, 7, 15), 20000)
        };


        //Create User Defined Delegate with the same signature of methods existed in Bookfunctions class.
        LibraryEngine.ProcessBooks(books, new BookDelegate(BookFunction.GetTitle));

        //Use the Proper build in delegate. 
        LibraryEngine.ProcessBooks(books, BookFunction.GetAuthors);

        //Anonymous Method (GetISBN).
        LibraryEngine.ProcessBooks(books, delegate (Book b) { return b.ISBN; });


        //Lambda Expression (GetPublicationDate).
        LibraryEngine.ProcessBooks(books, b => b.PublicationData.ToShortDateString());






        #endregion
    }
}
