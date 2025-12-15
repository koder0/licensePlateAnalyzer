using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace licensePlateAnalyzer
{
    internal class Tasks
    {
        List<LicensePlates> dataList = new List<LicensePlates>();
        public void ReadInput()
        {
            bool noError = true;
            bool plateGood = false;
            while (noError)
            {
                Console.Write("Enter the text: ");
                string licensePlate = Console.ReadLine();
                if (licensePlate.Contains('-')){
                    foreach (var item in licensePlate)
                    {
                        if(char.IsLetter(item) || char.IsDigit(item))
                        {
                            plateGood = true;
                        }
                    }
                    if (plateGood) {
                        LicensePlates plate = new LicensePlates(licensePlate);
                        dataList.Add(plate);
                        noError = false;
                        break;
                    }
                    
                }
               

            }

        }
        public void PrintResults()
        {
            foreach (var item in dataList)
            {
                int difference = item.charactersDifference;

                Console.WriteLine($"Total characters: {item.totalCharacters}");
                Console.WriteLine($"Valid characters (uppercase letters, numbers, hyphens): {item.validCharacters}");

                if (difference > 0)
                {
                    Console.WriteLine($"ERROR: {difference} invalid characters detected!");
                }

                double percentage = (item.validCharacters / (double)item.totalCharacters) * 100;
                Console.WriteLine($"Valid character percentage: {percentage:F2}%");
            }
            
        }
    }
}
