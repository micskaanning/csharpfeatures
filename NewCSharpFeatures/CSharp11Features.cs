using System.Numerics;

namespace NewCSharpFeatures
{
    /// <summary>
    /// Demonstrates C# 11.0 features
    /// </summary>
    public class CSharp11Features
    {
        public static void DemonstrateCSharp11Features()
        {
            Console.WriteLine("\n=== C# 11.0 Features Demo ===\n");

            // 1. Raw string literals
            DemonstrateRawStringLiterals();  // ✔

            // 2. Generic math support
            DemonstrateGenericMath();  // ✔

            // 3. List patterns
            DemonstrateListPatterns();

            // 4. File-local types
            Console.WriteLine("--- File-local Types ---");
            Console.WriteLine("Use 'file' modifier to make types visible only in current file\n");

            // 5. Required members
            DemonstrateRequiredMembers(); // ✔

            // 6. Auto-default structs
            DemonstrateAutoDefaultStructs();

            // 7. Pattern match Span<char> on a constant string
            DemonstrateSpanPatternMatching();

            // 8. Extended nameof scope
            DemonstrateExtendedNameof();

            // 9. Numeric IntPtr
            DemonstrateNumericIntPtr();

            // 10. Ref fields and scoped ref
            Console.WriteLine("--- Ref Fields ---");
            Console.WriteLine("Ref fields in ref structs for low-level performance scenarios\n");

            // 11. Improved method group conversion
            DemonstrateImprovedMethodGroupConversion();

            // 12. UTF-8 string literals
            DemonstrateUtf8StringLiterals();
        }

        private static void DemonstrateRawStringLiterals()
        {
            Console.WriteLine("--- Raw String Literals ---");

            // Single line raw string
            string singleLine = """This is a "raw" string literal""";
            Console.WriteLine(singleLine);

            // Multi-line raw string with proper indentation
            string json = """
                {
                    "name": "John Doe",
                    "age": 30,
                    "email": "john@example.com",
                    "address": {
                        "city": "Seattle",
                        "state": "WA"
                    }
                }
                """;
            Console.WriteLine("JSON example:");
            Console.WriteLine(json);

            // Raw string with interpolation
            string name = "Alice";
            int age = 25;
            string interpolated = $"""
                User Information:
                - Name: {name}
                - Age: {age}
                - Status: "Active"
                """;
            Console.WriteLine(interpolated);

            // Multiple $ for nested interpolation
            string nested = $$"""
                {
                    "value": {{10 + 20}}
                }
                """;
            Console.WriteLine($"Nested interpolation: {nested}\n");
        }

        private static void DemonstrateGenericMath()
        {
            Console.WriteLine("--- Generic Math Support ---");

            Console.WriteLine($"Sum of integers: {Sum([1, 2, 3, 4, 5])}");
            Console.WriteLine($"Sum of doubles: {Sum([1.5, 2.5, 3.5, 4.5])}");
            Console.WriteLine($"Sum of decimals: {Sum([1.1m, 2.2m, 3.3m])}");

            Console.WriteLine($"Average of integers: {Average([10, 20, 30, 40])}");
            Console.WriteLine($"Average of doubles: {Average([1.5, 2.5, 3.5])}\n");

            static T Sum<T>(T[] values) where T : INumber<T>
            {
                T sum = T.Zero;
                foreach (var value in values)
                {
                    sum += value;
                }
                return sum;
            }

            static T Average<T>(T[] values) where T : INumber<T>
            {
                if (values.Length == 0) return T.Zero;
                T sum = Sum(values);
                return sum / T.CreateChecked(values.Length);
            }
        }

        private static void DemonstrateListPatterns()
        {
            Console.WriteLine("--- List Patterns ---");

            int[] numbers1 = [1, 2, 3, 4, 5];
            int[] numbers2 = [1, 2];
            int[] numbers3 = [];

            CheckPattern(numbers1);
            CheckPattern(numbers2);
            CheckPattern(numbers3);
            CheckPattern([10, 20, 30]);
            Console.WriteLine();

            static void CheckPattern(int[] array)
            {
                var description = array switch
                {
                    [] => "Empty array",
                    [var single] => $"Single element: {single}",
                    [var first, var second] => $"Two elements: {first}, {second}",
                    [var first, .., var last] => $"Multiple elements, first: {first}, last: {last}",
                    _ => "Unknown pattern"
                };
                Console.WriteLine($"Pattern: {description}");

                // More specific patterns
                var result = array switch
                {
                    [1, 2, 3, ..] => "Starts with 1, 2, 3",
                    [.., 99] => "Ends with 99",
                    [_, _, _] => "Exactly three elements",
                    [> 5, ..] => "First element greater than 5",
                    _ => "Other"
                };
                Console.WriteLine($"  Result: {result}");
            }
        }

