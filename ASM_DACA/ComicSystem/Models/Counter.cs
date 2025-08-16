using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ComicSystem.Models
{
    public class Counter
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string CounterName { get; set; }
        public int SequenceValue { get; set; }
    }
}