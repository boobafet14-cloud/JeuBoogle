using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime;
using System.IO;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;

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
        public static void TourJoueur(Joueur j, int taille, Dictionnaire dico)
        {
            Console.WriteLine("C'est au tour de " + j.Nom + " de jouer\n");
            Plateau p = new Plateau(taille);
            Console.WriteLine(p.toString());
            string s;
            Console.WriteLine("Saisir un nouveau mot trouvé");
            s= Console.ReadLine();
            if(p.Test_Plateau(s.ToUpper(), dico))
            {
                j.Add_Mot(s, dico);
            }else
            {
                Console.WriteLine("mot non valide");
            }
            Console.WriteLine("Saisir un nouveau mot trouvé");
            s = Console.ReadLine();
            if (p.Test_Plateau(s, dico))
            {
                j.Add_Mot(s, dico);
            }
            else
            {
                Console.WriteLine("mot non valide");
            }
            Console.WriteLine("Saisir un nouveau mot trouvé");
            s = Console.ReadLine();
            if (p.Test_Plateau(s, dico))
            {
                j.Add_Mot(s, dico);
            }
            else
            {
                Console.WriteLine("mot non valide");
            }
        }
        static void Main(string[] args)
        {

            Console.WriteLine("\tBoogle\t\r\n\r\n*********************\r\n");
            int n = 0;
            do
            {
                Console.WriteLine("Entrez le nombreux de joueur : ");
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

            int taille = 0;
            do
            {
                Console.WriteLine("Entrez la taille du plateau (4 ou plus) : ");
                taille = Convert.ToInt32(Console.ReadLine());
            } while (taille <4);
            Console.WriteLine();

            Dictionnaire dico = new Dictionnaire();
            for(int i=0; i< n*3;  i++)
            {
                TourJoueur(listeJoueur[i%n], taille, dico);
            }
        }
    }
}