using System;
int[] numeros = new int[10];
int positivos = 0;
int negativos = 0;
int ceros = 0;
for (int i = 0; i < numeros.Length; i++)
{
    Console.Write("Ingrese un número: ");
    numeros[i] = Convert.ToInt32(Console.ReadLine());
}
for (int i = 0; i < numeros.Length; i++)
{
    if (numeros[i] > 0)
    {
        positivos++;
    }
    else if (numeros[i] < 0)
    {
        negativos++;
    }
    else
    {
        ceros++;
    }
}
Console.WriteLine("Positivos: " + positivos);
Console.WriteLine("Negativos: " + negativos);
Console.WriteLine("Ceros: " + ceros);