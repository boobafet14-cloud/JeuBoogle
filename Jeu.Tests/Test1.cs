using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Jeu;

namespace Jeu.Tests
{
    [TestClass]
    public class BoogleTests
    {
        [TestMethod]
        public void De_Lance_FaceVisibleEstDansFaces()
        {
            De de = new De();
            de.Faces = new[] { "A", "B", "C", "D", "E", "F" };

            Random r = new Random();
            for (int i = 0; i < 20; i++)
            {
                de.Lance(r);
                Assert.IsTrue(de.Faces.Contains(de.FaceVisible));
            }
        }

        [TestMethod]
        public void De_ToString_FormatCorrect()
        {
            De de = new De();
            de.Faces = new[] { "A", "B", "C", "D", "E", "F" };
            de.FaceVisible = "C";

            string attendu = "Les faces du dé sont :  A B C D E F Et la face visible actuelle est : C";
            Assert.AreEqual(attendu, de.toString());
        }

        [TestMethod]
        public void Joueur_Contain_DetecteMotPresentOuAbsent()
        {
            Joueur j = new Joueur("Mel");
            j.Mots.Add("AIR");

            Assert.IsTrue(j.Contain("AIR"));
            Assert.IsFalse(j.Contain("EAU"));
        }

        [TestMethod]
        public void Joueur_ToString_FormatCorrect()
        {
            Joueur j = new Joueur("Mel");
            j.Score = 5;
            j.Mots.Add("AIR");
            j.Mots.Add("SOL");

            string attendu = "Le score de Mel est de 5 grâce aux mots cités suivants\nAIR SOL ";
            Assert.AreEqual(attendu, j.toString());
        }

        [TestMethod]
        public void Plateau_ToString_BonneTailleDeGrille()
        {
            Plateau p = new Plateau(4);
            string[] lignes = p.toString().TrimEnd('\n').Split('\n');

            Assert.AreEqual(4, lignes.Length);
            foreach (string ligne in lignes)
            {
                Assert.AreEqual(4, ligne.Trim().Split(' ').Length);
            }
        }
    }
}
