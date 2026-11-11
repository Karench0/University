namespace ArticleBuilder;
public interface IArticleBuilder
{
    void Reset();
    void BuildTitle(string title);
    void BuildAuthors(string authors);
    void BuildText(string text);
    void BuildHash(string hash);
    Article GetResult();
}
