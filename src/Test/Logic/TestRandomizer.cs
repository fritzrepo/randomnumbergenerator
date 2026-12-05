using System;
using Fritz.RandomNumberGenerator.Logic;

namespace Fritz.RandomNumberGenerator.Test.Logic;

[TestClass]
public sealed class TestRandomizer
{
    [TestMethod]
    public void TestMethod1()
    {
        var result = Randomizer.GetRandomNumber(1, 10);
        Assert.IsTrue(result >= 1 && result <= 10);
    }
}
