using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace ComicSystem.Models
{
    public class Customer
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public int CustomerId { get; set; } // For compatibility with original schema
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}