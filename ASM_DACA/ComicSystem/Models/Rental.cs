using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace ComicSystem.Models
{
    public class Rental
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public int RentalId { get; set; } // For compatibility with original schema

        [BsonRepresentation(BsonType.ObjectId)]
        public string CustomerId { get; set; }

        public DateTime RentalDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public string Status { get; set; } // "Pending", "Returned", etc.

        // References to RentalDetails
        public List<RentalDetail> RentalDetails { get; set; } = new List<RentalDetail>();

        // Navigation property (not stored in MongoDB)
        [BsonIgnore]
        public Customer Customer { get; set; }
    }
}