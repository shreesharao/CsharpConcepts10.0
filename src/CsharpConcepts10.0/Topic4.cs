namespace CsharpConcepts10._0;

public static class Topic4
{
    public static void Entry()
    {
        //Parameterless struct constructors
        var address = new Address();
        Console.WriteLine($"City: {address.City}. Country: {address.Country}.");
        Console.WriteLine($"Address: {address}.");

        var person = new Person("Alice", 30);
        Console.WriteLine($"Name: {person.Name}. Age: {person.Age}.");
        Console.WriteLine($"Person: {person}.");
        person.Age = 31; // Allowed: record struct properties are mutable
        Console.WriteLine($"Updated person: {person}.");

        var personWithDefaults = new PersonWithDefaults();
        //init only properties can be set in object initializer or constructor, not after construction
        //personWithDefaults.Name = "Bob";
        
        Console.WriteLine($"Name: {personWithDefaults.Name}. Age: {personWithDefaults.Age}.");
        Console.WriteLine($"Person with defaults: {personWithDefaults}.");
    }

    private struct Address
    {
        public Address()
        {
            City = "<unknown>";
        }
        public string City { get; init; }

        //Parameterless struct constructors with field initializers
        public string Country { get; init; } = "<unknown>";
    }

    private record struct Person(string Name, int Age);

    private readonly record struct PersonWithDefaults(string Name = "<unknown>", int Age = 0);
}


