// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Server.Bson;

using MongoDB.Bson;
using MongoDB.Driver;
using Underwire.Core.Extensions;

public static class BsonElementExtensions
{
    public static BsonElement SelectElement(this BsonDocument document, string path)
    {
        List<string> pathTokens = path.Split('.').ToList();

        IEnumerable<BsonElement> currentElements = document.Elements;
        BsonElement bsonElement = new BsonElement();
        foreach (string token in pathTokens)
        {
            bsonElement = currentElements.FirstOrDefault(e => e.Name == token);
            if (bsonElement == default(BsonElement))
            {
                return bsonElement;
            }
            if (bsonElement.Value.IsBsonDocument)
            {
                currentElements = bsonElement.Value.AsBsonDocument.Elements;
            }
        }

        return bsonElement;
    }

    public static BsonDocument RemoveElements(this BsonDocument document, List<string> paths)
    {
        foreach (var path in paths)
            document.RemoveElement(path);
        return document;
    }

    public static BsonDocument RemoveElement(this BsonDocument document, string path)
    {
        List<string> tokens = path.Split('.').ToList();
        string last = tokens.Last();
        tokens.RemoveAt(tokens.Count - 1);
        string parentPath = tokens.StringJoin(".");

        BsonElement parent = document.SelectElement(parentPath);
        if (parent != default(BsonElement) &&
            parent.Value.IsBsonDocument)
        {
            parent.Value.AsBsonDocument.Remove(last);
        }

        return document;
    }
}
