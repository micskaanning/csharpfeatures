// See https://aka.ms/new-console-template for more information

using NewCSharpFeatures;

Console.WriteLine("=".PadRight(60, '='));
Console.WriteLine("  C# Features Demonstration - Versions 8 through 14");
Console.WriteLine("=".PadRight(60, '='));

_ = int.TryParse(args.FirstOrDefault() ?? "0", out var number);

// C# 8.0 Features (includes Nullable Reference Types)
if (number == 8 || number == 0)
    CSharp8Features.DemonstrateCSharp8Features();

// C# 9.0 Features
if (number == 9 || number == 0)
    CSharp9Features.DemonstrateCSharp9Features();

// C# 10.0 Features
if (number == 10 || number == 0)
    CSharp10Features.DemonstrateCSharp10Features();

// C# 11.0 Features
if (number == 11 || number == 0)
    CSharp11Features.DemonstrateCSharp11Features();

// C# 12.0 Features
if (number == 12 || number == 0)
    CSharp12Features.DemonstrateCSharp12Features();

// C# 13.0 Features
if (number == 13 || number == 0)
    CSharp13Features.DemonstrateCSharp13Features();

// C# 14.0 Features (Preview)
if (number == 14 || number == 0)
    CSharp14Features.DemonstrateCSharp14Features();

Console.WriteLine("\n" + "=".PadRight(60, '='));
Console.WriteLine("  Demonstration Complete!");
Console.WriteLine("=".PadRight(60, '='));