using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace ComicSystem.Models
{
    public class ComicBook
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public int ComicBookId { get; set; } // For compatibility with original schema
        public string Title { get; set; }
        public string Author { get; set; }
        public decimal PricePerDay { get; set; }
        public bool IsAvailable { get; set; } = true; // Added to track availability
    }
}
