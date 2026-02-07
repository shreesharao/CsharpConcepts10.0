namespace CsharpConcepts10._0;

public static class Topic1
{
    public static void Entry()
    {
        // This is coming from global usings which are added because 
        // I have set the <ImplicitUsings>enable</ImplicitUsings> in the project file. 
        // This is a new feature in C# 10.0 which allows us to use the types 
        // from the namespaces without having to add the using directives at the top of the file.
        Console.WriteLine("Hello, World!");
    }
}
