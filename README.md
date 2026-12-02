# Akvelon.FizzBuzz

A small C# library that runs FizzBuzz word replacement over a string and counts how many replacements were made.

## How it works

`FizzBuzzDetector.getOverlappings(string input)` scans the input string and groups contiguous alphanumeric characters (`a-z`, `A-Z`, `0-9`) into words. Spaces, punctuation, and line breaks are left in place.

- Every 3rd word is replaced with `Fizz`
- Every 5th word is replaced with `Buzz`
- Every 15th word is replaced with `FizzBuzz`

It returns a `FizzBuzzResult` containing:
- `OutputString` — the updated string
- `Count` — the number of words replaced

### Input validation

- Throws `ArgumentNullException` if `input` is `null`
- Throws `ArgumentOutOfRangeException` if `input.Length` is less than `7` or greater than `100`

## Project structure

- `Akvelon.FizzBuzz/` — class library (`FizzBuzzDetector`, `FizzBuzzResult`)
- `Akvelon.FizzBuzz.Tests/` — xUnit test project

## Usage

```csharp
using Akvelon.FizzBuzz;

var detector = new FizzBuzzDetector();
FizzBuzzResult result = detector.getOverlappings("one two three four five six");

// result.OutputString -> "one two Fizz four Buzz Fizz"
// result.Count -> 3
```

## Running tests

From the repository root:

```bash
dotnet test
```
