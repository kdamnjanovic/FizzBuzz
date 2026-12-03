using System;
using System.Text;

namespace FizzBuzz {
  // Replaces every third and fifth word.
  public sealed class FizzBuzzDetector {
    private const int _minimumLength = 7;
    private const int _maximumLength = 100;
    private const int _fizzInterval = 3;
    private const int _buzzInterval = 5;
    private const string _fizz = "Fizz";
    private const string _buzz = "Buzz";
    private const string _fizzBuzz = _fizz + _buzz;

    // Returns the new text and counts Fizz, Buzz, and FizzBuzz words in it.
    public FizzBuzzResult GetOverlappings(string input) {
      if (input is null) {
        throw new ArgumentNullException(nameof(input));
      }
      if (input.Length < _minimumLength || input.Length > _maximumLength) {
        throw new ArgumentOutOfRangeException(
            nameof(input), input.Length,
            $"Input must contain between {_minimumLength} and {_maximumLength} characters.");
      }

      var output = new StringBuilder(input.Length);
      int wordPosition = 0;
      int count = 0;
      int index = 0;

      while (index < input.Length) {
        int firstCharacterWidth = GetAlphanumericWidth(input, index);
        if (firstCharacterWidth == 0) {
          output.Append(input[index]);
          index++;
          continue;
        }

        int start = index;
        index = FindWordEnd(input, index + firstCharacterWidth);
        wordPosition++;

        bool isFizz = wordPosition % _fizzInterval == 0;
        bool isBuzz = wordPosition % _buzzInterval == 0;
        if (isFizz && isBuzz) {
          output.Append(_fizzBuzz);
        } else if (isFizz) {
          output.Append(_fizz);
        } else if (isBuzz) {
          output.Append(_buzz);
        } else {
          output.Append(input, start, index - start);
        }

        if (isFizz || isBuzz || IsMatch(input, start, index)) {
          count++;
        }
      }

      return new FizzBuzzResult(output.ToString(), count);
    }

    // Keeps the exact method name requested in the assignment.
    public FizzBuzzResult getOverlappings(string input) => GetOverlappings(input);

    // Keeps apostrophes inside words like "it's".
    private static int FindWordEnd(string input, int index) {
      while (index < input.Length) {
        int width = GetAlphanumericWidth(input, index);
        if (width > 0) {
          index += width;
        } else if ((input[index] == '\'' || input[index] == '\u2019') &&
                   GetAlphanumericWidth(input, index + 1) > 0) {
          index++;
        } else {
          break;
        }
      }

      return index;
    }

    // Returns the number of UTF-16 units in a letter or digit, or zero for other characters.
    private static int GetAlphanumericWidth(string input, int index) {
      if (index < input.Length && Rune.TryGetRuneAt(input, index, out Rune character) &&
          Rune.IsLetterOrDigit(character)) {
        return character.Utf16SequenceLength;
      }

      return 0;
    }

    private static bool IsMatch(string input, int start, int end) {
      return MatchesWord(input, start, end, _fizz) || MatchesWord(input, start, end, _buzz) ||
          MatchesWord(input, start, end, _fizzBuzz);
    }

    private static bool MatchesWord(string input, int start, int end, string label) {
      if (end - start != label.Length) {
        return false;
      }

      for (int index = 0; index < label.Length; index++) {
        if (input[start + index] != label[index]) {
          return false;
        }
      }

      return true;
    }
  }
}
