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
        public List<List<string>> Dico
        { get { return dico; } }
        string[] AllWords(int n)///renvoie tout le contenue d'un fichier de mot en fonction de la langue
        {
            string[] words;
            if (n == 2)
            {
                words = File.ReadAllLines("MotsPossiblesFR.txt");
            }
            else
            {
                words = File.ReadAllLines("MotsPossiblesEN.txt");
            }
            return words;
        }
        List<List<string>> CreatBibli(string[] a)///créé une liste de liste qui range tout les mots entré
        {
            List<List<string>> bibli = new List<List<string>>();
            string s = "";

            for (int i = 0; i < a[0].Length; i++)///ajoute chaque mot à un indice de la liste principale qui correspond à sa longueur
            {
                if (a[0][i] == ' ' || i == a[0].Length)
                {
                    if (s != "")
                    {
                        while (s.Length >= bibli.Count())
                        {
                            bibli.Add(new List<string>());
                        }
                        bibli[s.Length].Add(s);
                        s = "";
                    }
                }
                else
                {
                    s += a[0][i];
                }
            }
            for (int i = 0; i < bibli.Count(); i++)///range dans l'ordre alphabétiques les listes de mots
            {
                bibli[i].Sort();
            }
            return bibli;
        }
        public Dictionnaire()///création de dictionnaire
        {
            int n = 0;
            do
            {
                Console.WriteLine("Entré la langue utilisé : EN = 1\tFR = 2");
                n = Convert.ToInt32(Console.ReadLine());
            } while (n != 1 && n != 2);///permet de sélectionner la langue
            this.dico = new List<List<string>>(CreatBibli(AllWords(n)));
        }

        bool position(string a, string b)///renvoie true si le premier mot est devant le second dans l'ordre alphabétique
        {///si c'est le deuxième mot qui est premier dans l'ordre alphabétique, renvoie false
            string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            for (int i = 0; i < a.Length; i++)
            {
                if (alphabet.IndexOf(a[i]) > alphabet.IndexOf(b[i]))
                {
                    return true;
                }
                if (alphabet.IndexOf(a[i]) < alphabet.IndexOf(b[i]))
                {
                    return false;
                }
            }
            return false;
        }

        public bool RechDichoRecursif(string mot, int d = 0, int f = -1)///fonction de recherche de mot de manière dichotomique
        {
            if (f == -1)
            {
                f = Dico[mot.Length].Count() - 1;
            }
            if (d <= f)
            {
                int m = (d + f) / 2;
                if (Dico[mot.Length][m] == mot)///si le mot correspond, renvoie true
                {
                    return true;
                }
                else if (!position(Dico[mot.Length][m], mot))
                {
                    d = m + 1;
                    return RechDichoRecursif(mot, d, f);
                }
                else
                {
                    f = m - 1;
                    return RechDichoRecursif(mot, d, f);
                }
            }
            return false;
        }
    }
}
