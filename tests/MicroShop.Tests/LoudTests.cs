using System;
using MicroShop;
using NUnit.Framework;

public class LoudTests
{
    /// <summary>Planted: 1,500 tests that print about 90 MB together, which overran the old 1 GB limit.</summary>
    [Test]
    public void Prints([Range(1, 1500)] int number)
    {
        var line = new string((char)('a' + (number % 26)), 1000);
        for (var i = 0; i < 60; i++)
        {
            Console.WriteLine(line);
        }

        Assert.That(Calc.Add(1, 2), Is.EqualTo(3));
    }
}
