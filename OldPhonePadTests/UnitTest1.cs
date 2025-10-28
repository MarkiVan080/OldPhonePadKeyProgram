using Xunit;
using IronSoftwareChallenge; 
namespace OldPhonePadTests
{
    public class OldPhonePadTests
    {
        [Fact]
        public void Test_Simple()
        {
            Assert.Equal("E", OldPhone.OldPhonePad("33#"));// Test simple input
        }

        [Fact]
        public void Test_Backspace()
        {
            Assert.Equal("B", OldPhone.OldPhonePad("227*#"));// Test input with backspace
        }

        [Fact]
        public void Test_Word()
        {
            Assert.Equal("HELLO", OldPhone.OldPhonePad("4433555 555666#"));// Test input forming a word
        }

        [Fact]
        public void Test_TURING()
        {
            Assert.Equal("TURING", OldPhone.OldPhonePad("8 88777444666*664#"));// Test input forming the word TURING with backspace
        }

        [Fact]
        public void Test_Empty()
        {
            Assert.Equal("", OldPhone.OldPhonePad("#"));// Test empty input
        }
    }
}
