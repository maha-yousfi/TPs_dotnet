using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ASPCoreFirstApp.Models;

// Document MongoDB. Seuls MovieId et Rating sont toujours présents.
public class Review
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public int MovieId { get; set; }
    public int Rating { get; set; }

    [BsonIgnoreIfNull]
    public string? Comment { get; set; }

    [BsonIgnoreIfNull]
    public List<string>? Tags { get; set; }

    [BsonIgnoreIfNull]
    public string? Language { get; set; }

    [BsonIgnoreIfDefault]
    public bool IsSpoiler { get; set; }

    public DateTime CreatedAt { get; set; }

    // Récupère les champs non prévus par la classe au lieu de lever une exception.
    [BsonExtraElements]
    public BsonDocument? Extra { get; set; }
}
