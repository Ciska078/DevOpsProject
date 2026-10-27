using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace ATMSystem.Tests
{
    public class UnitTestPinNum
    {
        [Fact]
        public void ValidPin_ReturnTrue()
        {
            //Arrange
            int pin = 1234;
            //Act
            bool result = Program.IsCorrectPin(pin);

            //Assert
            Assert.True(result);
        }

        [Theory]
        [InlineData(5678)]    //Invalid numbers 
        [InlineData(0)]       //Invalid numbers
        [InlineData(123)]     //Too short
        [InlineData(12345)]   //Too long
        [InlineData(-1234)]   //Negative Value
        public void ValidPin_ReturnFalse(int pin)
        {
            // Act
            bool result = Program.IsCorrectPin(pin);

            // Assert
            Assert.False(result);
        }
    }
}
