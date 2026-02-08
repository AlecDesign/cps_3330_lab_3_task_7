using Xunit;
using Unit3Lab3Task5Library;

namespace Task6UnitTests
{
    public class MultiplicationOperationsTests
    {
        [Fact]
        public void MultiplyTwoNumbers()
        {
            // arrange
            var mult = new MultiplicationOperations();

            // act
            double result = mult.Multiply(10, 10);

            // assert
            Assert.Equal(100, result);
        }

        [Fact]
        public void MultiplyThreeNumbers()
        {
            // arrange
            var mult = new MultiplicationOperations();

            // act
            double result = mult.Multiply(2, 3, 4);

            // assert
            Assert.Equal(10, result);
        }
    }
}
