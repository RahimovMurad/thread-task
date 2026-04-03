namespace task2
{
    internal class Program
    {

        static bool stopFile1 = false;
        static bool stopFile2 = false;

        static void Main(string[] args)
        {
            Console.WriteLine("1. Go to files ");
            Console.WriteLine("0. Exit ");


            var command = Console.ReadKey().Key;

            if (command == ConsoleKey.D1)
            {
                FilesMenu();
            }
            else if (command == ConsoleKey.D0)
            {
                Environment.Exit(0);
            }
        }

        static void FilesMenu()
        {
            Console.Clear();
            Console.WriteLine("File 1 (start ucun '1' yaz)");
            Console.WriteLine("File 2 (start ucun '2' yaz)\n");
            Console.WriteLine("Write s-1 for stop file 1");
            Console.WriteLine("Write s-2 for stop file 2");
            Console.WriteLine("Write stopall for stop both files");
            Console.WriteLine("Write exit to close\n");

            while (true)
            {
                string input = Console.ReadLine().ToLower();

                if (input == "1")
                {
                    stopFile1 = false;
                    Thread thread1 = new Thread(SaveFile1);
                    thread1.Start();
                }
                else if (input == "2")
                {
                    stopFile2 = false;
                    Thread thread2 = new Thread(SaveFile2);
                    thread2.Start();
                }
                else if (input == "s-1")
                {
                    stopFile1 = true;
                }
                else if (input == "s-2")
                {
                    stopFile2 = true;
                }
                else if (input == "stopall")
                {
                    stopFile1 = true;
                    stopFile2 = true;
                }
                else if (input == "exit")
                {
                    Environment.Exit(0);
                }
            }
        }


        static void SaveFile1()
        {
            Console.WriteLine("File 1 Data Saving ");
            for (int i = 0; i < 20; i++)
            {
                if (stopFile1)
                {
                    Console.WriteLine("File 1 Proses dayandirildi");
                    return;
                }

                Thread.Sleep(200);
                File.AppendAllText("Text1.txt", i.ToString() + "\n");
            }
            Console.WriteLine("File 1 All Data saved");
        }


        static void SaveFile2()
        {
            Console.WriteLine("File 2 Data Saving");
            for (int i = 0; i < 20; i++)
            {

                if (stopFile2)
                {
                    Console.WriteLine("File 2 Proses dayandirildi");
                    return;
                }

                Thread.Sleep(200);
                File.AppendAllText("Text2.txt", i.ToString() + "\n");
            }
            Console.WriteLine("File 2 All Data saved");
        }
    }
}