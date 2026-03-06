namespace Game.Client;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        using var game = new PokemonGame();
        game.Run();
    }
}