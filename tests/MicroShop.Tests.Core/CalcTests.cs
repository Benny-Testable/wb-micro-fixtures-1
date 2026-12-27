using MicroShop;
using NUnit.Framework;

public class CalcTests
{
    [Test]
    public void Add() => Assert.That(Calc.Add(1, 2), Is.EqualTo(3));

    [Test]
    public void Sub() => Assert.That(Calc.Sub(3, 2), Is.EqualTo(1));
}
