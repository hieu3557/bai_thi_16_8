// Services/CustomerService.cs
using ComicSystem.DataAccess;
using ComicSystem.Models;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ComicSystem.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IMongoCollection<Customer> _customers;
        private readonly ICounterService _counterService;

        public CustomerService(MongoDBContext context, ICounterService counterService)
        {
            _customers = context.Customers;
            _counterService = counterService;
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            return await _customers.Find(_ => true).ToListAsync();
        }

        public async Task<Customer> GetByIdAsync(string id)
        {
            return await _customers.Find(c => c.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Customer> CreateAsync(Customer customer)
        {
            customer.CustomerId = await _counterService.GetNextCounterValueAsync("CustomerId");
            await _customers.InsertOneAsync(customer);
            return customer;
        }

        public async Task UpdateAsync(string id, Customer customer)
        {
            await _customers.ReplaceOneAsync(c => c.Id == id, customer);
        }

        public async Task DeleteAsync(string id)
        {
            await _customers.DeleteOneAsync(c => c.Id == id);
        }
    }
}