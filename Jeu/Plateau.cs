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
        public Plateau(int taille=4)
        {
            De[,] _grille=new De[taille, taille];
            for (int i=0; i<taille; i++)
            {
                for(int j=0; j<taille; j++)
                {
                    _grille[i,j] = new De();
                }
            }
            this.taille = taille;
            this.grille = _grille;
        }
        /*
        public De[,] LancerLesDés(int taille)
        {
            De[,] grille = new De[taille, taille];
            for (int i=0; i<taille; i++)
            {
                for(int j=0; j<taille; j++)
                {
                    grille[i, j].Lance();
                }
            }
            return grille;
        }*/
        /// Parcourt la grille ligne par ligne pour récupérer les faces visibles des dés et renvoie l'affichage complet du plateau.
        public string toString()
        {
            string affichage = "";
            for (int i = 0; i < this.taille; i++)
            {
                for (int j = 0; j < this.taille; j++)
                {
                    affichage += this.grille[i, j].FaceVisible + " ";
                }
                affichage += "\n";
            }
            return affichage;
        }
        /// Vérifie que le mot est valide et dans le dictionnaire, puis teste chaque case du plateau comme point de départ pour le former.
        public bool Test_Plateau(string mot, Dictionnaire dico)
        {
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
                if (vu[lig, col] || this.grille[lig, col].FaceVisible.ToUpper() != m[idx].ToString())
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