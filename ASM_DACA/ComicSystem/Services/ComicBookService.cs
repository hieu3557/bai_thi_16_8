// Services/ComicBookService.cs
using ComicSystem.DataAccess;
using ComicSystem.Models;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ComicSystem.Services
{
    public class ComicBookService : IComicBookService
    {
        private readonly IMongoCollection<ComicBook> _comicBooks;
        private readonly ICounterService _counterService;

        public ComicBookService(MongoDBContext context, ICounterService counterService)
        {
            _comicBooks = context.ComicBooks;
            _counterService = counterService;
        }

        public async Task<List<ComicBook>> GetAllAsync()
        {
            return await _comicBooks.Find(_ => true).ToListAsync();
        }

        public async Task<ComicBook> GetByIdAsync(string id)
        {
            return await _comicBooks.Find(book => book.Id == id).FirstOrDefaultAsync();
        }

        public async Task<ComicBook> CreateAsync(ComicBook comicBook)
        {
            comicBook.ComicBookId = await _counterService.GetNextCounterValueAsync("ComicBookId");
            await _comicBooks.InsertOneAsync(comicBook);
            return comicBook;
        }

        public async Task UpdateAsync(string id, ComicBook comicBook)
        {
            await _comicBooks.ReplaceOneAsync(book => book.Id == id, comicBook);
        }

        public async Task DeleteAsync(string id)
        {
            await _comicBooks.DeleteOneAsync(book => book.Id == id);
        }
    }
}