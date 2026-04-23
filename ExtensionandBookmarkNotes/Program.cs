using System;
using BookmarkNotes;
public class Program
{
    static void Main()
    {
        string sentence = "The quick brown fox jumped over the lazy dog";

        //Console.WriteLine(StringExtension.WordCount(sentence));
        // or make it even smaller

        Console.WriteLine(sentence);
        sentence.WordCount();

         string greeting = "Hello, World!";
        
        // Calling the extension method as if it were an instance method
        greeting.Print(); 

        // Using the custom error extension
        "Something went wrong".PrintError();

    }
}

public class Party
{
    //PascalCase
    //cool_method
    public const int MAX_MEMBERS = 10; //screaming snake case, allcaps
    //const is constant - doesnt change, not a variable

    public void DoTheThing() // this does not work
    {
        MAX_MEMBERS = 11;
    }

    public readonly int Whatever;

    //public internal protect private
    //public and private are basically the only ones every really used.
    



}