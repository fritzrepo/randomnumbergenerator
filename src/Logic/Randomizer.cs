namespace Fritz.RandomNumberGenerator.Logic;

public class Randomizer
{
    public static int GetRandomNumber(int min, int max)
    {
        var random = new Random();
        return random.Next(min, max);
    }
}
