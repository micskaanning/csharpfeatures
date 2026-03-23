namespace NewCSharpFeatures
{
    /// <summary>
    /// Demonstrates C# 10.0 features
    /// </summary>
    public class CSharp10Features
    {
        public static void DemonstrateCSharp10Features()
        {
            Console.WriteLine("\n=== C# 10.0 Features Demo ===\n");

            // 1. Record structs
            DemonstrateRecordStructs();

            // 2. Global using directives (see GlobalUsings.cs)  // ✔
            Console.WriteLine("--- Global Using Directives ---");
            Console.WriteLine("See .csproj file with <ImplicitUsings>enable</ImplicitUsings>\n");

            // 3. File-scoped namespaces (demonstrated in file structure)  // ✔
            Console.WriteLine("--- File-scoped Namespaces ---");
            Console.WriteLine("Uses 'namespace NewCSharpFeatures;' instead of braces\n");

            // 4. Extended property patterns
            DemonstrateExtendedPropertyPatterns();

            // 5. Lambda improvements
            DemonstrateLambdaImprovements();

            // 6. Constant interpolated strings
            DemonstrateConstantInterpolatedStrings();

            // 7. Record types can seal ToString()
            Console.WriteLine("--- Sealed ToString in Records ---");
            Console.WriteLine("Records can now seal ToString() to prevent overriding\n");

            // 8. Improved definite assignment
            DemonstrateImprovedDefiniteAssignment();

            // 9. CallerArgumentExpression attribute
            DemonstrateCallerArgumentExpression();

            // 10. Enhanced #line pragma
            Console.WriteLine("--- Enhanced #line Pragma ---");
            Console.WriteLine("Enhanced source mapping for source generators\n");
        }

        private static void DemonstrateRecordStructs()
        {
            Console.WriteLine("--- Record Structs ---");

            var point1 = new PointStruct(10, 20);
            var point2 = new PointStruct(10, 20);
            var point3 = new PointStruct(15, 25);

            Console.WriteLine($"Point1: {point1}");
            Console.WriteLine($"Point1 == Point2: {point1 == point2}"); // Value equality
            Console.WriteLine($"Point1 == Point3: {point1 == point3}");

            // With expression on struct
            var point4 = point1 with { Y = 30 };
            Console.WriteLine($"Point4 (point1 with new Y): {point4}");

            // Readonly record struct
            var readonlyPoint = new ReadonlyPointStruct(5, 10);
            Console.WriteLine($"Readonly point: {readonlyPoint}");
            // Cannot modify: readonlyPoint.X = 15;

            // Mutable record struct with init
            var mutablePoint = new MutablePointStruct { X = 7, Y = 14 };
            mutablePoint.X = 8; // Can modify after initialization
            Console.WriteLine($"Mutable point after modification: {mutablePoint}\n");
        }

        private static void DemonstrateExtendedPropertyPatterns()
        {
            Console.WriteLine("--- Extended Property Patterns ---");

            var order = new Order
            {
                Customer = new Customer
                {
                    Name = "Alice",
                    Address = new Address2
                    {
                        City = "Seattle",
                        State = "WA"
                    }
                },
                Total = 150.00m
            };

            // Extended property pattern - access nested properties directly
            var discount = order switch
            {
                { Customer.Address.State: "WA", Total: > 100 } => 0.1m,
                { Customer.Address.State: "CA", Total: > 100 } => 0.08m,
                { Total: > 200 } => 0.05m,
                _ => 0m
            };

            Console.WriteLine($"Order for {order.Customer.Name} in {order.Customer.Address.City}, {order.Customer.Address.State}");
            Console.WriteLine($"Total: ${order.Total:F2}, Discount: {discount * 100}%\n");
        }

        private static void DemonstrateLambdaImprovements()
        {
            Console.WriteLine("--- Lambda Improvements ---");

            // Natural type for lambdas
            var lambda = (int x) => x * 2;
            Console.WriteLine($"Lambda type inferred: {lambda(5)}");

            // Explicit return type
            var parseNumber = int (string s) => int.Parse(s);
            Console.WriteLine($"Lambda with explicit return type: {parseNumber("42")}");

            // Attributes on lambdas
            var validatedAction = [Obsolete("Use new method")] (string s) =>
            {
                Console.WriteLine($"Processing: {s}");
            };
            validatedAction("test");

            // Lambda with var parameters
            var addNumbers = (int x, int y) => x + y;
            Console.WriteLine($"Add numbers: {addNumbers(10, 20)}\n");
        }

        private static void DemonstrateConstantInterpolatedStrings()
        {
            Console.WriteLine("--- Constant Interpolated Strings ---");

            const string firstName = "John";
            const string lastName = "Doe";
            const string fullName = $"{firstName} {lastName}";

            Console.WriteLine($"Constant interpolated string: {fullName}");
            Console.WriteLine($"This was created at compile time!\n");
        }

        private static void DemonstrateImprovedDefiniteAssignment()
        {
            Console.WriteLine("--- Improved Definite Assignment ---");

            // The compiler is smarter about tracking variable initialization
            int value;

            bool condition = true;
            if (condition)
            {
                value = 10;
            }
            else
            {
                value = 20;
            }

            // In C# 10, this is recognized as definitely assigned
            Console.WriteLine($"Value is definitely assigned: {value}");

            // Null check improvements
            string? possiblyNull = GetStringOrNull();
            if (possiblyNull is null)
            {
                return;
            }

            // Compiler knows possiblyNull is not null here
            Console.WriteLine($"String length: {possiblyNull.Length}\n");

            static string? GetStringOrNull() => DateTime.Now.Second % 2 == 0 ? "Even" : null;
        }

        private static void DemonstrateCallerArgumentExpression()
        {
            Console.WriteLine("--- CallerArgumentExpression ---");

            int x = 10;
            int y = 20;
            AssertGreaterThan(x, y);
            Console.WriteLine();
        }

        private static void AssertGreaterThan(
            int value,
            int threshold,
            [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? valueExpression = null,
            [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(threshold))] string? thresholdExpression = null)
        {
            if (value <= threshold)
            {
                Console.WriteLine($"Assertion failed: {valueExpression} ({value}) should be greater than {thresholdExpression} ({threshold})");
            }
            else
            {
                Console.WriteLine($"Assertion passed: {valueExpression} ({value}) > {thresholdExpression} ({threshold})");
            }
        }
    }

    // Supporting types for C# 10 features

    // Record struct (C# 10)
    public record struct PointStruct(int X, int Y);

    // Readonly record struct
    public readonly record struct ReadonlyPointStruct(int X, int Y);

    // Record struct with mutable properties
    public record struct MutablePointStruct
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

    public class Customer
    {
        public string Name { get; set; } = "";
        public Address2 Address { get; set; } = new();
    }

    public class Address2
    {
        public string City { get; set; } = "";
        public string State { get; set; } = "";
    }

    public class Order
    {
        public Customer Customer { get; set; } = new();
        public decimal Total { get; set; }
    }
}

