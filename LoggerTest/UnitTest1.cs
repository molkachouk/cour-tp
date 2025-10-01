using ProductionLogger;

namespace LoggerTest
{
    public class Tests
    {
        Calculatrice _calculatrice;

         [SetUp]
        public void Setup()
        {
            _calculatrice = new Calculatrice();

        }

        /// <summary>
        /// ///////////////////////
        /// </summary>
        [Test]
        public void Add_ShouldReturnCorrectSum()
        {
            var result = _calculatrice.Add(500, 300);
            Assert.That(result, Is.EqualTo(800));
        }

        [Test]
        public void Add_NegativeNumber_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _calculatrice.Add(-1, 5));
        }

        [Test]
        public void Add_ExceedsLimit_ThrowsOverflowException()
        {
            Assert.Throws<OverflowException>(() => _calculatrice.Add(700, 400)); // 700 + 400 = 1100 > 1000
        }
        /// <summary>
        /// //////////////////////////
        /// </summary>
        [Test]
        public void Subtract_7Moins2_Returns5()
        {
            var result = _calculatrice.Subtract(7, 2);
            Assert.That(result, Is.EqualTo(5));
        }
      

        [Test]
        public void Subtract_NegativeResult_ThrowsInvalidOperationException()
        {
            Assert.Throws<InvalidOperationException>(() => _calculatrice.Subtract(3, 5)); // 3 - 5 = -2
        }

        [Test]
        public void Subtract_ExceedsLimit_ThrowsOverflowException()
        {
            Assert.Throws<OverflowException>(() => _calculatrice.Subtract(1000, 400)); // 1000 - 400 = 600 > 500
        }
        /// <summary>
        /// //
        /// </summary>

        [Test]
        public void Multiply_3Fois4_Returns12()
        {
            var result = _calculatrice.Multiply(3, 4);
            Assert.That(result, Is.EqualTo(12));
        }

        [Test]
        public void Divide_10DividedBy2_Returns5()
        {
            var result = _calculatrice.Divide(10, 2);
            Assert.That(result, Is.EqualTo(5));
        }

        [Test]
        public void Divide_DivideByZero_ThrowsException()
        {
            Assert.Throws<DivideByZeroException>(() => _calculatrice.Divide(10, 0));
        }
    }
}