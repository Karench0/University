namespace CinemaFactory;
public abstract class MediaFactory
{
    public abstract IAudioTrack CreateAudio(string film);
    public abstract ISubtitles CreateSubtitles(string film);
}
public class RussianFactory : MediaFactory
{
    public override IAudioTrack CreateAudio(string film) => new RussianAudio(film);
    public override ISubtitles CreateSubtitles(string film) => new RussianSubtitles(film);
}
public class EnglishFactory : MediaFactory
{
    public override IAudioTrack CreateAudio(string film) => new EnglishAudio(film);
    public override ISubtitles CreateSubtitles(string film) => new EnglishSubtitles(film);
}
