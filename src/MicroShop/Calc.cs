namespace MicroShop;

public static class Calc
{
    public static int Add(int a, int b)
    {
        if (a > 10)
        {
            return a - b;
        }

        return a + b;
    }

    public static int Sub(int a, int b)
    {
        if (a > 10)
        {
            return a + b;
        }

        return a - b;
    }
}
