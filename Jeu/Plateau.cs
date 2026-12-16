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
        public Plateau(int taille, De[,] grille)
        {
            this.taille=taille;
            this.grille=grille;
            string[][] facesDes = new string[][]
            {
                new string[] { "E", "T", "U", "K", "N", "O" },
                new string[] { "E", "V", "G", "T", "I", "N" },
                new string[] { "D", "E", "C", "A", "M", "P" },
                new string[] { "I", "E", "L", "R", "U", "W" },
                new string[] { "E", "H", "I", "F", "S", "E" },
                new string[] { "R", "E", "C", "A", "L", "S" },
                new string[] { "E", "N", "T", "D", "O", "S" },
                new string[] { "O", "F", "X", "R", "I", "A" },
                new string[] { "N", "A", "V", "E", "D", "Z" },
                new string[] { "E", "I", "O", "A", "T", "A" },
                new string[] { "G", "L", "E", "N", "Y", "U" },
                new string[] { "B", "M", "A", "Q", "J", "O" },
                new string[] { "T", "L", "I", "B", "R", "A" },
                new string[] { "S", "P", "U", "L", "T", "E" },
                new string[] { "A", "I", "M", "S", "O", "R" },
                new string[] { "E", "N", "H", "R", "I", "S" }
            };
        }
        /*
        public void LancerLesDés()
        {
            Random r=new Random();
            De d = new De();
            for(int i=0; i<taille; i++)
            {
                for(int j=0; j<taille; j++)
                {
                    grille[i,j]=d.Lancer(r);
                }
            }
        }*/
        /// Parcourt la grille ligne par ligne pour récupérer les faces visibles des dés et renvoie l'affichage complet du plateau.
        public string toString()
        {
            string affichage="";
            for (int i = 0; i < this.taille; i++)
            {
                for(int j = 0; j < this.taille; j++)
                {
                    affichage+=this.grille[i,j]+" ";
                }
                affichage += "\n";
            }
            return affichage;
        }
        /// Vérifie que le mot est valide et dans le dictionnaire, puis teste chaque case du plateau comme point de départ pour le former.
        public bool Test_Plateau(string mot)
        {
            Dictionnaire dico = new Dictionnaire();
            if (string.IsNullOrEmpty(mot) || mot.Length < 2 || !dico.RechDichoRecursif(mot.ToUpper()))
            {
                return false;
            }
            string m = mot.ToUpper();
            bool[,] vu = new bool[this.taille, this.taille];
            /// Vérifie de manière récursive si la case correspond à la lettre attendue, la marque comme vu et explore les autres cases voisines.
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
                
                /// Teste les huit cases voisines pour la lettre suivante, et libère la case si aucune piste ne marche.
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
            /// Parcourt chaque case de la grille comme point de départ possible pour former le mot.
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
