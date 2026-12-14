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
        public Joueur(string name)
        {
            this.nom = name;
            this.score = 0;
            this.mots = null;
        }
        public bool Contain(string mot)
        {
            return false;
        }
        public void Add_Mot(string mot)
        {

        }
        public string toString()
        {
            return null;
        }
    }
}
