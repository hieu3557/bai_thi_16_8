using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ComicSystem.Models
{
    public class RentalDetail
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public int RentalDetailId { get; set; } // For compatibility with original schema

        [BsonRepresentation(BsonType.ObjectId)]
        public string RentalId { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string ComicBookId { get; set; }

        public int Quantity { get; set; }
        public decimal PricePerDay { get; set; }

        // Navigation property (not stored in MongoDB)
        [BsonIgnore]
        public ComicBook ComicBook { get; set; }
    }
}