using Checks;
namespace CinemaFactory;
public static class SelfTests
{
    public static void Run()
    {
        foreach (string film in Rental.Films)
        {
            var rental = new Rental(film, "ru");
            Check.True(rental.Audio is RussianAudio && rental.Subtitles is RussianSubtitles, film+" ru семья");
            rental.SetAudioLanguage("en");
            Check.True(rental.Audio is EnglishAudio && rental.Subtitles is EnglishSubtitles, film+" en семья");
            rental.SetSubtitleLanguage("ru");
            Check.True(rental.Audio.Language == "ru" && rental.Subtitles.Language == "ru", "субтитры меняют аудио");
            rental.SelectFilm("Journey");
            Check.True(rental.Audio.FileName.StartsWith("Journey") && rental.Subtitles.FileName.StartsWith("Journey"), "смена фильма");
            Check.Throws<ArgumentException>(() => rental.SetAudioLanguage("de"), "неизвестный язык");
            Check.True(rental.Audio.Language == rental.Subtitles.Language, "ошибка не разрушает семью");
        }
        Check.Throws<ArgumentException>(() => new Rental("Unknown", "ru"), "неизвестный фильм");
    }
}
