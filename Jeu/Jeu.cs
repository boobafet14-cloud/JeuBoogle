using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime;
using System.IO;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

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
        
        public static void Winner(Joueur[] j, int n)///permet de désigé le vainqueur 
        {
            int winner=0;
            for(int i=0; i < n; i++ )
            {
                if(j[winner].Score<j[i].Score)
                {
                    winner=i;
                }
            }
            Console.WriteLine("Et le vainqueur est " +j[winner].Nom);
        }
        
        public static void TourJoueur(Joueur j, int taille, Dictionnaire dico)
        {///fait le tour d'un joueur avec l'affichage du plateau et demande de trouvé des mots
            Console.WriteLine("\nC'est au tour de " + j.Nom + " de jouer\n");
            Plateau p = new Plateau(taille);
            
            Console.WriteLine(p.toString());
            string s;
                   
            DateTime debut = DateTime.Now;
            TimeSpan limite = TimeSpan.FromMinutes(1);

            while (DateTime.Now - debut < limite)///boucle qui permet de ralisé son tour pendant 1 min
            {
                Console.WriteLine("Saisir un nouveau mot trouvé");
                s= Console.ReadLine();
                if (DateTime.Now - debut < limite)
                {
                    if(p.Test_Plateau(s.ToUpper(), dico))
                    {
                        j.Add_Mot(s, dico);
                    }else
                    {
                        Console.WriteLine("mot non valide");
                    }
                }else///si le délait est dépassé
                {
                    Console.WriteLine("malheureusement, cette réponse ne sera pas pris en compte car");
                }
            }
            Console.WriteLine("le temps est écoulé");
            
        }
        static void Main(string[] args)
        {

            Console.WriteLine("\tBoogle\t\r\n\r\n*********************\r\n");
            int n = 0;
            do///demande le nombre de joueur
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

            int taille = 0;///demande la taille du plateau
            do
            {
                Console.WriteLine("Entrez la taille du plateau (4 ou plus) : ");
                taille = Convert.ToInt32(Console.ReadLine());
            } while (taille <4);
            Console.WriteLine();

            int time = 0;///demande combien de temps les joueurs auront au total
            do
            {
                Console.WriteLine("Entrez le temps total par joueur (en min) : ");
                time = Convert.ToInt32(Console.ReadLine());
            } while (time<1);
            Console.WriteLine();

            Dictionnaire dico = new Dictionnaire();///déclaration du dictionnaire qui sera utilisé tout au long de la partie

            for(int i=0; i< n*time;  i++)
            {
                TourJoueur(listeJoueur[i%n], taille, dico);
            }

            Winner(listeJoueur, n);
        }
    }
}