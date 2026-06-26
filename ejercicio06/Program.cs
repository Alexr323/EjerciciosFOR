using System;
int[] numeros = new int[5];
for (int i = 0; i < numeros.Length; i++)
{
    Console.Write("Ingrese un número: ");
    numeros[i] = Convert.ToInt32(Console.ReadLine());
}
Console.WriteLine("\nNúmeros ingresados:");
for (int i = 0; i < numeros.Length; i++)
{
    Console.WriteLine(numeros[i]);
}