namespace NewCSharpFeatures
{
    /// <summary>
    /// Demonstrates C# 8.0 features
    /// </summary>
    public class CSharp8Features
    {
        public static void DemonstrateCSharp8Features()
        {
            Console.WriteLine("\n=== C# 8.0 Features Demo ===\n");

            // 1. Switch Expressions
            DemonstrateSwitchExpressions(); // ✔

            // 2. Property Patterns
            DemonstratePropertyPatterns();

            // 3. Tuple Patterns
            DemonstrateTuplePatterns();  // ✔

            // 4. Positional Patterns
            DemonstratePositionalPatterns();

            // 5. Using Declarations
            DemonstrateUsingDeclarations(); // ✔

            // 6. Static Local Functions
            DemonstrateStaticLocalFunctions();

            // 7. Indices and Ranges
            DemonstrateIndicesAndRanges();

            // 8. Null-coalescing Assignment
            DemonstrateNullCoalescingAssignment();  // ✔

            // 9. Asynchronous Streams
            DemonstrateAsyncStreams();

            // 10. Default Interface Methods
            DemonstrateDefaultInterfaceMethods();

            // 11. Nullable Reference Types
            DemonstrateNullableReferenceTypes(); // ✔ // ✔
        }

        private static void DemonstrateSwitchExpressions()
        {
            Console.WriteLine("--- Switch Expressions ---");

            var day = new Random().Next(2) % 2 == 1
                ? DayOfWeek.Friday
                : DayOfWeek.Monday;

            var dayType = day switch
            {
                DayOfWeek.Saturday or DayOfWeek.Sunday => "Weekend",
                DayOfWeek.Monday => "Start of work week",
                DayOfWeek.Friday => "End of work week",
                _ => "Midweek"
            };
            Console.WriteLine($"{day} is: {dayType}");

            // With property patterns
            // var point = new Point(3, 4);
            //
            // var quadrant = point switch
            // {
            //     { X: 0, Y: 0 } => "Origin",
            //     { X: > 0, Y: > 0 } => "Quadrant 1",
            //     { X: < 0, Y: > 0 } => "Quadrant 2",
            //     { X: < 0, Y: < 0 } => "Quadrant 3",
            //     { X: > 0, Y: < 0 } => "Quadrant 4",
            //     _ => "On axis"
            // };
            // Console.WriteLine($"Point ({point.X}, {point.Y}) is in: {quadrant}\n");
        }

        private static void DemonstratePropertyPatterns()
        {
            Console.WriteLine("--- Property Patterns ---");

            var address = new Address { City = "Seattle", State = "WA", ZipCode = "98101" };
            var description = address switch
            {
                { State: "WA", City: "Seattle" } => "Seattle, Washington",
                { State: "CA", City: "San Francisco" } => "San Francisco, California",
                { State: "NY", City: "New York" } => "New York City",
                _ => $"{address.City}, {address.State}"
            };
            Console.WriteLine($"Address description: {description}\n");
        }

        private static void DemonstrateTuplePatterns()
        {
            Console.WriteLine("--- Tuple Patterns ---");

            var result = RockPaperScissors("rock", "scissors");
            Console.WriteLine($"Rock vs Scissors: {result}");

            result = RockPaperScissors("paper", "rock");
            Console.WriteLine($"Paper vs Rock: {result}\n");

            static string RockPaperScissors(string first, string second) =>
                (first, second) switch
                {
                    ("rock", "paper") => "Paper wins",
                    ("rock", "scissors") => "Rock wins",
                    ("paper", "rock") => "Paper wins",
                    ("paper", "scissors") => "Scissors wins",
                    ("scissors", "rock") => "Rock wins",
                    ("scissors", "paper") => "Scissors wins",
                    (_, _) when first == second => "Tie",
                    _ => "Invalid input"
                };
        }

        private static void DemonstratePositionalPatterns()
        {
            Console.WriteLine("--- Positional Patterns ---");

            var point = new Point(0, 5);
            var location = point switch
            {
                (0, 0) => "Origin",
                (0, _) => "On Y-axis",
                (_, 0) => "On X-axis",
                _ => "Not on axis"
            };
            Console.WriteLine($"Point ({point.X}, {point.Y}) location: {location}\n");
        }

        private static void DemonstrateUsingDeclarations()
        {
            Console.WriteLine("--- Using Declarations ---");

            // Old way: using statement with braces
            // using (var file = new StreamWriter("temp.txt"))
            // {
            //     file.WriteLine("text");
            // }

            // New way: using declaration (disposed at end of scope)
            using var writer = new StringWriter();
            writer.WriteLine("Using declaration example");
            writer.WriteLine("Automatically disposed at end of scope");
            Console.WriteLine($"Written: {writer.ToString().Split('\n')[0]}...\n");
        }

