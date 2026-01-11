namespace Question1_2019BritishInformaticOlympiad
{
    using System.Numerics;

    public static class Program
    {
        static void Main(string[] args)
        {
            //BigInteger input = BigInteger.Parse(Console.ReadLine());
            string stringInput = Console.ReadLine();
            Console.WriteLine(NextPalindrome(stringInput));
        }

        public static char[] NextPalindrome(string stringInput)
        {
            char[] nextPalindrome = new char[stringInput.Length];

            for (int i = 0; i < stringInput.Length / 2; i++)
            {
                nextPalindrome[i] = stringInput[i];
                nextPalindrome[stringInput.Length - 1 - i] = stringInput[i];
            }

            if (stringInput.Length % 2 != 0)
            {
                nextPalindrome[stringInput.Length / 2] = stringInput[stringInput.Length / 2];

                while (nextPalindrome[stringInput.Length / 2 + 1] <= stringInput[stringInput.Length / 2 + 1])
                {
                    int i = stringInput.Length / 2 + 1;
                    while (nextPalindrome[i] == '9')
                    {
                        nextPalindrome[i] = '0';
                        if (i < stringInput.Length - 1)
                        {
                            i++;
                        }
                        else
                        {
                            char[] newPalindrome = new char[stringInput.Length + 1];
                            for (int a = 1; a < newPalindrome.Length - 1; a++)
                            {
                                newPalindrome[a] = '0';
                            }

                            newPalindrome[0] = '1';
                            newPalindrome[newPalindrome.Length - 1] = '1';
                            return newPalindrome;
                        }
                    }
                    nextPalindrome[i]++;
                }
                return nextPalindrome;

            }
            else
            {
                while (nextPalindrome[stringInput.Length / 2] <= stringInput[stringInput.Length / 2])
                {
                    int j = stringInput.Length / 2;
                    while (nextPalindrome[j] == '9')
                    {
                        nextPalindrome[j] = '0';
                        if (j < stringInput.Length - 1)
                        {
                            j++;
                        }
                        else
                        {
                            char[] newPalindrome = new char[stringInput.Length + 1];
                            for (int a = 1; a < newPalindrome.Length - 1; a++)
                            {
                                newPalindrome[a] = '0';
                            }

                            newPalindrome[0] = '1';
                            newPalindrome[newPalindrome.Length - 1] = '1';
                            return newPalindrome;
                        }
                    }
                    nextPalindrome[stringInput.Length / 2 - 1]++;
                    nextPalindrome[stringInput.Length / 2]++;
                }
                return nextPalindrome;
            }

        }
    }
}
