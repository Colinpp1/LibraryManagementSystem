using LibraryManagementSystem.Application.Features.Queries;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using Moq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace LibraryManagementSystem.Tests.Features.Queries
{
    public class GetBookByIdQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ExistingBookId_ReturnsBookDto()
        {
            // Arrange
            var mockRepo = new Mock<IBookRepository>();
            var book = new Book("Test Book", "Test Author", "1234567890", 2020);
            typeof(Book).GetProperty("Id").SetValue(book, 1);
            mockRepo.Setup(repo => repo.GetByIdAsync(1))
                    .ReturnsAsync(book);
            
            var handler = new GetBookByIdQueryHandler(mockRepo.Object);
            var query = new GetBookByIdQuery { Id = 1 };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(book.Id, result.Id);
            Assert.Equal(book.Title, result.Title);
            Assert.Equal(book.Author, result.Author);
            Assert.Equal(book.ISBN, result.ISBN);
            Assert.Equal(book.PublicationYear, result.PublicationYear);
        }

        [Fact]
        public async Task Handle_NonExistingBookId_ThrowsKeyNotFoundException()
        {
            // Arrange
            var mockRepo = new Mock<IBookRepository>();
            mockRepo.Setup(repo => repo.GetByIdAsync(1))
                    .ReturnsAsync((Book?)null);
            
            var handler = new GetBookByIdQueryHandler(mockRepo.Object);
            var query = new GetBookByIdQuery { Id = 1 };

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(query, CancellationToken.None));
        }
    }
}