        private static void DemonstrateStaticLocalFunctions()
        {
            Console.WriteLine("--- Static Local Functions ---");

            int y = 5;
            int result = AddValues(3, 4);
            Console.WriteLine($"Result: {result}\n");

            // Static local function - cannot capture local variables
            static int AddValues(int a, int b)
            {
                return a + b;
                // Cannot access 'y' here because function is static
            }
        }

        private static void DemonstrateIndicesAndRanges()
        {
            Console.WriteLine("--- Indices and Ranges ---");

            var numbers = new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            // Index from end using ^
            Console.WriteLine($"Last element: {numbers[^1]}");
            Console.WriteLine($"Second to last: {numbers[^2]}");

            // Range using ..
            var slice = numbers[2..5]; // Elements at indices 2, 3, 4
            Console.WriteLine($"Slice [2..5]: {string.Join(", ", slice)}");

            var fromStart = numbers[..3]; // First 3 elements
            Console.WriteLine($"Slice [..3]: {string.Join(", ", fromStart)}");

            var toEnd = numbers[7..]; // From index 7 to end
            Console.WriteLine($"Slice [7..]: {string.Join(", ", toEnd)}");

            var lastThree = numbers[^3..]; // Last 3 elements
            Console.WriteLine($"Slice [^3..]: {string.Join(", ", lastThree)}\n");
        }

        private static void DemonstrateNullCoalescingAssignment()
        {
            Console.WriteLine("--- Null-coalescing Assignment (??=) ---");

            List<int>? numbers = null;
            Console.WriteLine($"Numbers before: {numbers?.Count ?? 0} items");

            // Assign only if null
            numbers ??= new List<int>();
            Console.WriteLine($"Numbers after ??=: {numbers.Count} items");

            numbers ??= new List<int> { 1, 2, 3 }; // Won't assign, already not null
            Console.WriteLine($"Numbers after second ??=: {numbers.Count} items\n");
        }

        private static void DemonstrateAsyncStreams()
        {
            Console.WriteLine("--- Asynchronous Streams ---");
            Console.WriteLine("Generating async stream...");

            var task = Task.Run(async () =>
            {
                await foreach (var number in GenerateNumbersAsync())
                {
                    Console.WriteLine($"Received: {number}");
                }
            });

            task.Wait();
            Console.WriteLine();

            static async IAsyncEnumerable<int> GenerateNumbersAsync()
            {
                for (int i = 1; i <= 5; i++)
                {
                    await Task.Delay(100); // Simulate async work
                    yield return i * i;
                }
            }
        }

        private static void DemonstrateDefaultInterfaceMethods()
        {
            Console.WriteLine("--- Default Interface Methods ---");

            ILogger logger = new ConsoleLogger();
            logger.Log("This is a log message");
            logger.LogWithTimestamp("This uses default interface implementation");
            Console.WriteLine();
        }

        private static void DemonstrateNullableReferenceTypes()
        {
            Console.WriteLine("--- Nullable Reference Types ---");

            // Nullable string (may be null)
            string? nullableName = GetOptionalName();

            Console.WriteLine($"Nullable string length: {nullableName.Length}");

            // Safe access with null-conditional operator
            Console.WriteLine($"Nullable string length: {nullableName?.Length ?? 0}");

            // Null check before use
            if (nullableName != null)
            {
                Console.WriteLine($"Name found: {nullableName.ToUpper()}");
            }
            else
            {
                Console.WriteLine("Name is null");
            }

            // Working with nullable reference in collections
            List<string?> mixedList = new() { "Apple", null, "Banana", null, "Cherry" };
            Console.WriteLine($"Mixed list count: {mixedList.Count}");

            var nonNullItems = mixedList.Where(item => item != null).ToList();
            Console.WriteLine($"Non-null items: {string.Join(", ", nonNullItems)}");

            // Method with nullable and non-nullable parameters
            ProcessPerson("Bob", GetOptionalName(), null);
            ProcessPerson("Carol", "carol@example.com", "555-1234");

            Console.WriteLine();

            static string? GetOptionalName()
            {
                // Returns null or a string based on current time
                return DateTime.Now.Second % 2 == 0 ? "Even Second Name" : null;
            }

            static void ProcessPerson(string name, string email, string? phoneNumber)
            {
                Console.WriteLine($"Person: {name}, Email: {email}, Phone: {phoneNumber ?? "Not provided"}");
            }
        }
    }

    // Supporting types
    public record Point(int X, int Y);

    public class Address
    {
        public string City { get; set; } = "";
        public string State { get; set; } = "";
        public string ZipCode { get; set; } = "";
    }

    public interface ILogger
    {
        void Log(string message);

        // Default interface method (C# 8.0)
        void LogWithTimestamp(string message)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
        }
    }

    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"LOG: {message}");
        }
    }
}

