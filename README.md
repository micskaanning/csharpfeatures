# C# Features Demonstration (Versions 8-14)

This project demonstrates the new features introduced in C# versions 8 through 14.

## Project Structure

The project contains separate files for each C# version:

- **CSharp8Features.cs** - C# 8.0 Features
- **CSharp9Features.cs** - C# 9.0 Features
- **CSharp10Features.cs** - C# 10.0 Features
- **CSharp11Features.cs** - C# 11.0 Features
- **CSharp12Features.cs** - C# 12.0 Features
- **CSharp13Features.cs** - C# 13.0 Features
- **CSharp14Features.cs** - C# 14.0 Features

## C# 8.0 Features

- **Switch Expressions** - More concise pattern matching syntax
- **Property Patterns** - Match on object properties
- **Tuple Patterns** - Pattern matching with tuples
- **Positional Patterns** - Deconstruct objects for matching
- **Using Declarations** - Simplified resource management
- **Static Local Functions** - Performance optimization for local functions
- **Indices and Ranges** - Array slicing with `^` and `..`
- **Null-coalescing Assignment** (`??=`) - Assign only if null
- **Asynchronous Streams** - `IAsyncEnumerable<T>` and `await foreach`
- **Default Interface Methods** - Add implementations to interfaces
- **Nullable Reference Types** - Detect potential null reference errors

## C# 9.0 Features

- **Records** - Immutable reference types with value semantics
- **Init-only Setters** - Properties settable only during initialization
- **Top-level Statements** - Simplified program entry point
- **Pattern Matching Enhancements** - Relational, logical, and type patterns
- **Target-typed New Expressions** - Infer type from context
- **Covariant Return Types** - Override methods with more specific return types
- **Lambda Discard Parameters** - Use `_` for unused parameters
- **Native-sized Integers** - `nint` and `nuint` types

## C# 10.0 Features

- **Record Structs** - Value-type records
- **Global Using Directives** - Project-wide using statements
- **File-scoped Namespaces** - Reduce indentation
- **Extended Property Patterns** - Access nested properties directly
- **Lambda Improvements** - Natural types and explicit return types
- **Constant Interpolated Strings** - Compile-time string interpolation
- **Improved Definite Assignment** - Smarter null tracking
- **CallerArgumentExpression** - Capture calling expression as string

## C# 11.0 Features

- **Raw String Literals** - Multi-line strings with `"""`
- **Generic Math Support** - `INumber<T>` interface
- **List Patterns** - Pattern match on arrays and lists
- **File-local Types** - Types visible only in current file
- **Required Members** - Force initialization of properties
- **Auto-default Structs** - Automatic field initialization
- **Span Pattern Matching** - Match `Span<char>` on strings
- **Extended nameof Scope** - Access parameter names in attributes
- **Numeric IntPtr** - Arithmetic operations on `nint`/`nuint`
- **UTF-8 String Literals** - `"text"u8` syntax

## C# 12.0 Features

- **Primary Constructors** - Constructor parameters as class members
- **Collection Expressions** - Unified syntax `[1, 2, 3]`
- **Spread Operator** - `[..first, ..second]` for collections
- **Optional Lambda Parameters** - Default values in lambda expressions
- **ref readonly Parameters** - Pass by reference without copying or modifying
- **Alias Any Type** - Using aliases for tuples, arrays, etc.

## C# 13.0 Features

- **params Collections** - Use params with various collection types
- **New Lock Type** - `System.Threading.Lock` for better performance
- **Escape Sequence `\e`** - ESC character for ANSI codes
- **Implicit Indexer Access** - Initialize objects with indexers
- **Partial Properties** - Split property declarations

## C# 14.0 Features (Preview)

- **Enhanced Pattern Matching** - More sophisticated patterns
- **Extension Improvements** - Better extension member support
- **Discriminated Unions** (Proposed) - Native union type support
- **First-class Spans** - Enhanced Span<T> capabilities

## Running the Project

```bash
dotnet run
```

## Requirements

- .NET 10.0 SDK or later
- C# 14.0 language features enabled

## Notes

- Some C# 14 features are still in preview/proposal stage
- The project has nullable reference types enabled
- Some features require specific runtime versions to work

## Learning Resources

- [Microsoft C# Documentation](https://docs.microsoft.com/en-us/dotnet/csharp/)
- [What's new in C# 8.0](https://docs.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-8)
- [What's new in C# 9.0](https://docs.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-9)
- [What's new in C# 10.0](https://docs.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-10)
- [What's new in C# 11.0](https://docs.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-11)
- [What's new in C# 12.0](https://docs.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-12)
- [What's new in C# 13.0](https://docs.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-13)
- [What's new in C# 14.0](https://docs.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14)

