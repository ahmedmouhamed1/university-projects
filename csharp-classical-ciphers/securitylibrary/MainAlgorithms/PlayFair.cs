using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityLibrary
{
    public class PlayFair : ICryptographic_Technique<string, string>
    {
        public string Decrypt(string cipherText, string key)
        {
            


            throw new NotImplementedException();

        }

        char[,] matrix = new char[5,5];
        public string Encrypt(string plainText, string key)
        {
            int n = 0;
            string alphabet = "abcdefghiklmnopqrstuvwxyz";
            string aralphabet = "";
            plainText = plainText.ToLower() ;
            key = key.ToLower() ;

            //ignoring 'j' and replace it with 'i'
            key = key.Replace('j', 'i');   
            plainText = plainText.Replace('j','i');

            //remove duplicates 

            string newkey =RemoveDuplicates(key) ;
            aralphabet = newkey + alphabet;
            aralphabet = RemoveDuplicates(aralphabet) ;
            Console.WriteLine(newkey);
            Console.WriteLine(aralphabet);


            //put the array of chars in a matrix[5][5]
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    matrix[i,j] = aralphabet[n];
                    n++;
                    
                }
            }

            //put x between two similer chars in the plaintext
            for (int g = 1; g < plainText.Length; g++)
            {
                if (plainText[g - 1] == plainText[g])
                {
                    plainText = plainText.Substring(0, g - 1) + 'x' + plainText.Substring(g);
                }
            }

            // putting x if the chars of the plaintext odd
            if (plainText.Length %2 ==1)
            {
                plainText = plainText + 'x';
            }

            //solve the problem
            string cipherText="";
            for (int s = 0;s<plainText.Length; s+=2) 
            {
                char a = plainText[s];
                char b = plainText[s+1];
                int[] aCoords = getCharCoords(a);
                int[] bCoords = getCharCoords(b);
                char aEncrypted, bEncrypted;

                
                if (aCoords[0] == bCoords[0])
                { // Same row
                    aEncrypted = matrix[aCoords[0], (aCoords[1] + 1) % 5];
                    bEncrypted = matrix[bCoords[0], (bCoords[1] + 1) % 5];
                }
                else if (aCoords[1] == bCoords[1])
                { // Same column
                    aEncrypted = matrix[(aCoords[0] + 1) % 5, aCoords[1]];
                    bEncrypted = matrix[(bCoords[0] + 1) % 5, bCoords[1]];
                }
                else
                { // Different rows and columns
                    aEncrypted = matrix[aCoords[0], bCoords[1]];
                    bEncrypted = matrix[bCoords[0], aCoords[1]];
                }
                cipherText += aEncrypted;
                cipherText += bEncrypted;

            }
            Console.WriteLine(matrix);
            Console.WriteLine(cipherText);
            return cipherText.ToUpper();

            //throw new NotImplementedException();
        } 


        public string Analyse(string largeCipher)
        {
            throw new NotImplementedException();
        }


        private int[] getCharCoords(char c)
        {
            int[] coords = new int[2];
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (matrix[i, j] == c)
                    {
                        coords[0] = i;
                        coords[1] = j;
                        return coords;
                    }
                }
            }
            return coords;
        }

        public static string RemoveDuplicates(string input)
        {
            
            StringBuilder output = new StringBuilder();

            HashSet<char> seenChars = new HashSet<char>();

            foreach (char c in input)
            {
                if (!seenChars.Contains(c))
                {
                    output.Append(c);
                    seenChars.Add(c);
                }
            }

            return output.ToString();
        }



    }
}
