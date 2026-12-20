using Calculator;

namespace TestCalculator
{
    [TestClass]
    public sealed class CalculatorTests
    {
        private Calculators calculator = new Calculators();

        [TestMethod]
        public void Add_TwoNumbers_ReturnsSum()
        {
            double result = calculator.Add(5, 3);
            Assert.AreEqual(8, result); // совпадение проверка
        }

        [TestMethod]
        public void Subtract_TwoNumbers_ReturnsDifference()
        {
            double result = calculator.Subtract(10, 4);
            Assert.AreEqual(6, result);
        }

        [TestMethod]
        public void Multiply_TwoNumbers_ReturnsProduct()
        {
            double result = calculator.Multiply(5, 3);
            Assert.AreEqual(15, result);
        }

        [TestMethod]
        public void Divide_TwoNumbers_ReturnsResult()
        {
            double result = calculator.Divide(10, 2);
            Assert.AreEqual(5, result);
        }

        [TestMethod]
        public void Divide_ByZero_ThrowsException()
        {
            Assert.ThrowsException<ArgumentException>(() => calculator.Divide(10, 0));
        }
    }
}
