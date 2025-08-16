using ComicSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ComicSystem.Services
{
    public interface IComicBookService
    {
        Task<List<ComicBook>> GetAllAsync();
        Task<ComicBook> GetByIdAsync(string id);
        Task<ComicBook> CreateAsync(ComicBook comicBook);
        Task UpdateAsync(string id, ComicBook comicBook);
        Task DeleteAsync(string id);
    }
}