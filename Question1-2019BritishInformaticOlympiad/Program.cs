namespace Question1_2019BritishInformaticOlympiad
{
    using System.Numerics;

    public static class Program
    {
        static void Main(string[] args)
        {
            //BigInteger input = BigInteger.Parse(Console.ReadLine());
            // Get String Input
            // Store the first part of the string in an array
            // Create a palindrome with it in another array
            // If it is an even number, it is just the first half of the string repeated backwards
            // If it is an odd number, it is similarly the first half, not including the middle number
            // repeated backwards, and then the middle number is kept the same
            // Check if this number is larger than the inputted value
            // If not:
                // If all values are 9s, convert to BigInteger and add 2 to create a new palindrome
                // If the Length is even, increment the two middle integers
                // However, if these are 9s, go to the next integers along on both sides, and incrememnt these and so on
                // If the Length is odd, increment the middle integer
                // If not, move to the 2 integers on either side and so forth

            // instead keep as a half string
            // and convert to int and add one

            string stringInput = Console.ReadLine();
            Console.WriteLine(NextPalindrome(stringInput));
        }

        public static char[] NextPalindrome(string stringInput)
        {
            char[] nextPalindrome = stringInput.ToCharArray();


            return nextPalindrome;
        }

        private static string GetMiddle(char[] nextPalindrome)
        {
            throw new NotImplementedException();
        }
    }
}
