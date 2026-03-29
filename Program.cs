using System;
using TP_MODUL5_103022400048;
class Program
{
    static void Main(string[] args)
    {
        HaloGeneric halo = new HaloGeneric();
        halo.SapaUser<string>("Azka");

        DataGeneric<string> data = new DataGeneric<string>("103022400048");
        data.PrintData();

        Console.ReadLine();
    }
}