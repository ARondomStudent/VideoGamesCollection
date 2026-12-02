namespace VideoGamesCollection;
/*
    CONSIGNES
    Créer deux tableaux :
        1. gameTitles
        2. minutesPlayed
        
        Le premier tableau stocke 5 noms de jeux vidéos
        Le deuxième tableau stocke un nombre entier de minutes passées pour chaque jeu
        
    Grâce au principe des tableaux parallèles, afficher chaque jeu avec sa durée passée dessus
*/
class Program
{
    static void Main(string[] args)
    {
        string[] gameTitles = { "Minecraft", "Dofus", "Fortnite", "GTA VI", "Zelda BotW" };
        int[] minutesPlayed = { 3024, 2060, 136, 278, 623 };

        for (int i = 0; i < gameTitles.Length; i++)
        {
            Console.WriteLine((i+1).ToString() + ". " + gameTitles[i] + " - " + minutesPlayed[i].ToString() + "min jouées" );
        }
    }
}