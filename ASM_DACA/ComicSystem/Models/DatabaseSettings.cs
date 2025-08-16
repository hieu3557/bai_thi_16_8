// Models/DatabaseSettings.cs
namespace ComicSystem.Models
{
    public class DatabaseSettings
    {
        public string ConnectionString { get; set; } = "mongodb://localhost:27017";
        public string DatabaseName { get; set; } = "ComicSystem";
        public string CustomersCollectionName { get; set; } = "Customers";
        public string ComicBooksCollectionName { get; set; } = "ComicBooks";
        public string RentalsCollectionName { get; set; } = "Rentals";
    }
}