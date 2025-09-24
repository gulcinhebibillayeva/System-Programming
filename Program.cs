

using System.Diagnostics;

List<string> blackList = new List<string>();

while (true)
{
    Console.WriteLine("Choose");
    Console.WriteLine("1. Get List all Process");
    Console.WriteLine("2. Start process by Name");
    Console.WriteLine("3. Kill process by Id");
    Console.WriteLine("4. Kill processes by Name");
    Console.WriteLine("5. Add Black list");
    Console.WriteLine("6. Remove from Black list");
    Console.WriteLine("7. Exit");




    if (!int.TryParse(Console.ReadLine(), out int choose))
    {
        Console.WriteLine("Dogru deger daxil edin");
    }


    if (choose == 1)
    {
        var processes = Process.GetProcesses();

        foreach (var proc in processes)
        {
            Console.WriteLine($"{proc.Id}.{proc.ProcessName}");
        }

    }
    else if (choose == 2)
    {
        Console.WriteLine("Prosesin adini daxil edin");
        string name;
        name = Console.ReadLine();
        var process = Process.GetProcessesByName(name);
        if (blackList.Contains(name))
        {
            Console.WriteLine("Bu proses qara siyahidadir");
            foreach (var proc in process)
            {
                proc.Kill();
            }
        }
        else
        {
            try
            {
                Process.Start(name);
                Console.WriteLine($"{name} prosesi basladi");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xeta: {ex.Message}");
            }
        }
    }


    else if (choose == 3)
    {
        Console.WriteLine("Prosesin id sini daxil edin");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Zehmet olmasa id daxil edin ");
        }
        else
        {

            try
            {
                var process = Process.GetProcessById(id);
                Console.WriteLine(process.ProcessName);

                process.Kill();
                Console.WriteLine("Bu proses olduruldu");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Bu id ile proses tapilmadi");

            }
        }
    }


    else if (choose == 4)
    {
        Console.WriteLine("Prosesin adini daxil edin");
        string name;
        name = Console.ReadLine();

        var process = Process.GetProcessesByName($"{name}");
        Console.ReadLine();
        if (process.Length > 0)
        {
            foreach (var proc in process)
            {
                proc.Kill();
            }
            Console.WriteLine("Proses olduruldu");
        }
        else
        {
            Console.WriteLine("Process tapilmadi");
        }
    }

    else if (choose == 5)
    {
        Console.WriteLine("Qara siyahiya atmaq ucun prosesin adini daxil edin");
        string name = Console.ReadLine();
        var processes = Process.GetProcessesByName(name);
        if (processes.Length == 0)
        {
            Console.WriteLine("Bele bir proses tapilmadi amma qara siyahiya elave edildi");
            blackList.Add(name);
        }

        else if (!blackList.Contains(name))
        {
            Console.WriteLine("Bu proses qara siyahiya elave edildi.");
            blackList.Add(name);

            foreach (var proc in processes)
            {
                proc.Kill();
            }
        }
        else
        {
            Console.WriteLine("Bu proses qara siyahida var onsuz");

        }
    }

    else if (choose == 6)
    {
        Console.WriteLine("Prosesin adini daxil edin");
        string name = Console.ReadLine();
        var processes = Process.GetProcessesByName(name);
        if (blackList.Contains(name))
        {
            blackList.Remove(name);
            Console.WriteLine("bu proses qara siyahidan cixarildi");
        }
        else
        {
            Console.WriteLine("Qara siyahida bele bir proses yoxdur");
        }


    }

    else if (choose == 7)
    {
        break;
    }
    else
    {
        Console.WriteLine("Dogru deger daxil edin zehmet olmasa");
    }
}

