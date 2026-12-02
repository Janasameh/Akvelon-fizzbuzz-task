namespace Akvelon.FizzBuzz{

    public sealed class FizzBuzzResult
    {
        public FizzBuzzResult(string outputString, int count)
        {
            OutputString= outputString;
            Count= count;
        }

        public string OutputString { get; }
        public int Count { get; }
    }
}