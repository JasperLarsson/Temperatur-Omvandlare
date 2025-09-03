namespace Temperatur_Omvandlare
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                // Här väljer användaren vilken typ av temperatur de vill ska konverteras från celsius.
                Console.WriteLine("Välj: \nOfficiella:\nF - Farenheit\nK - Kelvin\nR - Rankine\nDe - Delisle\nN - Newton\nRe - Réaumur\nRo - Rømer\n\nInofficiella:\nJ - Jasper\n\n");
                string val = Console.ReadLine().ToUpper();

                Console.WriteLine("Skriv temperaturen i Celsius.");
                Double.TryParse(Console.ReadLine(), out double Celsius);

                // Regissera användaren till en av casen beroende på vilken typ av temperatur de valde.
                switch (val)
                {
                    case "F":
                        Console.WriteLine("Celsius * 1.8 + 32");
                        double Fahrenheit = Celsius * 1.8 + 32;
                        Console.WriteLine($"{Celsius}°C = {Fahrenheit}°F");
                        break;

                    case "K":
                        Console.WriteLine("Celsius + 273.15");
                        double Kelvin = Celsius + 273.15;
                        Console.WriteLine($"{Celsius}°C = {Kelvin}°K");
                        break;

                    case "R":
                        Console.WriteLine("(Celsius + 273.15) * 9 / 5");
                        double Rankine = (Celsius + 273.15) * 9 / 5;
                        Console.WriteLine($"{Celsius}°C = {Rankine}°R");
                        break;

                    case "De":
                        Console.WriteLine("(100 - Celsius) * 3 / 2");
                        double Delisle = (100 - Celsius) * 3 / 2;
                        Console.WriteLine($"{Celsius}°C = {Delisle}°De");
                        break;

                    case "N":
                        Console.WriteLine("Celsius * 33 / 100");
                        double Newton = Celsius * 33 / 100;
                        Console.WriteLine($"{Celsius}°C = {Newton}°N");
                        break;

                    case "RE":
                        Console.WriteLine("Celsius * 4 / 5;");
                        double Réaumur = Celsius * 4 / 5;
                        Console.WriteLine($"{Celsius}°C = {Réaumur}°Ré");
                        break;

                    case "RO":
                        Console.WriteLine("Celsius * 21 / 40 + 7.5");
                        double Rømer = Celsius * 21 / 40 + 7.5;
                        Console.WriteLine($"{Celsius}°C = {Rømer}°Rø");
                        break;

                    case "J":
                        Console.WriteLine("double Jasper = Celsius / -273.15;");
                        double Jasper = Celsius / -273.15;
                        Console.WriteLine($"{Celsius}°C = {Jasper}°J");
                        break;

                    default:
                        Console.WriteLine("Du valde inte en av inställningarna!");
                        break;
                }
                Console.WriteLine("\n");
            }
        }
    }
}
