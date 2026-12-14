using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime;
using System.IO;

namespace Jeu
{
    internal class Dictionnaire
    {
        List<List<string>> dico;
        public List<List<string>> CreationBibli(int n)
        {
            List < List<string> > bibli=new List<List<string>>();
            if (n==1)
            {

            }
            else
            {

            }
            return bibli;
        }
        public Dictionnaire()
        {
            int n = 0;
            do
            {
                Console.WriteLine("Entré la langue utilisé : EN = 1\tFR = 2");
            }while (n!=1 || n!=2);
            CreationBibli(n);
        }
        public string toString()
        {
            return null;
        }
        public bool RechDicoRecursif(string mot /*, ...*/)
        {
            return false;
        }
    }
}
