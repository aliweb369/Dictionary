
public class Program()
{
    static void Main()
    {   // navn hilsen og alder med dager. 
        var nameDaysGreetingAndAgeDictionary = new Dictionary<string, (string greeting, int age)>()
        {
            ["Per Åge"] = ("ny dag ny muligheter", 30),
            ["Åge per"] = ("tirsdager er mine dager", 31),
            ["Lisa Maria"] = ("Dette er min dag", 32),
            ["Marius"] = ("Oioioi for en lang uke", 33),
            ["Magne Ola"] = ("Fredag er min dag yipii", 34),

        };
        // daglig melding ut ifra hvilken dag det er. 
        var dailyGreetings = new Dictionary<DayOfWeek, string>()
        {
            [DayOfWeek.Monday] = "ny dag nye muligheter!",
            [DayOfWeek.Thursday] = "tirsdager er mine dager!",
            [DayOfWeek.Wednesday] = "dette er min dag!",
            [DayOfWeek.Thursday] = "oioioi for en lang uke!",
            [DayOfWeek.Friday] = " fredag idag i morgen er det helg yipii!",
        };

        Console.WriteLine("Hvem vil du hilse til?");
        var input = Console.ReadLine() ?? "";

        // tid og dato
        DateTime now = DateTime.Now;
        int time = now.Hour;
        DayOfWeek day = now.DayOfWeek;
        // hilsning
        string timeGreeting;
        if (time < 12)
            timeGreeting = "god morgen";
        else if (time < 18)
            timeGreeting = "god ettermidag";
        else
            timeGreeting = "god kveld";


        DayOfWeek today = DateTime.Now.DayOfWeek;
        // den skriver ut hilsen,dag,alder,tid og dato. 
        if (nameDaysGreetingAndAgeDictionary.TryGetValue(input, out (string greeting, int age) value))
        {
            Console.WriteLine(timeGreeting);
            Console.WriteLine($"Today is {today}.");
            //Console.WriteLine(value.greeting);
            //Console.WriteLine(value.day);
            Console.WriteLine(value.age);
            Console.WriteLine(DateTime.Now);

        }

        // denne skriver ut melding. 
        if (dailyGreetings.TryGetValue(today, out string? todayGreeting))
        {
            Console.WriteLine(todayGreeting);
        }
        // vis du skriver feil navn denne meldingen dukker opp. 
        else
        {
            Console.WriteLine("Ikke gyldig navn!");
        }
    }
}

