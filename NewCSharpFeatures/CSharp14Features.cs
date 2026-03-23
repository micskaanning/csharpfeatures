using System.Numerics;

namespace NewCSharpFeatures
{
    /// <summary>
    /// Demonstrates C# 14.0 features
    /// </summary>
    public class CSharp14Features
    {
        public static void DemonstrateCSharp14Features()
        {
            DemonstrateFieldKeyword();  // ✔

            DemonstrateExtensions(); // ✔

            DemonstrateNullConditionalAssignment(); // ✔
        }

        private static void DemonstrateFieldKeyword()
        {
            // C# 14.0 introduces the 'field' keyword, which allows you to refer to the backing field of an auto-implemented property.
            // This is useful for scenarios where you want to perform additional logic in the getter or setter of a property while still using auto-implemented properties.

            var example = new ExampleClass()
            {
                RequiredProperty = "Hello"
            };
            example.MyProperty = 10;
            Console.WriteLine(example.MyProperty);
            Console.WriteLine(example.RequiredProperty);
        }

        private static void DemonstrateExtensions()
        {
            // C# 14.0 is expected to introduce extension everything, which allows you to define extension methods for any type, including built-in types and even primitive types.
            // This means you can add new methods to existing types without modifying their source code.

            // Example of an extension method for the int type:
            Console.WriteLine(5.IsEven); // Output: True
            Console.WriteLine(int.Square(5)); // Output: 25
        }

        private static void DemonstrateNullConditionalAssignment()
        {
            ExampleClass? exampleClass = null;

            exampleClass?.MyProperty = 10;
            // same as
            // if (exampleClass != null)
            // {
            //     exampleClass.MyProperty = 10;
            // }
        }
    }


    public class ExampleClass
    {
        public int MyProperty
        {
            get => field / 10; // Using 'field' to refer to the backing field of the auto-implemented property.
            set
            {
                if (value / 10 > 100)
                    throw new ArgumentOutOfRangeException(nameof(value), "Value must be less than or equal to 1000");

                field = value; // Using 'field' to set the value of the backing field.
            }
        }

        public required string RequiredProperty
        {
            get;
            init
            {
                if (value.Length > 10)
                    throw new ArgumentOutOfRangeException(nameof(value), "Value must be less than or equal to 10");
                field = value;
            }
        }
    }

    public static class NewExtensions
    {
        extension(int source)
        {
            public bool IsEven => source % 2 == 0;
            public static int Square(int s) => s * s;
            public int Divide(int s) => source / s;
        }

        extension<T>(INumber<T> t) where T : INumber<T>?
        {
            public static T Z => T.Zero;
        }
    }
}