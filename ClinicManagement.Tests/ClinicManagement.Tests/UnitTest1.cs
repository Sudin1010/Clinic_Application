using ClinicManagement;
using Xunit;

namespace ClinicManagement.Tests
{
    public class Calculator
    {
        public int Sum(int a, int b) => a + b;
        public int Subtract(int a, int b) => a - b;
        public int Multiply(int a, int b) => a * b;
    }


    public class CalculatorTests
    {
        [Theory]
        [InlineData(2, 3, 5)]
        [InlineData(0, 5, 5)]
        [InlineData(-1, 1, 0)]
        public void Sum_ReturnsExpectedValue(int a, int b, int expected)
        {
            var calculator = new Calculator();
            var result = calculator.Sum(a, b);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(5, 3, 2)]
        [InlineData(3, 5, -2)]
        public void Subtract_ReturnsExpectedValue(int a, int b, int expected)
        {
            var calculator = new Calculator();
            var result = calculator.Subtract(a, b);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(4, 3, 12)]
        [InlineData(0, 5, 0)]
        public void Multiply_ReturnsExpectedValue(int a, int b, int expected)
        {
            var calculator = new Calculator();
            var result = calculator.Multiply(a, b);
            Assert.Equal(expected, result);
        }
    }
}
