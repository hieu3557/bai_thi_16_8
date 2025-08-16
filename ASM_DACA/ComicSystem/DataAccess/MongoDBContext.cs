// DataAccess/MongoDBContext.cs
using ComicSystem.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ComicSystem.DataAccess
{
    public class MongoDBContext
    {
        private readonly IMongoDatabase _database;

        public MongoDBContext(IOptions<DatabaseSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            _database = client.GetDatabase(settings.Value.DatabaseName);
        }

        public IMongoCollection<Customer> Customers =>
            _database.GetCollection<Customer>("Customers");

        public IMongoCollection<ComicBook> ComicBooks =>
            _database.GetCollection<ComicBook>("ComicBooks");

        public IMongoCollection<Rental> Rentals =>
            _database.GetCollection<Rental>("Rentals");

        public IMongoCollection<Counter> Counters =>
            _database.GetCollection<Counter>("counters");

        // Create indexes for better performance
        public void CreateIndexes()
        {
            // Customer indexes
            var customerIndexKeysDefinition = Builders<Customer>.IndexKeys.Ascending(c => c.CustomerId);
            Customers.Indexes.CreateOne(new CreateIndexModel<Customer>(customerIndexKeysDefinition));

            // ComicBook indexes
            var comicBookIndexKeysDefinition = Builders<ComicBook>.IndexKeys.Ascending(b => b.ComicBookId);
            ComicBooks.Indexes.CreateOne(new CreateIndexModel<ComicBook>(comicBookIndexKeysDefinition));

            // Rental indexes
            var rentalIndexKeysDefinition = Builders<Rental>.IndexKeys.Ascending(r => r.RentalId);
            Rentals.Indexes.CreateOne(new CreateIndexModel<Rental>(rentalIndexKeysDefinition));

            // Date-based rental queries
            var rentalDateIndexKeysDefinition = Builders<Rental>.IndexKeys.Ascending(r => r.RentalDate);
            Rentals.Indexes.CreateOne(new CreateIndexModel<Rental>(rentalDateIndexKeysDefinition));

            // Customer lookup in rentals
            var customerLookupIndexKeysDefinition = Builders<Rental>.IndexKeys.Ascending(r => r.CustomerId);
            Rentals.Indexes.CreateOne(new CreateIndexModel<Rental>(customerLookupIndexKeysDefinition));
        }
    }
}