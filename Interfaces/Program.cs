class Program
{
    static void Main()
    {
        //Example 1
        int[] myData = { 5, 12, 8, 23, 4 };
        
        Interfaces.MyArray myArrayInstance = new Interfaces.MyArray(myData);
        
        myArrayInstance.Show();

        Console.WriteLine(new string('-', 30));

        myArrayInstance.Show("Cool text");
        
        Console.WriteLine(new string('-', 30));

        Console.WriteLine(myArrayInstance.Min());
        Console.WriteLine(myArrayInstance.Max());
        Console.WriteLine(myArrayInstance.Avg());
        Console.WriteLine(myArrayInstance.Search(12));
        Console.WriteLine(myArrayInstance.Search(11));
        
        Console.WriteLine(new string('-', 30));
        
        myArrayInstance.SortAsc();
        myArrayInstance.Show();

        Console.WriteLine();
        
        myArrayInstance.SortDesc();
        myArrayInstance.Show();
        
        Console.WriteLine();
        
        myArrayInstance.SortByParam(true);
        myArrayInstance.Show();
        
        Console.WriteLine();
        
        myArrayInstance.SortByParam(false);
        myArrayInstance.Show();
    }
}