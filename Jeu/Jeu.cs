using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime;
using System.IO;
using System.Diagnostics.Tracing;

namespace Jeu
{
    class Jeu
    {
        int taille=4;
        Dictionnaire dico = new Dictionnaire();
        public Dictionnaire Dico
        {
            get { return dico; }
        }
        public int Taille
        { 
            get { return taille; } 
            set { taille = value; }
        }
        public void TourJoueur(Joueur j)
        {
            Console.WriteLine("C'est au tour de " + j.Nom + " de jouer\n");
            //Plateau p = new Plateau();

        }
        static void Main(string[] args)
        {
            Console.WriteLine("\tBoogle\t\r\n\r\n*********************\r\n");
            int n = 0;
            do
            {
                Console.WriteLine("Entré le nombreux de joueur : ");
                n=Convert.ToInt32(Console.ReadLine());
            }while(n < 2);
            Joueur[] listeJoueur=new Joueur[n];
            Console.WriteLine();
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("entré le nom du joueur n°" + i);
                string j=Console.ReadLine();
                listeJoueur[i] = new Joueur(j);
            }
            Console.WriteLine();
            Dictionnaire dico = new Dictionnaire();
        }
    }
}