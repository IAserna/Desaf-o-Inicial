using System;

public static class Digitos
{
    public static int Sumar(int inputInt)
    {
        inputInt = Math.Abs(inputInt);
        int sum = 0;
        while (inputInt > 0)
        {
            sum += inputInt % 10;
            inputInt /= 10;
        }
        return sum;
    }
}