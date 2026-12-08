using System;
using System.IO;

namespace L3_Survival;
// - Program (Program_2.cs) : point d'entrée (Main), lance Game1 et écrit
//   les éventuelles erreurs critiques dans erreur.txt[cite: 28].
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                using var game = new Game1();
                game.Run();
            }
            catch (Exception ex)
            {
                File.WriteAllText("erreur.txt", ex.ToString());
            }
        }
    }
