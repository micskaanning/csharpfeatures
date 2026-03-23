using StringList = System.Collections.Generic.List<string>;
using Coordinate = (int X, int Y);
using IntArray = int[];

namespace NewCSharpFeatures
{
    /// <summary>
    /// Demonstrates C# 12.0 features
    /// </summary>
    public class CSharp12Features
    {
        public static void DemonstrateCSharp12Features()
        {
            Console.WriteLine("\n=== C# 12.0 Features Demo ===\n");

            // 1. Primary constructors
            DemonstratePrimaryConstructors(); // ✔

            // 2. Collection expressions
            DemonstrateCollectionExpressions();// ✔

            // 3. Inline arrays
            Console.WriteLine("--- Inline Arrays ---");
            Console.WriteLine("Fixed-size arrays as struct fields for performance\n");

            // 4. Optional parameters in lambda expressions
            DemonstrateOptionalLambdaParameters();

            // 5. ref readonly parameters
            DemonstrateRefReadonlyParameters();

            // 6. Alias any type
            DemonstrateAliasAnyType();

            // 7. Experimental attribute
            Console.WriteLine("--- Experimental Attribute ---");
            Console.WriteLine("Mark APIs as experimental with [Experimental] attribute\n");

            // 8. Interceptors (preview)
            Console.WriteLine("--- Interceptors ---");
            Console.WriteLine("Advanced feature for source generators (preview)\n");
        }

        private static void DemonstratePrimaryConstructors()
        {
            Console.WriteLine("--- Primary Constructors ---");

            var person = new PersonPrimary("Alice", 30);
            Console.WriteLine($"Person: {person.GetInfo()}");

            var point = new Point3D(10, 20, 30);
            Console.WriteLine($"Point: {point}");
            Console.WriteLine($"Distance from origin: {point.DistanceFromOrigin():F2}");

            var logger = new TimestampLogger("MainLogger");
            logger.Log("Application started");
            logger.Log("Processing data");
            Console.WriteLine();
        }

        private static void DemonstrateCollectionExpressions()
        {
            Console.WriteLine("--- Collection Expressions ---");

            // Array initialization
            int[] numbers = [1, 2, 3, 4, 5];
            Console.WriteLine($"Array: [{string.Join(", ", numbers)}]");

            // List initialization
            List<string> names = ["Alice", "Bob", "Charlie"];
            Console.WriteLine($"List: [{string.Join(", ", names)}]");

            // Span initialization
            Span<int> span = [10, 20, 30, 40];
            Console.WriteLine($"Span: [{string.Join(", ", span.ToArray())}]");

            // Empty collection
            int[] empty = [];
            Console.WriteLine($"Empty: [{string.Join(", ", empty)}]");

            // Spread operator (..)
            int[] first = [1, 2, 3];
            int[] second = [4, 5, 6];
            int[] combined = [..first, ..second];
            Console.WriteLine($"Combined with spread: [{string.Join(", ", combined)}]");

            // Mix elements and spreads
            int[] mixed = [0, ..first, 10, ..second, 20];
            Console.WriteLine($"Mixed: [{string.Join(", ", mixed)}]");

            // Works with any collection type
            HashSet<int> set = [1, 2, 3, 3, 2, 1]; // Duplicates removed
            Console.WriteLine($"HashSet: [{string.Join(", ", set)}]");

            // Collection expression in method call
            PrintCollection([100, 200, 300]);
            Console.WriteLine();

            static void PrintCollection(IEnumerable<int> collection)
            {
                Console.WriteLine($"Method parameter: [{string.Join(", ", collection)}]");
            }
        }

        private static void DemonstrateOptionalLambdaParameters()
        {
            Console.WriteLine("--- Optional Parameters in Lambda Expressions ---");

            // Lambda with optional parameters
            var greet = (string name, string greeting = "Hello") => $"{greeting}, {name}!";

            Console.WriteLine(greet("Alice"));
            Console.WriteLine(greet("Bob", "Hi"));
            Console.WriteLine(greet("Charlie", "Welcome"));

            // More complex example
            var calculate = (int a, int b, string operation = "add") => operation switch
            {
                "add" => a + b,
                "subtract" => a - b,
                "multiply" => a * b,
                _ => 0
            };

            Console.WriteLine($"Calculate 10, 5: {calculate(10, 5)}");
            Console.WriteLine($"Calculate 10, 5, subtract: {calculate(10, 5, "subtract")}");
            Console.WriteLine($"Calculate 10, 5, multiply: {calculate(10, 5, "multiply")}\n");
        }

        private static void DemonstrateRefReadonlyParameters()
        {
            Console.WriteLine("--- ref readonly Parameters ---");

            var largeStruct = new LargeStruct(1, 2, 3, 4, 5);

            // Pass by ref readonly - no copy, no modification
            ProcessStruct(ref largeStruct);
            Console.WriteLine($"Original struct unchanged: Value1={largeStruct.Value1}");

            // Compare performance implications
            Console.WriteLine("ref readonly avoids copying large structs while preventing modification\n");

            static void ProcessStruct(ref readonly LargeStruct data)
            {
                Console.WriteLine($"Processing: Value1={data.Value1}, Value2={data.Value2}");
                // Cannot modify: data.Value1 = 100; // Compiler error
            }
        }

        private static void DemonstrateAliasAnyType()
        {
            Console.WriteLine("--- Alias Any Type ---");

            // Can now alias any type, including tuples, arrays, pointers
            StringList names = ["Alice", "Bob", "Charlie"];
            Console.WriteLine($"String list: [{string.Join(", ", names)}]");

            Coordinate coord = (10, 20);
            Console.WriteLine($"Coordinate: {coord}");

            IntArray numbers = [1, 2, 3, 4, 5];
            Console.WriteLine($"Int array: [{string.Join(", ", numbers)}]\n");
        }
    }

    // Supporting types for C# 12 features

    // Primary constructor for classes
    public class PersonPrimary(string name, int age)
    {
        // Primary constructor parameters can be used throughout the class
        public string Name { get; } = name;
        public int Age { get; } = age;

        public string GetInfo() => $"{Name} is {Age} years old";

        public void CelebrateBirthday()
        {
            // Can reference constructor parameters
            Console.WriteLine($"{Name} is now {Age + 1} years old!");
        }
    }

    // Primary constructor for structs
    public struct Point3D(int x, int y, int z)
    {
        public int X { get; } = x;
        public int Y { get; } = y;
        public int Z { get; } = z;

        public double DistanceFromOrigin()
        {
            return Math.Sqrt(x * x + y * y + z * z);
        }

        public override string ToString() => $"({x}, {y}, {z})";
    }

    // Primary constructor with dependency injection pattern
    public class TimestampLogger(string name)
    {
        private readonly string _name = name;

        public void Log(string message)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] [{_name}] {message}");
        }
    }

    public struct LargeStruct(int v1, int v2, int v3, int v4, int v5)
    {
        public int Value1 = v1;
        public int Value2 = v2;
        public int Value3 = v3;
        public int Value4 = v4;
        public int Value5 = v5;
    }

    // Type aliases (using directives at file level)
}



