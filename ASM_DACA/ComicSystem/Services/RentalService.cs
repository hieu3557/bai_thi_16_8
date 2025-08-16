// Services/RentalService.cs
using ComicSystem.DataAccess;
using ComicSystem.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ComicSystem.Services
{
    public class RentalService : IRentalService
    {
        private readonly IMongoCollection<Rental> _rentals;
        private readonly IMongoCollection<Customer> _customers;
        private readonly IMongoCollection<ComicBook> _comicBooks;
        private readonly ICounterService _counterService;

        public RentalService(
            MongoDBContext context,
            ICounterService counterService)
        {
            _rentals = context.Rentals;
            _customers = context.Customers;
            _comicBooks = context.ComicBooks;
            _counterService = counterService;
        }

        public async Task<List<Rental>> GetAllAsync()
        {
            return await _rentals.Find(_ => true).ToListAsync();
        }

        public async Task<Rental> GetByIdAsync(string id)
        {
            return await _rentals.Find(r => r.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Rental> CreateAsync(Rental rental)
        {
            rental.RentalId = await _counterService.GetNextCounterValueAsync("RentalId");

            // Set IDs for rental details
            foreach (var detail in rental.RentalDetails)
            {
                detail.RentalDetailId = await _counterService.GetNextCounterValueAsync("RentalDetailId");
                detail.RentalId = rental.Id;

                // Update comic book availability
                var comicBook = await _comicBooks.Find(b => b.Id == detail.ComicBookId).FirstOrDefaultAsync();
                if (comicBook != null)
                {
                    comicBook.IsAvailable = false;
                    await _comicBooks.ReplaceOneAsync(b => b.Id == comicBook.Id, comicBook);
                }
            }

            await _rentals.InsertOneAsync(rental);
            return rental;
        }

        public async Task UpdateAsync(string id, Rental rental)
        {
            await _rentals.ReplaceOneAsync(r => r.Id == id, rental);
        }

        public async Task DeleteAsync(string id)
        {
            var rental = await GetByIdAsync(id);
            if (rental != null)
            {
                // Update comic book availability
                foreach (var detail in rental.RentalDetails)
                {
                    var comicBook = await _comicBooks.Find(b => b.Id == detail.ComicBookId).FirstOrDefaultAsync();
                    if (comicBook != null)
                    {
                        comicBook.IsAvailable = true;
                        await _comicBooks.ReplaceOneAsync(b => b.Id == comicBook.Id, comicBook);
                    }
                }

                await _rentals.DeleteOneAsync(r => r.Id == id);
            }
        }

        public async Task<List<Rental>> GetRentalsBetweenDatesAsync(DateTime startDate, DateTime endDate)
        {
            // Normalize dates to start/end of day
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1).AddTicks(-1);

            var filter = Builders<Rental>.Filter.And(
                Builders<Rental>.Filter.Gte(r => r.RentalDate, startDate),
                Builders<Rental>.Filter.Lte(r => r.RentalDate, endDate)
            );

            return await _rentals.Find(filter).ToListAsync();
        }

        public async Task<List<Rental>> GetRentalsWithDetailsAsync()
        {
            var rentals = await _rentals.Find(_ => true).ToListAsync();

            foreach (var rental in rentals)
            {
                // Get customer details
                rental.Customer = await _customers.Find(c => c.Id == rental.CustomerId).FirstOrDefaultAsync();

                // Get comic book details for each rental detail
                foreach (var detail in rental.RentalDetails)
                {
                    detail.ComicBook = await _comicBooks.Find(b => b.Id == detail.ComicBookId).FirstOrDefaultAsync();
                }
            }

            return rentals;
        }
    }
}