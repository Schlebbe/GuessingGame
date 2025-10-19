namespace GuessingGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WordGame game = new WordGame();
            game.Start();

            Console.WriteLine("Tryck på valfri tangent för att avsluta.");
            Console.ReadKey();
        }
    }
}
