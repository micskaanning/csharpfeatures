namespace NewCSharpFeatures
{
    /// <summary>
    /// Demonstrates C# 13.0 features
    /// </summary>
    public class CSharp13Features
    {
        public static void DemonstrateCSharp13Features()
        {
            Console.WriteLine("\n=== C# 13.0 Features Demo ===\n");

            // 1. Params collections
            DemonstrateParamsCollections(); // ✔

            // 2. New lock type and semantics
            DemonstrateNewLockType();

            // 3. New escape sequence \e
            DemonstrateEscapeSequence();

            // 4. Method group natural type improvements
            Console.WriteLine("--- Method Group Natural Type Improvements ---");
            Console.WriteLine("Enhanced type inference for method groups\n");

            // 5. Implicit indexer access in object initializers
            DemonstrateImplicitIndexerAccess();

            // 6. ref and unsafe in iterators and async
            Console.WriteLine("--- ref and unsafe in Iterators/Async ---");
            Console.WriteLine("Allows ref locals in iterator and async methods (with restrictions)\n");
        }

        private static void DemonstrateParamsCollections()
        {
            Console.WriteLine("--- params Collections ---");

            // params with various collection types
            PrintNumbers(1, 2, 3, 4, 5);
            PrintList([10, 20, 30]);
            PrintReadOnly([100, 200, 300]);
            PrintSpan([1000, 2000, 3000]);

            Console.WriteLine();

            // params with arrays (traditional)
            static void PrintNumbers(params int[] numbers)
            {
                Console.WriteLine($"Array params: [{string.Join(", ", numbers)}]");
            }

            // params with List<T>
            static void PrintList(params List<int> numbers)
            {
                Console.WriteLine($"List params: [{string.Join(", ", numbers)}]");
            }

            // params with IEnumerable<T>
            static void PrintReadOnly(params IEnumerable<int> numbers)
            {
                Console.WriteLine($"IEnumerable params: [{string.Join(", ", numbers)}]");
            }

            // params with Span<T>
            static void PrintSpan(params ReadOnlySpan<int> numbers)
            {
                Console.WriteLine($"Span params: [{string.Join(", ", numbers.ToArray())}]");
            }
        }

        private static void DemonstrateNewLockType()
        {
            Console.WriteLine("--- New Lock Type ---");

            var counter = new ThreadSafeCounter();

            // Simulate concurrent access
            var tasks = new List<Task>();
            for (int i = 0; i < 5; i++)
            {
                tasks.Add(Task.Run(() =>
                {
                    for (int j = 0; j < 10; j++)
                    {
                        counter.Increment();
                    }
                }));
            }

            Task.WaitAll(tasks.ToArray());
            Console.WriteLine($"Final count: {counter.GetCount()}");
            Console.WriteLine("Uses System.Threading.Lock for better performance\n");
        }

        private static void DemonstrateEscapeSequence()
        {
            Console.WriteLine("--- New Escape Sequence \\e ---");

            // \e is equivalent to \u001b (ESC character)
            string escapeChar = "\e";
            Console.WriteLine($"Escape character code: {(int)escapeChar[0]}");

            // Useful for ANSI escape codes
            string redText = "\e[31mThis text is red\e[0m";
            Console.WriteLine(redText);

            string greenText = "\e[32mThis text is green\e[0m";
            Console.WriteLine(greenText);

            string blueText = "\e[34mThis text is blue\e[0m";
            Console.WriteLine(blueText);

            Console.WriteLine();
        }

        private static void DemonstrateImplicitIndexerAccess()
        {
            Console.WriteLine("--- Implicit Indexer Access in Object Initializers ---");

            // Initialize with indexer access
            var grid = new Grid
            {
                [0, 0] = 1,
                [0, 1] = 2,
                [1, 0] = 3,
                [1, 1] = 4
            };

            Console.WriteLine("Grid initialized using indexer:");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write($"{grid[i, j]} ");
                }
                Console.WriteLine();
            }

            // Works with dictionaries too
            var lookup = new Dictionary<string, int>
            {
                ["one"] = 1,
                ["two"] = 2,
                ["three"] = 3
            };

            Console.WriteLine($"\nDictionary: {string.Join(", ", lookup.Select(kvp => $"{kvp.Key}={kvp.Value}"))}\n");
        }
    }

    // Supporting types for C# 13 features

    public class ThreadSafeCounter
    {
        private readonly Lock _lock = new();
        private int _count;

        public void Increment()
        {
            lock (_lock)
            {
                _count++;
            }
        }

        public int GetCount()
        {
            lock (_lock)
            {
                return _count;
            }
        }
    }

    public class Grid
    {
        private readonly int[,] _data = new int[10, 10];

        public int this[int row, int col]
        {
            get => _data[row, col];
            set => _data[row, col] = value;
        }
    }
}


