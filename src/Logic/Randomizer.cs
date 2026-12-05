namespace Fritz.RandomNumberGenerator.Logic;

public class Randomizer
{
    public static int GetRandomNumber(int min, int max)
    {
        return (int)Random.Shared.NextInt64(min, (long)max + 1);
    }
}