        private static void DemonstrateRequiredMembers()
        {
            Console.WriteLine("--- Required Members ---");

            // Must initialize required properties
            var employee = new Employee
            {
                Id = 1,
                Name = "John Doe",
                Email = "john@example.com"
            };

            Console.WriteLine($"Employee: {employee.Name} ({employee.Email})");
            Console.WriteLine($"Department: {employee.Department ?? "Not assigned"}\n");

            // This would cause compile error:
            // var invalid = new Employee { Id = 1, Name = "Jane" }; // Missing Email
        }

        private static void DemonstrateAutoDefaultStructs()
        {
            Console.WriteLine("--- Auto-default Structs ---");

            // In C# 11, struct constructors automatically initialize all fields
            var point = new PointStruct11(10);
            Console.WriteLine($"Point: X={point.X}, Y={point.Y}");
            Console.WriteLine($"Y was auto-initialized to default (0)\n");
        }

        private static void DemonstrateSpanPatternMatching()
        {
            Console.WriteLine("--- Span Pattern Matching ---");

            ReadOnlySpan<char> text = "Hello, World!";

            var result = text switch
            {
                "Hello" => "Greeting",
                "Goodbye" => "Farewell",
                ['H', 'e', 'l', 'l', 'o', ..] => "Starts with Hello",
                _ => "Other"
            };

            Console.WriteLine($"Span pattern result: {result}\n");
        }

        private static void DemonstrateExtendedNameof()
        {
            Console.WriteLine("--- Extended nameof Scope ---");

            // nameof can now access parameter names in attributes
            var person = new PersonWithValidation { Name = "John", Age = 25 };
            Console.WriteLine($"Person: {person.Name}, Age: {person.Age}");
            Console.WriteLine("See attribute usage in PersonWithValidation class\n");
        }

        private static void DemonstrateNumericIntPtr()
        {
            Console.WriteLine("--- Numeric IntPtr ---");

            // IntPtr and UIntPtr can now be used in numeric operations
            nint a = 10;
            nint b = 20;
            nint sum = a + b;

            Console.WriteLine($"nint arithmetic: {a} + {b} = {sum}");

            nuint ua = 100;
            nuint ub = 50;
            nuint difference = ua - ub;

            Console.WriteLine($"nuint arithmetic: {ua} - {ub} = {difference}\n");
        }

        private static void DemonstrateImprovedMethodGroupConversion()
        {
            Console.WriteLine("--- Improved Method Group Conversion ---");

            // Better type inference for method groups
            var parser = ParseInt;
            var result = parser("42");
            Console.WriteLine($"Parsed value: {result}");

            // Works with generic methods too
            var list = new List<string> { "1", "2", "3" };
            var numbers = list.Select(ParseInt);
            Console.WriteLine($"Parsed numbers: {string.Join(", ", numbers)}\n");

            static int ParseInt(string s) => int.Parse(s);
        }

        private static void DemonstrateUtf8StringLiterals()
        {
            Console.WriteLine("--- UTF-8 String Literals ---");

            // UTF-8 string literal with 'u8' suffix
            ReadOnlySpan<byte> utf8String = "Hello, World!"u8;
            Console.WriteLine($"UTF-8 string length: {utf8String.Length} bytes");
            Console.WriteLine($"First byte: {utf8String[0]} ('{(char)utf8String[0]}')");

            // Useful for performance-sensitive scenarios
            ReadOnlySpan<byte> utf8Json = """{"key":"value"}"""u8;
            Console.WriteLine($"UTF-8 JSON: {utf8Json.Length} bytes\n");
        }
    }

    // Supporting types for C# 11 features

    public class Employee
    {
        public required int Id { get; init; }
        public required string Name { get; init; }
        public required string Email { get; init; }
        public string? Department { get; init; }
    }

    public struct PointStruct11
    {
        public int X;
        public int Y;

        // In C# 11, Y is automatically initialized to 0
        public PointStruct11(int x)
        {
            X = x;
            // Y is auto-initialized
        }
    }

    public class PersonWithValidation
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
    }

    // File-local type (only visible in this file)
    file class FileLocalHelper
    {
        public static string GetMessage() => "This is a file-local type";
    }
}


