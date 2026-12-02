using System;
using System.IO;

namespace L3_Survival
{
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
}