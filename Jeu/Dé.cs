using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime;
using System.IO;

namespace Jeu
{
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
        public De()
        {
            Random r=new Random();
            this.faces = facesDes[r.Next(15)];
            this.faceVisible = faces[r.Next(5)];
            /*
            this.faces = new string[6];
            if (faces != null && faces.Length == 6)
            {
                bool valide = true;
                for (int i = 0; i < 6; i++)
                {
                    if (faces[i] == null || faces[i] == "" || faces[i] == " ")
                    {
                        valide = false;
                    }
                }
                if (valide)
                {
                    for (int i = 0; i < 6; i++)
                    {
                        this.faces[i] = faces[i].Trim().ToUpper();
                    }
                }
                else
                {
                    for (int i = 0; i < 6; i++)
                    {
                        this.faces[i] = "A";
                    }
                }
            }
            else
            {
                for (int i = 0; i < 6; i++)
                {
                    this.faces[i] = "A";
                }
            }
            
            if (faceVisible != null && faceVisible != "" && faceVisible != " ")
            {
                this.faceVisible = faceVisible.Trim().ToUpper();
            }
            else
            {
                this.faceVisible = this.faces[0];
            }*/
        }
        public string[] Faces
        {
            get { return faces; }
            set { faces = value; }
        }
        public string FaceVisible
        {
            get { return faceVisible; }
            set { faceVisible = value; }
        }
         
        public void Lance()
        {
            Random r=new Random();
            if (r != null)
            {
                int index = r.Next(6);
                this.faceVisible = this.faces[index];
            }
        }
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
