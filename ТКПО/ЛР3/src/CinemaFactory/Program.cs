using System.Text;
using CinemaFactory;
Console.OutputEncoding = Encoding.UTF8;
if (args.Contains("--test")) return Checks.Check.Run(SelfTests.Run);
var rental = new Rental("Orbit", "ru");
if (args.Contains("--interactive"))
{
    Console.WriteLine("Фильмы: Orbit, Journey, Ocean. Команды: film имя, audio ru/en, sub ru/en, exit");
    string? line;
    while ((line = Console.ReadLine()) != null && line != "exit")
    {
        string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        try
        {
            if (parts.Length != 2) throw new ArgumentException("Нужны команда и параметр.");
            if (parts[0] == "film") rental.SelectFilm(parts[1]);
            else if (parts[0] == "audio") rental.SetAudioLanguage(parts[1]);
            else if (parts[0] == "sub") rental.SetSubtitleLanguage(parts[1]);
            else throw new ArgumentException("Неизвестная команда.");
            Console.WriteLine(rental);
        }
        catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
    }
}
else
{
    Console.WriteLine(rental);
    rental.SetAudioLanguage("en"); Console.WriteLine("Смена аудио: " + rental);
    rental.SetSubtitleLanguage("ru"); Console.WriteLine("Смена субтитров: " + rental);
    rental.SelectFilm("Ocean"); Console.WriteLine(rental);
}
return 0;
