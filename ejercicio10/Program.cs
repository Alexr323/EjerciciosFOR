using System;
Console.Write("¿Cuántos números vas a ingresar?: ");
int n = Convert.ToInt32(Console.ReadLine());
int[] numeros = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write("Ingrese un número: ");
    numeros[i] = Convert.ToInt32(Console.ReadLine());
}
Console.WriteLine("\nFrecuencia de valores:");
for (int i = 0; i < n; i++)
{
    bool yaContado = false;
    for (int j = 0; j < i; j++)
    {
        if (numeros[i] == numeros[j])
        {
            yaContado = true;
            break;
        }
    }
    if (yaContado)
        continue;
    int contador = 0;
    for (int j = 0; j < n; j++)
    {
        if (numeros[i] == numeros[j])
        {
            contador++;
        }
    }

    Console.WriteLine($"El número {numeros[i]} se repite {contador} veces");
}