using System;
Console.Write("¿Cuántas notas vas a ingresar?: ");
int cantidad = Convert.ToInt32(Console.ReadLine());
double suma = 0;
for (int i = 1; i <= cantidad; i++)
{
    Console.Write("Ingrese la nota " + i + ": ");
    double nota = Convert.ToDouble(Console.ReadLine());
    suma = suma + nota;
}
double promedio = suma / cantidad;
Console.WriteLine("El promedio final es: " + promedio);