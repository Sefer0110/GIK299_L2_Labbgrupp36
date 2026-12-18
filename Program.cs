namespace GIK299_L2_Labbgrupp36;

class Program
{
    static void Main(string[] args)
    {
        // Skapar objektet maj. Konstruktorn laddar in temperaturerna direkt.
        Temperaturmatning maj = new Temperaturmatning();

        // Menyn visas om och om igen tills användaren väljer 0.
        bool kor = true;
        while (kor)
        {
            Console.WriteLine();
            Console.WriteLine("=== Disas temperaturanalys för maj ===");
            Console.WriteLine("1. Visa alla temperaturer");
            Console.WriteLine("2. Visa medeltemperatur");
            Console.WriteLine("3. Visa högsta temperatur");
            Console.WriteLine("4. Visa lägsta temperatur");
            Console.WriteLine("5. Visa median");
            Console.WriteLine("6. Sortera temperaturer");
            Console.WriteLine("7. Visa dagar över en viss temperatur");
            Console.WriteLine("8. Visa en dag och dagarna runt den");
            Console.WriteLine("9. Visa vanligaste temperatur");
            Console.WriteLine("0. Avsluta");
            Console.Write("Välj: ");

            string val = Console.ReadLine() ?? "";
            Console.WriteLine();

            switch (val)
            {
                case "1":
                    maj.SkrivUtAlla();
                    break;

                case "2":
                    Console.WriteLine($"Medeltemperatur: {maj.BeraknaMedel():F1} grader");
                    break;

                case "3":
                    maj.SkrivUtHogsta();
                    break;

                case "4":
                    maj.SkrivUtLagsta();
                    break;

                case "5":
                    Console.WriteLine($"Median: {maj.BeraknaMedian():F1} grader");
                    break;

                case "6":
                    // User story 6: användaren väljer sorteringsordning.
                    Console.WriteLine("1. Stigande ordning");
                    Console.WriteLine("2. Fallande ordning");
                    Console.Write("Välj: ");
                    string ordning = Console.ReadLine() ?? "";

                    if (ordning == "1")
                    {
                        maj.SorteraTemperaturer(true);
                    }
                    else if (ordning == "2")
                    {
                        maj.SorteraTemperaturer(false);
                    }
                    else
                    {
                        Console.WriteLine("Ogiltigt val.");
                    }

                    break;

                case "7":
                    // User story 7: användaren anger ett tröskelvärde.
                    Console.Write("Ange en temperatur att filtrera över: ");
                    if (int.TryParse(Console.ReadLine(), out int grans))
                    {
                        maj.FiltreraTemperaturer(grans);
                    }
                    else
                    {
                        Console.WriteLine("Ogiltig temperatur.");
                    }

                    break;

                case "8":
                    // User story 8: frågar tills användaren skriver en giltig dag.
                    int valdDag;
                    Console.Write("Ange en dag i maj (1-31): ");
                    while (!int.TryParse(Console.ReadLine(), out valdDag) || valdDag < 1 || valdDag > 31)
                    {
                        Console.Write("Ogiltig dag. Ange ett tal mellan 1 och 31: ");
                    }

                    maj.SkrivUtDagMedGrannar(valdDag);
                    break;

                case "9":
                    maj.SkrivUtVanligaste();
                    break;

                case "0":
                    kor = false;
                    Console.WriteLine("Hej då!");
                    break;

                default:
                    Console.WriteLine("Ogiltigt val, välj ett tal mellan 0 och 9.");
                    break;
            }
        }
    }
}