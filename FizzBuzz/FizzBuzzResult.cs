namespace FizzBuzz {
  // Holds the output text and match count.
  public sealed class FizzBuzzResult {
    public string Output { get; }

    public int Count { get; }

    internal FizzBuzzResult(string output, int count) {
      Output = output;
      Count = count;
    }
  }
}
