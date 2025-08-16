// Services/CounterService.cs
using ComicSystem.DataAccess;
using ComicSystem.Models;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace ComicSystem.Services
{
    public class CounterService : ICounterService
    {
        private readonly IMongoCollection<Counter> _counters;

        public CounterService(MongoDBContext context)
        {
            _counters = context.Counters;
        }

        public async Task<int> GetNextCounterValueAsync(string counterName)
        {
            var filter = Builders<Counter>.Filter.Eq(c => c.CounterName, counterName);
            var update = Builders<Counter>.Update.Inc(c => c.SequenceValue, 1);
            var options = new FindOneAndUpdateOptions<Counter>
            {
                ReturnDocument = ReturnDocument.After,
                IsUpsert = true // Create the counter if it doesn't exist
            };

            var counter = await _counters.FindOneAndUpdateAsync(filter, update, options);
            return counter.SequenceValue;
        }
    }
}