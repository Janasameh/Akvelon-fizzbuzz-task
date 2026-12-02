using System;
using Akvelon.FizzBuzz;
using Xunit;


namespace Akvelon.FizzBuzz.Tests
{
    public class FizzBuzzDetectorTests
    {
    private readonly FizzBuzzDetector _detector = new();

    [Fact]
    public void ExamplePoem_ReplacesWordsAndCountsMatches()
    {
        var input =
        "Mary had a little lamb\n"+
        "Little lamb, little lamb\n" +
        "Mary had a little lamb\n" +
        "It's fleece was white as snow\n" ;

        var expected = 
         "Mary had Fizz little Buzz\n" +
         "Fizz lamb, little Fizz\n" +
         "Buzz had Fizz little lamb\n" +
         "FizzBuzz fleece was Fizz as Buzz\n" ;

     var result = _detector.getOverlappings(input);

     Assert.Equal(expected, result.OutputString);
     Assert.Equal(9, result.Count);
    }

[Theory]
[InlineData("")]
[InlineData("abc de")]
[InlineData("123456")]
public void ShortInput_throwsArgumentOutOfRangeException(string input)
{
    Assert.Throws<ArgumentOutOfRangeException>(() => _detector.getOverlappings(input));
}
[Fact]
public void TooLongInput_throwsArgumentOutOfRangeException()
{
    var input= new string('a', 101);
    Assert.Throws<ArgumentOutOfRangeException>(() => _detector.getOverlappings(input));
}

[Fact]
public void BoundryLengths_WorkAtSevenAndOneHundred()
{
var minResult= _detector.getOverlappings(" a b c d");
Assert.Equal (" a b Fizz d", minResult.OutputString);
Assert.Equal(1, minResult.Count);

var maxInput = new string('x', 100);
var maxResult= _detector.getOverlappings(maxInput);
Assert.Equal( maxInput, maxResult.OutputString);
Assert.Equal(0, maxResult.Count);

    }

[Fact]
public void PunctuationAndSymbols_AreIgnoredWhenCountingWords()
{
    var input = "blah!, blah!, blah&&, blah# blah$  blah~~~~  blah, blah** blah";
    var expected = "blah!, blah!, Fizz&&, blah# Buzz$  Fizz~~~~  blah, blah** Fizz";
    var result = _detector.getOverlappings(input);
    Assert.Equal(expected, result.OutputString);
    Assert.Equal(3, result.Count);

}


    [Fact]
    public void FewerThanThreeWords_LeavesStringUnchanged()
    {
        var result = _detector.getOverlappings("Hello, world");
        Assert.Equal("Hello, world", result.OutputString);
        Assert.Equal(0, result.Count);
    }
    }
}
