using LibraryManagementSystem.Application.DTOs;
using LibraryManagementSystem.Domain.Interfaces;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Application.Features.Queries
{
    public class SearchBooksQueryHandler : IRequestHandler<SearchBooksQuery, IEnumerable<BookDto>>
    {
        private readonly IBookRepository _bookRepository;

        public SearchBooksQueryHandler(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<IEnumerable<BookDto>> Handle(SearchBooksQuery request, CancellationToken cancellationToken)
        {
            var books = await _bookRepository.GetAllAsync();
            var searchTerm = request.SearchTerm?.ToLowerInvariant();

            var filteredBooks = books
                .Where(b => string.IsNullOrEmpty(searchTerm) ||
                            b.Title.ToLowerInvariant().Contains(searchTerm) ||
                            b.Author.ToLowerInvariant().Contains(searchTerm) ||
                            b.ISBN.ToLowerInvariant().Contains(searchTerm))
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    ISBN = b.ISBN,
                    PublicationYear = b.PublicationYear
                });

            return filteredBooks;
        }
    }
}
