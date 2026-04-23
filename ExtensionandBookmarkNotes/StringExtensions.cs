namespace BookmarkNotes
{
    internal static class StringExtensions
    {//straight up google how to make an extension method to shorten something down.
        public static void Extensions{
        //basically bro turned console.writeline into .wl();

        //even going so far as to show off the way a student did it which was just 
        //"big blah of random text to print off".wl();  //crazy that you can just dot print the end of a string with no declaration.

        }
    }

public static class ConsoleExtensions
{
    /* 
     * Extension methods must be defined in a static class to be recognized by the compiler.
     * The 'this' keyword on the first parameter tells C# which type you are extending.
     * They allow you to "add" methods to existing types without modifying their original source code.
     */
    public static void Print(this string text)
    {
        Console.WriteLine(text);
    }

    // You can also add logic, like printing in a specific color
    public static void PrintError(this string message)
    {
        var originalColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERROR]: {message}");
        Console.ForegroundColor = originalColor;
    }
}

class Program
{
    static void Main()
    {
        string greeting = "Hello, World!";
        
        // Calling the extension method as if it were an instance method
        greeting.Print(); 

        // Using the custom error extension
        "Something went wrong".PrintError();
    }
}










}