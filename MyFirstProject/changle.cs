using System;
namespace MyFirstProject
{
    class Program
    {
        static void Main(string[] args)
        {
// 1#
            string animeName = "Naruto";
            int episode = 220;
            double rating = 9.5D;
            bool finished = true;

            Console.WriteLine("Anime: " + animeName);
            Console.WriteLine("Episodes Watched: " + episode);
            Console.WriteLine("Rating: " + rating);
            Console.WriteLine("Finished: " + finished);




// 2#
            string gameName = "Minecraft";
            double gamePrice = 29.99D;
            int gameHoursPlayed = 150;
            bool ownsGame = true;

            Console.WriteLine("Game: " + gameName);
            Console.WriteLine("Price: " + gamePrice);
            Console.WriteLine("Hours Played: " + gameHoursPlayed);
            Console.WriteLine("Owns Game: " + ownsGame);




            Console.ReadLine();
        }
    }
}