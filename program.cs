using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== DESAFÍOS ===");
        
        // Prueba suma de dígitos
        Console.WriteLine("\n1. Suma de dígitos:");
        Console.WriteLine($"12345 → {Digitos.Sumar(12345)}");
        Console.WriteLine($"999 → {Digitos.Sumar(999)}");
        
        // Prueba palíndromos  
        Console.WriteLine("\n2. Palíndromos:");
        Console.WriteLine($"aabaa → {Palindromo.Verificar("aabaa")}");
        Console.WriteLine($"abac → {Palindromo.Verificar("abac")}");
        Console.WriteLine($"salas → {Palindromo.Verificar("salas")}");
        
        //Ordenamiento
        Console.WriteLine("\n3. Ordenamiento:");
        
        int[] inputArray = { 5, -2, 10, 0, 3, -7 };
        int[] resultado = Ordenamiento.integerSort(inputArray);
        
        Console.WriteLine("Caso de ejemplo:");
        Console.WriteLine($"   LISTA = {Ordenamiento.MostrarArray(inputArray)}");
        Console.WriteLine($"   NUEVA_LISTA = {Ordenamiento.MostrarArray(resultado)}");

        Console.WriteLine("\nPresiona Enter para salir...");
        Console.ReadLine();
    }
}