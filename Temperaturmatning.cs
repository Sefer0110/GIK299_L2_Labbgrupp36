namespace GIK299_L2_Labbgrupp36;

public class Temperaturmatning
{
    // Array med maj-temperaturerna. Plats 0 är 1 maj, plats 30 är 31 maj.
    private int[] temperaturer;

    // Konstruktorn fyller arrayen när ett nytt objekt skapas.
    public Temperaturmatning()
    {
        // Vi valde fasta värden så att vi kan räkna fram rätt svar för hand.
        // Vissa temperaturer finns på flera dagar med flit, för att testa
        // när flera dagar delar högsta, lägsta eller vanligaste värde.
        temperaturer = new int[]
        {
            8, 10, 12, 9, 11, 14, 15, 13, 12, 10,
            16, 18, 17, 15, 14, 19, 21, 20, 18, 16,
            22, 21, 19, 17, 20, 22, 18, 15, 13, 8,
            12
        };
    }

    // User story 1: skriver ut temperaturen för varje dag i maj.
    public void SkrivUtAlla()
    {
        Console.WriteLine("Temperaturer i maj:");
        for (int i = 0; i < temperaturer.Length; i++)
        {
            // i börjar på 0, men dagarna börjar på 1, därför i + 1
            Console.WriteLine($"  {i + 1} maj: {temperaturer[i]} grader");
        }
    }


    // User story 2: räknar ut medeltemperaturen för maj.
    public double BeraknaMedel()
    {
        int summa = 0;

        // Gå igenom alla temperaturer och lägg ihop dem
        for (int i = 0; i < temperaturer.Length; i++)
        {
            summa = summa + temperaturer[i];
        }

        // (double) behövs så att svaret får decimaler.
        return (double)summa / temperaturer.Length;
    }

    // User story 3: visar dagen/dagarna med högst temperatur.
    // Två loopar: först hitta högsta värdet, sen skriva ut alla dagar med det värdet.
    public void SkrivUtHogsta()
    {
        int hogsta = temperaturer[0];

        for (int i = 1; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] > hogsta)
            {
                hogsta = temperaturer[i];
            }
        }

        Console.WriteLine($"Högsta temperatur: {hogsta} grader, uppmätt:");
        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] == hogsta)
            {
                Console.WriteLine($"  {i + 1} maj");
            }
        }
    }

    // User story 4: visar dagen/dagarna med lägst temperatur.
    // Två loopar: först hitta lägsta värdet, sen skriva ut alla dagar med det värdet.
    public void SkrivUtLagsta()
    {
        int lagsta = temperaturer[0];

        for (int i = 1; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] < lagsta)
            {
                lagsta = temperaturer[i];
            }
        }

        Console.WriteLine($"Lägsta temperatur: {lagsta} grader, uppmätt:");
        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] == lagsta)
            {
                Console.WriteLine($"  {i + 1} maj");
            }
        }
    }

    // User story 5: räknar ut medianen.
    // Vi sorterar en kopia så att originalet behåller ordningen 1 till 31 maj.
    public double BeraknaMedian()
    {
        int[] kopia = new int[temperaturer.Length];

        // Kopierar varje temperatur en i taget till den nya arrayen
        for (int i = 0; i < temperaturer.Length; i++)
        {
            kopia[i] = temperaturer[i];
        }

        Array.Sort(kopia);

        int mitten = kopia.Length / 2;

        // Udda antal: ett värde i mitten. Jämnt antal: medel av de två i mitten.
        if (kopia.Length % 2 == 1)
        {
            return kopia[mitten];
        }
        else
        {
            return (kopia[mitten - 1] + kopia[mitten]) / 2.0;
        }
    }

    // User story 6: sorterar temperaturerna i stigande eller fallande ordning.
// Vi använder kopior för att behålla originalets datumordning.
    public void SorteraTemperaturer(bool stigande)
    {
        int[] kopia = new int[temperaturer.Length];
        int[] dagar = new int[temperaturer.Length];

        for (int i = 0; i < temperaturer.Length; i++)
        {
            kopia[i] = temperaturer[i];
            dagar[i] = i + 1;
        }

        // Sorterar temperaturerna och flyttar med tillhörande dagar.
        Array.Sort(kopia, dagar);

        // Vänder båda arrayerna om fallande ordning valts.
        if (!stigande)
        {
            Array.Reverse(kopia);
            Array.Reverse(dagar);
        }

        Console.WriteLine("Sorterade temperaturer:");

        for (int i = 0; i < kopia.Length; i++)
        {
            Console.WriteLine($"  {dagar[i]} maj: {kopia[i]} grader");
        }
    }

    // User story 7: visar dagar med temperatur över ett angivet värde.
    public void FiltreraTemperaturer(int grans)
    {
        Console.WriteLine($"Dagar med temperatur över {grans} grader:");

        bool hittad = false;

        // Går igenom originalarrayen för att behålla rätt datum.
        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] > grans)
            {
                Console.WriteLine($"  {i + 1} maj: {temperaturer[i]} grader");
                hittad = true;
            }
        }

        // Meddelar användaren om inga dagar uppfyller villkoret.
        if (!hittad)
        {
            Console.WriteLine("Inga dagar överstiger den angivna temperaturen.");
        }
    }

    // User story 8: visar vald dag och dagen före och efter.
    // 1 maj har ingen dag före och 31 maj har ingen dag efter.
    public void SkrivUtDagMedGrannar(int dag)
    {
        int index = dag - 1;

        if (index > 0)
        {
            Console.WriteLine($"  {dag - 1} maj: {temperaturer[index - 1]} grader");
        }
        else
        {
            Console.WriteLine("  Det finns ingen dag före 1 maj.");
        }

        Console.WriteLine($"  {dag} maj: {temperaturer[index]} grader (vald dag)");

        if (index < temperaturer.Length - 1)
        {
            Console.WriteLine($"  {dag + 1} maj: {temperaturer[index + 1]} grader");
        }
        else
        {
            Console.WriteLine("  Det finns ingen dag efter 31 maj.");
        }
    }

    // User story 9: visar den eller de vanligaste temperaturerna.
    // antal[i] sparar hur många dagar som har samma temperatur som dag i.
    public void SkrivUtVanligaste()
    {
        int[] antal = new int[temperaturer.Length];

        // Räknar för varje dag hur många dagar som har samma temperatur
        for (int i = 0; i < temperaturer.Length; i++)
        {
            for (int j = 0; j < temperaturer.Length; j++)
            {
                if (temperaturer[j] == temperaturer[i])
                {
                    antal[i]++;
                }
            }
        }

        // Hittar det högsta antalet
        int mest = 0;
        for (int i = 0; i < antal.Length; i++)
        {
            if (antal[i] > mest)
            {
                mest = antal[i];
            }
        }

        // Om högsta antalet är 1 finns inga dubbletter
        if (mest == 1)
        {
            Console.WriteLine("Ingen temperatur förekommer mer än en gång.");
            return;
        }

        Console.WriteLine($"Vanligaste temperatur (förekommer {mest} gånger):");
        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (antal[i] == mest)
            {
                // Kollar om samma temperatur redan skrivits ut tidigare
                bool redanUtskriven = false;
                for (int j = 0; j < i; j++)
                {
                    if (temperaturer[j] == temperaturer[i])
                    {
                        redanUtskriven = true;
                    }
                }

                if (!redanUtskriven)
                {
                    Console.WriteLine($"  {temperaturer[i]} grader");
                }
            }
        }
    }
}