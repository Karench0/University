using System.Xml.Linq;
namespace ArticleBuilder;
// Product: готовый XML-документ статьи.
public class Article
{
    public XDocument Document { get; } = new(new XElement("article"));
    public void Save(string path) => Document.Save(path);
}
