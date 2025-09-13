using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("1. Butun Prosesler");
            Console.WriteLine("2. Yeni proses yarad");
            Console.WriteLine("3. Prosesi bitir");
            Console.WriteLine("4. Cixis");
            Console.Write("Secim: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    
                    ShowProcesses();
                    break;
                case "2":
                    CreateProcess();
                    break;
                case "3":
                    EndProcess();
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Yalnis secim !");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void ShowProcesses()
    {
        Console.Clear();
        Console.WriteLine("PROSESLER: \n");


        Console.WriteLine($"Umumi: {Process.GetProcesses().Count()} proses\n");
       

        foreach (Process p in Process.GetProcesses())
        {
            Console.WriteLine($"ID: {p.Id} - Ad: {p.ProcessName}");
        }
       

        Console.WriteLine("\nDavam ucun enter bas");
        Console.ReadKey();
    }

    static void CreateProcess()
    {
        Console.Clear();
        Console.Write("Proses adi daxil et: ");
        string path = Console.ReadLine();

        Process.Start(path);
        Console.WriteLine("Proses yaradildi !");

        Console.WriteLine("\nDavam ucun enter bas");
        Console.ReadKey();
    }

    static void EndProcess()
    {
        Console.Clear();
        Console.WriteLine("PROSESLER: \n");

        foreach (Process p in Process.GetProcesses())
        {
            Console.WriteLine($"ID: {p.Id} - Ad: {p.ProcessName}");
        }


        Console.Write("\nSonlandirlacaq prosesin id-ni qeyd et ( geriye qayitmaq ucun 'x' yaz ): ");
        string input = Console.ReadLine();

        if (input.ToLower() == "x")
        {
            return;
        }

        int id = int.Parse(input);
        Process process = Process.GetProcessById(id);
        process.Kill();
        Console.WriteLine($"Proses {id} sonlandirldi !");

        Console.WriteLine("\nDavam ucun enter bas");
        Console.ReadKey();
    }
}
