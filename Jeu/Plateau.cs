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
        private int taille;
        private De[,] grille;
        public Plateau(int taille=4, int De[,] grille)
        {
            this.taille=taille;
            this.grille=grille;
        }
        public string toString()
        {
            string affichage="";
            for (int i = 0; i < this.taille; i++)
            {
                for(int j = 0; j < this.taille; j++)
                {
                    affichage+=this.plateau[i,j]+" ";
                }
                affichage += "\n";
            }
            return affichage;
        }
        public bool Test_Plateau(string mot)
        {
            if (string.IsNullOrEmpty(mot) || mot.Length < 2 || !this.dico.RechDichoRecursif(mot.ToUpper()))
            {
                return false;
            }
            string m = mot.ToUpper();
            bool[,] vu = new bool[this.taille, this.taille];

            bool Suite(int idx, int lig, int col)
            {
                if (lig < 0 || lig >= this.taille || col < 0 || col >= this.taille) 
                {
                    return false;
                }
                if (vu[lig, col] || this.grille[lig, col].toString().ToUpper() != m[idx].ToString())
                {
                    return false;
                }
                if (idx == m.Length - 1) 
                {
                    return true;
                }

                vu[lig, col] = true;
                for (int i = -1; i <= 1; i++)
                {
                    for (int j = -1; j <= 1; j++)
                    {
                        if ((i != 0 || j != 0) && Suite(idx + 1, lig + i, col + j))
                        {
                            return true;
                        }
                    }
                }
                vu[lig, col] = false;
                return false;
            }

            for (int i = 0; i < this.taille; i++)
            {
                for (int j = 0; j < this.taille; j++)
                {
                    if (Suite(0, i, j)) return true;
                }
            }
            return false;
        }
    }
}
