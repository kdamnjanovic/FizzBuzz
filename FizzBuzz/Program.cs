using System;
using System.Text;

namespace FizzBuzz {
  internal static class Program {
    // Runs the console app.
    private static int Main() {
      string input = Console.IsInputRedirected ? Console.In.ReadToEnd() : ReadInteractiveInput();
      var detector = new FizzBuzzDetector();

      try {
        FizzBuzzResult result = detector.GetOverlappings(input);
        Console.WriteLine(result.Output);
        Console.WriteLine($"Count: {result.Count}");
        return 0;
      } catch (ArgumentOutOfRangeException exception) {
        Console.Error.WriteLine(exception.Message);
        return 1;
      }
    }

    // Reads lines until a blank line or the end of input.
    private static string ReadInteractiveInput() {
      Console.WriteLine("Enter or paste text, then submit an empty line to run FizzBuzz.");
      var input = new StringBuilder();
      string? line = Console.ReadLine();
      while (!string.IsNullOrEmpty(line)) {
        if (input.Length > 0) {
          input.Append('\n');
        }
        input.Append(line);
        line = Console.ReadLine();
      }

      return input.ToString();
    }
  }
}
