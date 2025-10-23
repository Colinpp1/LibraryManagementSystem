using LibraryManagementSystem.Application.Features.Commands;
using LibraryManagementSystem.Domain.Interfaces;
using Moq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace LibraryManagementSystem.Tests.Features.Commands
{
    public class RemoveBookCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ExistingBookId_ReturnsTrue()
        {
            // Arrange
            var mockRepo = new Mock<IBookRepository>();
            mockRepo.Setup(repo => repo.RemoveAsync(1))
                    .ReturnsAsync(true);
            
            var handler = new RemoveBookCommandHandler(mockRepo.Object);
            var command = new RemoveBookCommand { Id = 1 };

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result);
            mockRepo.Verify(repo => repo.RemoveAsync(1), Times.Once);
        }

        [Fact]
        public async Task Handle_NonExistingBookId_ReturnsFalse()
        {
            // Arrange
            var mockRepo = new Mock<IBookRepository>();
            mockRepo.Setup(repo => repo.RemoveAsync(1))
                    .ReturnsAsync(false);
            
            var handler = new RemoveBookCommandHandler(mockRepo.Object);
            var command = new RemoveBookCommand { Id = 1 };

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result);
            mockRepo.Verify(repo => repo.RemoveAsync(1), Times.Once);
        }
    }
}
