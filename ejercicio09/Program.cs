using System;
int[] numeros = { 5, 12, 7, 20, 3, 9, 15 };
Console.Write("Ingrese el número a buscar: ");
int buscar = Convert.ToInt32(Console.ReadLine());
bool encontrado = false;
for (int i = 0; i < numeros.Length; i++)
{
    if (numeros[i] == buscar)
    {
        Console.WriteLine("Número encontrado en la posición: " + i);
        encontrado = true;
        break;
    }
}

if (!encontrado)
{
    Console.WriteLine("El número no existe en el arreglo.");
}