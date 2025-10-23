using LibraryManagementSystem.Domain.Interfaces;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Application.Features.Commands
{
    public class RemoveBookCommandHandler : IRequestHandler<RemoveBookCommand, bool>
    {
        private readonly IBookRepository _bookRepository;

        public RemoveBookCommandHandler(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<bool> Handle(RemoveBookCommand request, CancellationToken cancellationToken)
        {
            return await _bookRepository.RemoveAsync(request.Id);
        }
    }
}
