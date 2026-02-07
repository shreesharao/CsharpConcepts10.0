namespace CsharpConcepts10._0;

public static class Topic5
{
    public static void Entry()
    {
        //If all the holes of an interpolated string are constant strings, 
        // then the resulting string is now also constant
        const string message = $"Hello, World from {nameof(Entry)}!";
        
        // ERROR: Interpolated string expressions cannot be const if they contain non-constant expressions
        //const string message2 = $"Hello, World from {nameof(Entry)} at {DateTime.UtcNow}!";

        Console.WriteLine(message);
    }
}
