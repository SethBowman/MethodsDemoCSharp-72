namespace MethodsDemoCSharp_72;

class Program
{
    //Create custom methods here
    
    static void Main(string[] args)
    {
        // Console.WriteLine("Hello, World!");
        // string response = Console.ReadLine();
        // Console.WriteLine(response);
        
        //calling a method (using your method)
        GreetUserByName("Seth");
        GreetUserByName("Jim");

        int sum = AddInts(5, 5);
        Console.WriteLine(sum);
    }
    
    //Or create custom methods here
    
    //method definiton (creating a method)
    //access modifier - return type - method name (PascalCase) - parameter list - scope/body
    public static void GreetUserByName(string name)
    {
        Console.WriteLine($"Hello, {name}!");
    }

    public static int AddInts(int numOne, int numTwo)
    {
        //int sum = numOne + numTwo;
        return numOne + numTwo;
    }
}
