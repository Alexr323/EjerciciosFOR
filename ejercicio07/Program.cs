using System;
int[] numeros = new int[10];
for (int i = 0; i < numeros.Length; i++)
{
    Console.Write("Ingrese un número: ");
    numeros[i] = Convert.ToInt32(Console.ReadLine());
}

int mayor = numeros[0];
int menor = numeros[0];
for (int i = 1; i < numeros.Length; i++)
{
    if (numeros[i] > mayor)
    {
        mayor = numeros[i];
    }

    if (numeros[i] < menor)
    {
        menor = numeros[i];
    }
}
Console.WriteLine("El número mayor es: " + mayor);
Console.WriteLine("El número menor es: " + menor);