using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime;
using System.IO;

namespace Jeu
{
    internal class Joueur
    {
        string nom;
        int score;
        List<string> mots;
        public string Nom
        {
            get { return nom; }
        }
        public int Score
        {
            get { return score; }
            set { score = value; }
        }
        public List<string> Mots
        {
            get { return mots; }
            set { mots = value; }
        }

        public Joueur(string name)
        {
            this.nom = name;
            this.score = 0;
            this.mots = new List<string>();
        }

        public bool Contain(string mot)
        {
            foreach (string item in this.Mots)
            {
                if (mot == item)
                { return true; }
            }
            return false;
        }
        void AddScore(string mot)
        {
            string[] lettres;
            lettres = File.ReadAllLines("C:/Users/Utilisateur/Downloads/Lettre.txt");
            for (int i = 0; i < lettres.Length; i++)
            {
                lettres[i] = lettres[i].Trim();
                lettres[i] = Convert.ToString(lettres[i][0]) + Convert.ToString(lettres[i][lettres[i].Length - 1]);
            }
            int n = 0;
            foreach (char item in mot)
            {
                for (int i = 0; i < lettres.Length; i++)
                {
                    if (lettres[i][0] == item)
                    {
                        n += Convert.ToInt32(Convert.ToString(lettres[i][1]));
                    }
                }
            }
            this.Score += n;
        }
        public void Add_Mot(string mot, Dictionnaire d)
        {
            mot = mot.Trim();
            mot = mot.ToUpper();
            if(d.RechDichoRecursif(mot) && !mots.Contains(mot))
            {
                this.Mots.Add(mot);
                this.AddScore(mot);
                this.Mots.Sort();
                Console.WriteLine(this.toString());
            }else
            {
                Console.WriteLine("erreur, ce mot n'existe pas dans la langue choisit ou a déjà été entré");
            }
            
        }
        public string toString()
        {
            string n = "Le score de " + this.Nom + " est de " + this.Score+" grâce aux mots cités suivants\n";
            for (int i = 0; i < this.Mots.Count; i++)
            {
                n += mots[i]+" ";
            }
            return n;
        }
    }
}
