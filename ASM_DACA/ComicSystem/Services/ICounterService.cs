// Services/ICounterService.cs
using System.Threading.Tasks;

namespace ComicSystem.Services
{
    public interface ICounterService
    {
        Task<int> GetNextCounterValueAsync(string counterName);
    }
}