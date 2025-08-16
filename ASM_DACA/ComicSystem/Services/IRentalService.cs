using ComicSystem.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ComicSystem.Services
{
    public interface IRentalService
    {
        Task<List<Rental>> GetAllAsync();
        Task<Rental> GetByIdAsync(string id);
        Task<Rental> CreateAsync(Rental rental);
        Task UpdateAsync(string id, Rental rental);
        Task DeleteAsync(string id);
        Task<List<Rental>> GetRentalsBetweenDatesAsync(DateTime startDate, DateTime endDate);
        Task<List<Rental>> GetRentalsWithDetailsAsync();
    }
}