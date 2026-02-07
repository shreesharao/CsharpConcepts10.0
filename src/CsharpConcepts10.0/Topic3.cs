using System.Runtime.InteropServices;

namespace CsharpConcepts10._0;

public static class Topic3
{
    public static void Entry()
    {
        //Natural types for lambdas
        var print = (string text) => Console.WriteLine(text);
        print("hello");

        var readFunc = (Action<string> function) => function("hello");
        readFunc(print);

        //Natural types for method groups        
        var read = Console.Read; // Just one overload; Func<int> inferred
        //var write = Console.Write; // ERROR: Multiple overloads, can't choose

        //Return types for lambdas
        var choose = object (bool b) => b ? 1 : "two"; // Func<bool, object>

        //Attributes on lambdas
        var printAgain = [ComVisible(true)] (string text) =>
        {
            Console.WriteLine(text);
        };
    }
}
