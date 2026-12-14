using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime;
using System.IO;

namespace Jeu
{
    internal class Plateau
    {
        string[,] plateau;
        public Plateau(int taille)
        {
            this.plateau=new string[taille,taille];
        }
        public string toString()
        {
            string affichage="";
            for (int i = 0; i < this.plateau.GetLength(0); i++)
            {
                for(int j = 0; j < this.plateau.GetLength(1); j++)
                {
                    affichage+=this.plateau[i,j]+" ";
                }
                affichage += "\n";
            }
            return affichage;
        }
        public bool Test_Plateau(string mot)
        {
            return false;
        }
    }
}
