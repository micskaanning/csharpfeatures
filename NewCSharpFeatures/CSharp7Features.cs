namespace NewCSharpFeatures
{
    /// <summary>
    /// Demonstrates C# 7.0 features
    /// </summary>
    public class CSharp7Features
    {
        public static void DemonstrateCSharp7Features()
        {
            // Tuples
            var personData = GetPersonData();
            personData.Age = 5;
            personData.BirthDate =  DateTime.Now;
            personData.Name = "Bobby";
            Console.WriteLine(personData.Age);

            (string name, int age, DateTime birthDate) = GetPersonData();
            // (var name, var age, var birthDate) = GetPersonData();

            var personData2 = GetPersonData2();
            // personData2.Item1 ???
            // personData2.Item2 ???
            // personData2.Item3 ???
        }

        private static (string Name, int Age, DateTime BirthDate) GetPersonData()
        {
            return ("Bobby", 100, DateTime.Now.AddYears(-100));
        }

        private static (string, int, DateTime) GetPersonData2()
        {
            return ("Bobby", 100, DateTime.Now.AddYears(-100));
        }
    }
}

