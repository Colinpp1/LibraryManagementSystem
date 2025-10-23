using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Infrastructure.Repositories
{
    public class InMemoryBookRepository : IBookRepository
    {
        private readonly List<Book> _books = new List<Book>();
        private int _nextId = 1;

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await Task.FromResult(_books.FirstOrDefault(b => b.Id == id));
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await Task.FromResult(_books.AsEnumerable());
        }

        public async Task AddAsync(Book book)
        {
            // Simulate auto-increment ID using reflection
            typeof(Book).GetProperty("Id").SetValue(book, _nextId++);
            _books.Add(book);
            await Task.CompletedTask;
        }

        public async Task<bool> RemoveAsync(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                _books.Remove(book);
                await Task.CompletedTask;
                return true;
            }
            return false;
        }
    }
}
