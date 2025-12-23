using Xunit;
using FizzBuzz;
using FluentAssertions;

namespace FizzBuzz.Tests;

public class FizzBuzzTests
{
    [Theory]
    [InlineData(1, "1")]
    [InlineData(2, "2")]
    [InlineData(4, "4")]
    public void Generate_Should_Return_Number_As_String(int input, string expected)
    {
        FizzBuzzService.Generate(input).Should().Be(expected);
    }

    [Theory]
    [InlineData(3, "Fizz")]
    [InlineData(6, "Fizz")]
    [InlineData(9, "Fizz")]
    public void Generate_Should_Return_Fizz_For_Multiples_Of_Three(int input, string expected)
    {
        FizzBuzzService.Generate(input).Should().Be(expected);
    }

    [Theory]
    [InlineData(5, "Buzz")]
    [InlineData(10, "Buzz")]
    [InlineData(20, "Buzz")]
    public void Generate_Should_Return_Buzz_For_Multiples_Of_Five(int input, string expected)
    {
        FizzBuzzService.Generate(input).Should().Be(expected);
    }

    [Theory]
    [InlineData(15, "FizzBuzz")]
    [InlineData(30, "FizzBuzz")]
    [InlineData(45, "FizzBuzz")]
    public void Generate_Should_Return_FizzBuzz_For_Multiples_Of_Both_Three_And_Five(int input, string expected)
    {
        FizzBuzzService.Generate(input).Should().Be(expected);
    }
}
