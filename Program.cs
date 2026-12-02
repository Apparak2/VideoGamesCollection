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
        string[] gameTitles = { "Outer Wilds", "Bloons Tower Defense 6", "Papers, Please", "Satisfactory", "Undertale"};
        int[] minutesPlayed = { 30 * 60, 850 * 60, 24 * 60, 30 * 60, 63 * 60 };

        for(int i = 0; i < gameTitles.Length; i++)
        {
            Console.WriteLine($"Jeu : {gameTitles[i]} | Minutes passées dessus : {minutesPlayed[i]}");
        }
    }
}