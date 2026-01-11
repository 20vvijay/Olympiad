using Question1_2019BritishInformaticOlympiad;

namespace Olympiad.Tests
{
    public class NextPalindromeTests
    {
        [Theory]
        [InlineData(new object[] { "101", "111" })]
        [InlineData(new object[] { "121", "131" })]
        [InlineData(new object[] { "99", "101" })]
        [InlineData(new object[] { "9", "11" })]
        [InlineData(new object[] { "8", "9" })]
        [InlineData(new object[] { "11", "22" })]
        public void Test_NextPalindrome(string palindrome,string nextPalindrome)
        {
            //arrange & act
            var next = new string(Program.NextPalindrome(palindrome));
            //assert
            Assert.Equal(nextPalindrome, next);
        }
    }
}
