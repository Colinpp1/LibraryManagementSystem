using LibraryManagementSystem.Application.Features.Commands;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using Moq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace LibraryManagementSystem.Tests.Features.Commands
{
    public class AddBookCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ValidCommand_ReturnsBookDto()
        {
            // Arrange
            var mockRepo = new Mock<IBookRepository>();
            mockRepo.Setup(repo => repo.AddAsync(It.IsAny<Book>()))
                    .Returns(Task.CompletedTask);
            
            var handler = new AddBookCommandHandler(mockRepo.Object);
            var command = new AddBookCommand
            {
                Title = "Test Book",
                Author = "Test Author",
                ISBN = "1234567890",
                PublicationYear = 2020
            };

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(command.Title, result.Title);
            Assert.Equal(command.Author, result.Author);
            Assert.Equal(command.ISBN, result.ISBN);
            Assert.Equal(command.PublicationYear, result.PublicationYear);
            mockRepo.Verify(repo => repo.AddAsync(It.Is<Book>(b => 
                b.Title == command.Title && 
                b.Author == command.Author && 
                b.ISBN == command.ISBN && 
                b.PublicationYear == command.PublicationYear)), Times.Once);
        }
    }
}
