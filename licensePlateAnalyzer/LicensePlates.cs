using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace licensePlateAnalyzer
{
    internal class LicensePlates
    {
        public LicensePlates(string inputText)
        {
            this.inputText = inputText;
        }

        public string inputText { get; set; }

        public int validCharacters
        {
            get
            {
                int validCharacters = 0;

                foreach (char c in inputText)
                {
                    if (char.IsUpper(c) && char.IsLetter(c) || char.IsDigit(c) || c == '-')
                    {
                        validCharacters++;
                    }
                }
                return validCharacters;
            }
        }

        public int totalCharacters
        {
            get
            {
                return inputText.Length;
            }
        }

        public int charactersDifference
        {
            get{
                return totalCharacters - validCharacters;
            }
        }
    }
}
