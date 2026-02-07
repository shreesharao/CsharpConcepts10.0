using System;
using System.Runtime.CompilerServices;

namespace CsharpConcepts10._0;

public static class Topic7
{
    public static void Entry()
    {
        CheckCondition(1 + 1 == 2);
        CheckCondition(1 > 2);
    }

    private static void CheckCondition(bool condition, [CallerArgumentExpression("condition")] string? message = default)
    {
        Console.WriteLine($"Condition: {condition}. Message: {message}");
        message = null;
        ArgumentNullException.ThrowIfNull(message);
    }

}
