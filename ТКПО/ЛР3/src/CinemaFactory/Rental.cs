namespace CinemaFactory;
public class Rental
{
    public static IReadOnlyList<string> Films { get; } =
        Array.AsReadOnly(new[] { "Orbit", "Journey", "Ocean" });
    public string Film { get; private set; }
    public IAudioTrack Audio { get; private set; } = null!;
    public ISubtitles Subtitles { get; private set; } = null!;
    public Rental(string film, string language)
    {
        if (!Films.Contains(film)) throw new ArgumentException("Нет такого фильма.");
        Film = film;
        SetLanguage(language);
    }
    public void SelectFilm(string film)
    {
        if (!Films.Contains(film)) throw new ArgumentException("Нет такого фильма.");
        Film = film;
        SetLanguage(Audio.Language);
    }
    public void SetAudioLanguage(string language) => SetLanguage(language);
    public void SetSubtitleLanguage(string language) => SetLanguage(language);
    // Любое изменение языка пересоздает сразу оба связанных продукта.
    private void SetLanguage(string language)
    {
        MediaFactory factory;
        if (language == "ru") factory = new RussianFactory();
        else if (language == "en") factory = new EnglishFactory();
        else throw new ArgumentException("Доступны языки ru и en.");
        Audio = factory.CreateAudio(Film);
        Subtitles = factory.CreateSubtitles(Film);
    }
    public override string ToString() =>
        $"{Film}: {Audio.FileName}; {Subtitles.FileName}";
}
