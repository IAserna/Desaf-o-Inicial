using System;

public static class Palindromo
{
    public static bool Verificar(string inputStr)
    {
       
        string cleaned = "";
        foreach (char c in inputStr)
        {
            if (!char.IsWhiteSpace(c) && !char.IsPunctuation(c))
            {
                cleaned += char.ToLower(c);
            }
        }
        
        // Verificar si es palíndromo comparando desde ambos extremos
        int left = 0;
        int right = cleaned.Length - 1;
        
        while (left < right)
        {
            if (cleaned[left] != cleaned[right])
                return false;
            left++;
            right--;
        }
        return true;
    }
    

    public static bool VerificarSimple(string inputStr)
    {
        string cleaned = "";
        foreach (char c in inputStr.ToLower())
        {
            if (char.IsLetterOrDigit(c))
                cleaned += c;
        }
        
        char[] arr = cleaned.ToCharArray();
        Array.Reverse(arr);
        string reverso = new string(arr);
        
        return cleaned == reverso;
    }
}