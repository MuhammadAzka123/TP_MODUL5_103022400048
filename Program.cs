using System;
using TP_MODUL5_103022400048;

class Program
{
    static void Main(string[] args)
    {
        DataGeneric<string> data = new DataGeneric<string>("103022400048");
        data.PrintData();

        Console.ReadLine();
    }
}
