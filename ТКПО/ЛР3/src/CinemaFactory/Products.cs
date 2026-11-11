namespace CinemaFactory;
public interface IAudioTrack { string Language { get; } string FileName { get; } }
public interface ISubtitles { string Language { get; } string FileName { get; } }
public class RussianAudio : IAudioTrack
{
    public string Language => "ru";
    public string FileName { get; }
    public RussianAudio(string film) { FileName = film + ".ru.audio"; }
}
public class EnglishAudio : IAudioTrack
{
    public string Language => "en";
    public string FileName { get; }
    public EnglishAudio(string film) { FileName = film + ".en.audio"; }
}
public class RussianSubtitles : ISubtitles
{
    public string Language => "ru";
    public string FileName { get; }
    public RussianSubtitles(string film) { FileName = film + ".ru.srt"; }
}
public class EnglishSubtitles : ISubtitles
{
    public string Language => "en";
    public string FileName { get; }
    public EnglishSubtitles(string film) { FileName = film + ".en.srt"; }
}
