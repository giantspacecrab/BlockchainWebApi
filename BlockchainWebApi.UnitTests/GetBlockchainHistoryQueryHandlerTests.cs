using BlockchainWebApi.Blockchain.Queries;
using BlockchainWebApi.Models;
using BlockchainWebApi.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Moq;

namespace BlockchainWebApi.UnitTests
{
    public class GetBlockchainHistoryQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ReturnsOrderedData()
        {
            var mockRepository = new Mock<IBlockchainRepository>();
            var mockValidator = new Mock<IValidator<GetBlockchainHistoryQuery>>();

            mockValidator
                .Setup(v => v.ValidateAsync(It.IsAny<GetBlockchainHistoryQuery>(), default))
                .ReturnsAsync(new ValidationResult());

            var data = new List<BlockchainData>
            {
                new BlockchainData { BlockchainName = "ETH", CreatedAt = DateTime.UtcNow.AddMinutes(-1) },
                new BlockchainData { BlockchainName = "ETH", CreatedAt = DateTime.UtcNow }
            };

            mockRepository
                .Setup(x => x.GetByBlockchainAsync("ETH", 1, 10))
                .ReturnsAsync(data);

            var handler = new GetBlockchainHistoryQueryHandler(
                mockRepository.Object,
                mockValidator.Object);

            var result = await handler.Handle(new GetBlockchainHistoryQuery
            {
                BlockchainName = "eth",
                Page = 1,
                PageSize = 10,
            });

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task Handle_InvalidQuery_ThrowsArgumentException()
        {
            var mockRepository = new Mock<IBlockchainRepository>();
            var mockValidator = new Mock<IValidator<GetBlockchainHistoryQuery>>();

            mockValidator
                .Setup(v => v.ValidateAsync(It.IsAny<GetBlockchainHistoryQuery>(), default))
                .ReturnsAsync(new ValidationResult(new[]
                {
                    new ValidationFailure("BlockchainName", "Invalid blockchain")
                }));

            var handler = new GetBlockchainHistoryQueryHandler(
                mockRepository.Object,
                mockValidator.Object);

            var query = new GetBlockchainHistoryQuery
            {
                BlockchainName = "invalid"
            };

            Func<Task> act = async () => await handler.Handle(query);

            await Assert.ThrowsAsync<ArgumentException>(act);

            mockRepository.Verify(
                x => x.GetByBlockchainAsync(
                    It.IsAny<string>(), 
                    It.IsAny<int>(),
                    It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public async Task Handle_InvalidPagination_ThrowsArgumentException()
        {
            var mockRepository = new Mock<IBlockchainRepository>();
            var mockValidator = new Mock<IValidator<GetBlockchainHistoryQuery>>();

            mockValidator
                .Setup(v => v.ValidateAsync(It.IsAny<GetBlockchainHistoryQuery>(), default))
                .ReturnsAsync(new ValidationResult(new[]
                {
            new ValidationFailure("Page", "Page must be greater than 0")
                }));

            var handler = new GetBlockchainHistoryQueryHandler(
                mockRepository.Object,
                mockValidator.Object);

            var query = new GetBlockchainHistoryQuery
            {
                BlockchainName = "eth",
                Page = -1,
                PageSize = 10
            };

            await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(query));

            mockRepository.Verify(
                x => x.GetByBlockchainAsync(
                    It.IsAny<string>(),
                    It.IsAny<int>(),
                    It.IsAny<int>()),
                Times.Never);
        }
    }
}
