using System;
using System.Text;

namespace Akvelon.FizzBuzz{
    public class FizzBuzzDetector
    {
        private const int MinInputLength = 7;
        private const int MaxInputLength = 100;

        public FizzBuzzResult getOverlappings(string input)
        {
 
             if(input is null)
             {
                throw new ArgumentNullException(nameof(input), " Input string cannot be null.");
             }
             if(input.Length < MinInputLength || input.Length > MaxInputLength )
             {
                 throw new ArgumentOutOfRangeException(nameof(input), $"Input length must be between {MinInputLength} and {MaxInputLength}.");
             }

             var output = new StringBuilder(input.Length);
             int wordIndex = 0;
             int coincidenceCount = 0;
             int i = 0;

             while (i < input.Length )
             { 
                if (IsAlphaNumeric(input[i]))
             {
                int wordStart = i;
                while (i< input.Length &&IsAlphaNumeric(input[i]))
                {
                    i++;
                }
                wordIndex++;
                bool isMultipleofThree= (wordIndex % 3)==0;
                bool isMultipleofFive= (wordIndex % 5)==0;

                if(isMultipleofThree && isMultipleofFive)
                {
                    output.Append("FizzBuzz");
                    coincidenceCount++;
                }
                else if (isMultipleofFive)
                {
                    output.Append("Buzz");
                    coincidenceCount++;
                }
                else if (isMultipleofThree)
                {
                    output.Append("Fizz");
                    coincidenceCount++;
                }
                else{
                    output.Append(input.Substring(wordStart, i- wordStart));
                    
                }

             }
             else
             {
                 output.Append(input[i]);
                 i++;
             }
             }

             return new FizzBuzzResult(output.ToString(), coincidenceCount);
        }

        private static bool IsAlphaNumeric(char ch)
        {
            return (ch >= 'a' && ch <= 'z') ||
            (ch >= 'A' && ch <= 'Z') ||
            (ch >= '0' && ch <= '9');
        }

    }
    }
