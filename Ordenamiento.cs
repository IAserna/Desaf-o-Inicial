using System;
using System.Collections.Generic;

public static class Ordenamiento
{
    public static int[] integerSort(int[] inputArray)
    {
        int[] arrayOrdenado = new int[inputArray.Length];
        Array.Copy(inputArray, arrayOrdenado, inputArray.Length);
        
        
        int n = arrayOrdenado.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (arrayOrdenado[j] > arrayOrdenado[j + 1])
                {
                    int temp = arrayOrdenado[j];
                    arrayOrdenado[j] = arrayOrdenado[j + 1];
                    arrayOrdenado[j + 1] = temp;
                }
            }
        }
        
        return arrayOrdenado;
    }
    
    public static string MostrarArray(int[] array)
    {
        if (array.Length == 0) return "[]";
        
        string resultado = "[";
        for (int i = 0; i < array.Length; i++)
        {
            resultado += array[i];
            if (i < array.Length - 1) resultado += ", ";
        }
        resultado += "]";
        return resultado;
    }
}