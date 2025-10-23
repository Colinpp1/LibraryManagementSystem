using LibraryManagementSystem.Application.DTOs;
using MediatR;
using System.Collections.Generic;

namespace LibraryManagementSystem.Application.Features.Queries
{
    public class SearchBooksQuery : IRequest<IEnumerable<BookDto>>
    {
        public string? SearchTerm { get; set; }
    }
}
