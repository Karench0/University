using System.Xml.Linq;
namespace ArticleBuilder;
public class XmlArticleBuilder : IArticleBuilder
{
    private Article article = new();
    public void Reset() => article = new Article();
    public void BuildTitle(string title) => Add("title", title);
    public void BuildAuthors(string authors) => Add("authors", authors);
    public void BuildText(string text) => Add("text", text);
    public void BuildHash(string hash) => Add("sha256", hash);
    // XElement сам экранирует символы <, > и &.
    private void Add(string name, string value)
    {
        article.Document.Root!.Add(new XElement(name, value));
    }
    public Article GetResult() => article;
}
