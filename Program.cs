using System;
using System.Collections;

class Program
{
    static void Main(string[] args)
    {
        ArrayList Datos = new ArrayList();

        Datos.Add("Juan"); 
        Datos.Add(20);         
        Datos.Add(1.75);       
        Datos.Add(true);       

        foreach (var Dato in Datos)
        {
            Console.WriteLine("Valor: " + Dato + " | Tipo: " + Dato.GetType());
        }
    }
}