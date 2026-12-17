using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime;
using System.IO;

namespace Jeu
{
    /// Représente un dé à six faces utilisé sur le plateau.
    internal class De
    {
        private string[] faces=new string[6];
        private string faceVisible;
        string[][] facesDes = new string[][]
            {
                new string[] { "E", "T", "U", "K", "N", "O" },
                new string[] { "E", "V", "G", "T", "I", "N" },
                new string[] { "D", "E", "C", "A", "M", "P" },
                new string[] { "I", "E", "L", "R", "U", "W" },
                new string[] { "E", "H", "I", "F", "S", "V" },
                new string[] { "R", "E", "C", "A", "L", "S" },
                new string[] { "E", "N", "T", "D", "O", "S" },
                new string[] { "O", "F", "X", "R", "I", "A" },
                new string[] { "N", "A", "V", "E", "D", "Z" },
                new string[] { "E", "I", "O", "B", "T", "A" },
                new string[] { "G", "L", "E", "N", "Y", "U" },
                new string[] { "B", "M", "A", "Q", "J", "O" },
                new string[] { "T", "L", "I", "B", "R", "A" },
                new string[] { "S", "P", "U", "L", "T", "E" },
                new string[] { "A", "I", "M", "S", "O", "R" },
                new string[] { "E", "N", "H", "R", "I", "S" }
            };

        /// Choisit au hasard un des modèles de dé et lance le dé pour définir sa face visible.
        public De()
        {
            Random r=new Random();
            this.faces = facesDes[r.Next(15)];
            this.faceVisible = null;
            Lance(r);
        }
        /// Accès en lecture et écriture aux faces du dé.
        public string[] Faces
        {
            get { return faces; }
            set { faces = value; }
        }
        /// Accès en lecture et écriture à la face visible du dé.
        public string FaceVisible
        {
            get { return faceVisible; }
            set { faceVisible = value; }
        }
        /// Tire au hasard une nouvelle face visible parmi les six faces du dé.
        public void Lance(Random r)
        {
            if (r != null)
            {
                int index = r.Next(6);
                this.faceVisible = this.faces[index];
            }
        }
        /// Renvoie une chaine de caractères décrivant les faces du dé et la face visible.
        public string toString()
        {
            string lesFaces = "";
            for (int i = 0; i < faces.Length; i++)
            {
                lesFaces = lesFaces + " " + faces[i];
            }

            return "Les faces du dé sont : " + lesFaces + " Et la face visible actuelle est : " + faceVisible;
        }

    }
}
