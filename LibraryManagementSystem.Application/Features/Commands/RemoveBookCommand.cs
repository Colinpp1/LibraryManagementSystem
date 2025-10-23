using MediatR;

namespace LibraryManagementSystem.Application.Features.Commands
{
    public class RemoveBookCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
