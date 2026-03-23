namespace NewCSharpFeatures
{
    /// <summary>
    /// Demonstrates C# 9.0 features
    /// </summary>
    public class CSharp9Features
    {
        public static void DemonstrateCSharp9Features()
        {
            Console.WriteLine("\n=== C# 9.0 Features Demo ===\n");

            // 1. Records
            DemonstrateRecords();  // ✔

            // 2. Init-only setters
            DemonstrateInitOnlySetters(); // ✔

            // 3. Top-level statements (demonstrated in Program.cs) // ✔
            Console.WriteLine("--- Top-level Statements ---");
            Console.WriteLine("See Program.cs for top-level statements example\n");

            // 4. Pattern Matching Enhancements
            DemonstratePatternMatchingEnhancements();

            // 5. Target-typed new expressions
            DemonstrateTargetTypedNew();  // ✔

            // 6. Covariant return types
            DemonstrateCovariantReturnTypes();

            // 7. Extension GetEnumerator support for foreach
            Console.WriteLine("--- Extension GetEnumerator ---");
            Console.WriteLine("Allows foreach on types via extension methods\n");

            // 8. Lambda discard parameters
            DemonstrateLambdaDiscardParameters();

            // 9. Native sized integers
            DemonstrateNativeSizedIntegers();
        }

        private static void DemonstrateRecords()
        {
            Console.WriteLine("--- Records ---");

            var person1 = new PersonRecord("John", "Doe", 30);
            var person2 = new PersonRecord("John", "Doe", 30);
            var person3 = new PersonRecord("Jane", "Doe", 28);

            Console.WriteLine($"Person1: {person1}");
            Console.WriteLine($"Person1 == Person2: {person1 == person2}"); // Value equality
            Console.WriteLine($"Person1 == Person3: {person1 == person3}");

            // With expression - non-destructive mutation
            var person4 = person1 with { Age = 31 };
            Console.WriteLine($"Person4 (person1 with new age): {person4}");
            Console.WriteLine($"Person1 (unchanged): {person1}");

            // Deconstruction
            var (firstName, lastName, age) = person1;
            Console.WriteLine($"Deconstructed: {firstName} {lastName}, {age} years old\n");
        }

        private static void DemonstrateInitOnlySetters()
        {
            Console.WriteLine("--- Init-only Setters ---");

            var book = new Book
            {
                Title = "C# in Depth",
                Author = "Jon Skeet",
                ISBN = "978-1617294532"
            };

            Console.WriteLine($"Book: {book.Title} by {book.Author}");
            // book.Title = "New Title"; // Error: init-only property
            Console.WriteLine("Init-only properties can only be set during initialization\n");
        }

        private static void DemonstratePatternMatchingEnhancements()
        {
            Console.WriteLine("--- Pattern Matching Enhancements ---");

            // Relational patterns
            var temperature = 25;
            var description = temperature switch
            {
                < 0 => "Freezing",
                >= 0 and < 10 => "Cold",
                >= 10 and < 20 => "Cool",
                >= 20 and < 30 => "Warm",
                >= 30 => "Hot"
            };
            Console.WriteLine($"Temperature {temperature}°C is {description}");

            // Logical patterns (and, or, not)
            var number = 15;
            var category = number switch
            {
                < 0 => "Negative",
                0 => "Zero",
                > 0 and <= 10 => "Small positive",
                > 10 and <= 100 => "Medium positive",
                > 100 => "Large positive"
            };
            Console.WriteLine($"Number {number} is {category}");

            // Type patterns
            object obj = "Hello, World!";
            var result = obj switch
            {
                string s when s.Length > 10 => $"Long string: {s.Length} chars",
                string s => $"Short string: {s.Length} chars",
                int i => $"Integer: {i}",
                _ => "Unknown type"
            };
            Console.WriteLine($"Object analysis: {result}");

            // Not pattern
            int? nullableValue = 42;
            if (nullableValue is not null and not 0)
            {
                Console.WriteLine($"Value {nullableValue} is not null and not zero");
            }
            Console.WriteLine();
        }

        private static void DemonstrateTargetTypedNew()
        {
            Console.WriteLine("--- Target-typed New Expressions ---");

            // Old way
            Point oldWay = new Point(1, 2);
            Console.WriteLine($"Old way: {oldWay}");

            // New way - type inferred from variable declaration
            Point newWay = new(3, 4);
            Console.WriteLine($"New way: {newWay}");

            // Also works with fields and properties
            var vehicle = new Vehicle
            {
                Engine = new() { Horsepower = 300, Type = "V8" },
                Wheels = new() {
                    new() { Size = 18 },
                    new() { Size = 18 },
                    new() { Size = 18 },
                    new() { Size = 18 }
                }
            };
            Console.WriteLine($"Vehicle with {vehicle.Engine.Horsepower}hp {vehicle.Engine.Type} engine");
            Console.WriteLine($"Wheels: {vehicle.Wheels.Count} x {vehicle.Wheels[0].Size}\"\n");
        }

        private static void DemonstrateCovariantReturnTypes()
        {
            Console.WriteLine("--- Covariant Return Types ---");

            Animal animal = new Dog();
            Animal clonedAnimal = animal.Clone();
            Console.WriteLine($"Cloned animal type: {clonedAnimal.GetType().Name}");

            Dog dog = new Dog();
            Dog clonedDog = dog.Clone(); // Returns Dog, not Animal
            Console.WriteLine($"Cloned dog type: {clonedDog.GetType().Name}");
            Console.WriteLine();
        }

        private static void DemonstrateLambdaDiscardParameters()
        {
            Console.WriteLine("--- Lambda Discard Parameters ---");

            // When you don't need a parameter
            Func<int, int, int> addOne = (_, _) => 1;
            Console.WriteLine($"Discard parameters result: {addOne(100, 200)}");

            // More practical example - event handlers
            var button = new Button();
            button.Click += (_, _) => Console.WriteLine("Button clicked!");
            button.SimulateClick();
            Console.WriteLine();
        }

        private static void DemonstrateNativeSizedIntegers()
        {
            Console.WriteLine("--- Native-sized Integers (nint, nuint) ---");

            nint nativeInt = 42;
            nuint nativeUInt = 100;

            Console.WriteLine($"nint: {nativeInt} (size: {nint.Size} bytes)");
            Console.WriteLine($"nuint: {nativeUInt} (size: {nuint.Size} bytes)");
            Console.WriteLine($"Native integers match pointer size on this platform\n");
        }
    }

    // Supporting types for C# 9 features
    public record PersonRecord(string FirstName, string LastName, int Age);

    public class Book
    {
        public string Title { get; init; }
        public string Author { get; init; } = "";
        public string ISBN { get; init; } = "";
    }

    public class Engine
    {
        public int Horsepower { get; set; }
        public string Type { get; set; } = "";
    }

    public class Wheel
    {
        public int Size { get; set; }
    }

    public class Vehicle
    {
        public Engine Engine { get; set; } = new();
        public List<Wheel> Wheels { get; set; } = new();
    }

    public class Animal
    {
        public virtual Animal Clone() => new Animal();
    }

    public class Dog : Animal
    {
        // Covariant return type - returns Dog instead of Animal
        public override Dog Clone() => new Dog();
    }

    public class Button
    {
        public event EventHandler? Click;

        public void SimulateClick()
        {
            Click?.Invoke(this, EventArgs.Empty);
        }
    }
}


