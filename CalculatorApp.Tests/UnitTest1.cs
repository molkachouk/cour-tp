using CalculatriseSol;

namespace CalculatorApp.Tests
{
    public class CalculatorTests
    {
        private Calculator _calculator;

        [SetUp]
        public void Setup()
        {
            _calculator = new Calculator();//initialise
        }

        [Test]
        public void Add_ShouldReturnCorrectSum()
        {
            var result = _calculator.Add(3, 2);
            Assert.AreEqual(5, result);
        }

        [Test]
        public void Subtract_ShouldReturnCorrectDifference()
        {
            var result = _calculator.Subtract(5, 3);
            Assert.AreEqual(2, result);
        }

        [Test]
        public void Multiply_ShouldReturnCorrectProduct()
        {
            var result = _calculator.Multiply(4, 3);
            Assert.AreEqual(12, result);
        }

        [Test]
        public void Divide_ShouldReturnCorrectQuotient()
        {
            var result = _calculator.Divide(10, 2);
            Assert.AreEqual(5, result);
        }

        [Test]
        public void Divide_ByZero_ShouldThrowException()
        {
            Assert.Throws<DivideByZeroException>(() => _calculator.Divide(5, 0));
        }
    }
}