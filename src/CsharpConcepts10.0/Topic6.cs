using System;

namespace CsharpConcepts10._0;

public static class Topic6
{
    public static void Entry()
    {
        object obj = new Person { Name = "Alice", Age = 30, Address = new Address { City = "New York", Country = "USA" } };
        if (obj is Person { Name: "Alice", Address.City: "New York"}) //Extended property matching
        {
            Console.WriteLine("Matched Alice, age 30");
        }
    }

    private sealed class Person
    {
        public required string Name { get; init; }
        public int Age { get; init; }
        public required Address Address { get; init; }


    }
    public class Address
    {
        public required string City { get; init; }
        public required string Country { get; init; }
    }
}
