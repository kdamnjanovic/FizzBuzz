using System;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FizzBuzz.Tests {
  [TestClass]
  public sealed class FizzBuzzDetectorTests {
    private readonly FizzBuzzDetector _detector = new FizzBuzzDetector();

    // Word positions continue across all four lines.
    [TestMethod]
    public void GetOverlappings_TransformsTheAssignmentSample() {
      const string input = "Mary had a little lamb\nLittle lamb, little lamb\n" +
          "Mary had a little lamb\nIt's fleece was white as snow";
      const string expected = "Mary had Fizz little Buzz\nFizz lamb, little Fizz\n" +
          "Buzz had Fizz little lamb\nFizzBuzz fleece was Fizz as Buzz";

      FizzBuzzResult result = _detector.getOverlappings(input);

      Assert.AreEqual(expected, result.Output);
      Assert.AreEqual(9, result.Count);
    }

    // Position 15 satisfies both rules and adds one match.
    [TestMethod]
    public void GetOverlappings_CountsSharedPositionsOnce() {
      const string input = "1 2 3 4 5 6 7 8 9 10 11 12 13 14 15";
      const string expected = "1 2 Fizz 4 Buzz Fizz 7 8 Fizz Buzz 11 Fizz 13 14 FizzBuzz";

      AssertResult(input, expected, 7);
    }

    // The comma, line break, tab, and hyphen stay in place.
    [TestMethod]
    public void GetOverlappings_PreservesSeparatorsAndCountsDigits() {
      const string input = "  A1, 22!!\r\nthird\t(fourth)-5th.  ";
      const string expected = "  A1, 22!!\r\nFizz\t(fourth)-Buzz.  ";

      AssertResult(input, expected, 2);
    }

    // Apostrophes inside contractions count as part of the word.
    [TestMethod]
    public void GetOverlappings_HandlesApostrophes() {
      AssertResult("one two 'isn't' four we’re", "one two 'Fizz' four Buzz", 2);
    }

    // The third word is a letter stored as two UTF-16 units.
    [TestMethod]
    public void GetOverlappings_HandlesUnicodeLettersAndDigits() {
      AssertResult("čaj ٥ 𐐷!", "čaj ٥ Fizz!", 1);
    }

    // An original label counts only if it survives as an exact output word.
    [TestMethod]
    public void GetOverlappings_CountsExactWordsInOutput() {
      AssertResult("Fizz Buzz FizzBuzz fizz buzzword FizzBuzz",
                   "Fizz Buzz Fizz fizz Buzz Fizz", 5);
      AssertResult("FizzBuzz fizz FizzBuzzing", "FizzBuzz fizz Fizz", 2);
      AssertResult("fizz buzzword fizzbuzz FizzBuzzing", "fizz buzzword Fizz FizzBuzzing", 1);
    }

    // Punctuation and whitespace alone can meet the length requirement.
    [TestMethod]
    public void GetOverlappings_ReturnsZeroWhenThereAreNoWords() {
      const string input = "?!  \t\n...";

      AssertResult(input, input, 0);
    }

    // A single word isolates the length check from the replacement rules.
    [DataTestMethod]
    [DataRow(7)]
    [DataRow(100)]
    public void GetOverlappings_AcceptsLengthBoundaries(int length) {
      var input = new string('a', length);

      AssertResult(input, input, 0);
    }

    // Empty text and values just outside either limit have the same error type.
    [DataTestMethod]
    [DataRow(0)]
    [DataRow(6)]
    [DataRow(101)]
    public void GetOverlappings_RejectsInvalidLengths(int length) {
      var input = new string('a', length);

      var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(
          () => _detector.GetOverlappings(input));

      Assert.AreEqual("input", exception.ParamName);
      Assert.AreEqual(length, exception.ActualValue);
    }

    // Null has its own error type, distinct from invalid lengths.
    [TestMethod]
    public void GetOverlappings_RejectsNull() {
      var exception =
          Assert.ThrowsException<ArgumentNullException>(() => _detector.GetOverlappings(null!));

      Assert.AreEqual("input", exception.ParamName);
    }

    private void AssertResult(string input, string expectedOutput, int expectedCount) {
      FizzBuzzResult result = _detector.GetOverlappings(input);

      Assert.AreEqual(expectedOutput, result.Output);
      Assert.AreEqual(expectedCount, result.Count);
    }
  }
}
