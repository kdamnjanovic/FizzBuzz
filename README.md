# FizzBuzz

FizzBuzz is a C# console application that reads text and replaces words based on their position. It numbers words starting at 1 and continues counting across line breaks.

## Rules

- Every third word becomes `Fizz`.
- Every fifth word becomes `Buzz`.
- When both rules apply, at positions 15, 30, and so on, the word becomes `FizzBuzz`.

The app displays the transformed text and a total count. Each exact, case-sensitive `Fizz`, `Buzz`, or `FizzBuzz` word in the output adds one to the count. This includes any original word that survives unchanged and exactly matches one of these labels.

Input must be non-null and contain 7 to 100 UTF-16 code units, including spaces, punctuation, and line breaks. Words consist of letters or decimal digits. An apostrophe inside a word is part of that word, so `It's` takes one position in the sample. Other punctuation and whitespace are preserved and skipped when numbering words.

The detector scans the input from left to right and uses the remainder operator to check each word's position. Runtime and output space grow linearly with input length.

## Run in Visual Studio

1. Open `FizzBuzz.sln` in Visual Studio 2026 with the .NET 10 SDK installed.
2. Click **Test** in the top menu, then click **Run All Tests**. Review the results in **Test Explorer**.
3. In **Solution Explorer**, right-click the **FizzBuzz** project and select **Set as Startup Project**. Then click **Debug** in the top menu and select **Start Without Debugging**.
4. Enter or paste any text within the 7–100 character limit and submit an empty line. For a quick check, use the sample below and compare its output with the expected result.

## Run from a terminal

From the folder containing `FizzBuzz.sln`, run:

```powershell
dotnet test FizzBuzz.sln
dotnet run --project FizzBuzz/FizzBuzz.csproj
```

The application uses only the .NET runtime. The tests reference MSTest and the Visual Studio test SDK through NuGet. On Windows, an installation with the matching Visual Studio offline packages can restore and test with:

```powershell
dotnet restore FizzBuzz.sln --source 'C:\Program Files (x86)\Microsoft SDKs\NuGetPackages'
dotnet test FizzBuzz.sln --no-restore
```

Interactive mode uses an empty line to submit text and joins the entered lines with a single line feed. Redirected standard input reads through end of file and preserves blank lines and trailing line endings. They count toward the length limit. The sample is exactly 100 characters with three line feeds and no final newline. Invalid console input prints an error and exits with code 1.

## Sample

Input

```text
Mary had a little lamb
Little lamb, little lamb
Mary had a little lamb
It's fleece was white as snow
```

Expected console output

```text
Mary had Fizz little Buzz
Fizz lamb, little Fizz
Buzz had Fizz little lamb
FizzBuzz fleece was Fizz as Buzz
Count: 9
```

## Test coverage

The MSTest suite covers the assignment sample, shared positions, digits and Unicode letters, multiline whitespace, punctuation, apostrophes, exact output matches, input with no words, both length boundaries, invalid lengths, and null input.
