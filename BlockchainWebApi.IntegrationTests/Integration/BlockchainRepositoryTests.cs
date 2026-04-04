using BlockchainWebApi.Data;
using BlockchainWebApi.Models;
using BlockchainWebApi.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BlockchainWebApi.IntegrationTests.Integration
{
    public class BlockchainRepositoryTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task AddAsync_SavesAndRetrievesData()
        {
            var context = GetDbContext();
            var repository = new BlockchainRepository(context);

            var data = new BlockchainData
            {
                BlockchainName = "ETH",
                RawJson = "{}",
                CreatedAt = DateTime.UtcNow
            };

            await repository.AddAsync(data);

            var result = await repository.GetByBlockchainAsync("ETH", 1, 10);

            Assert.Single(result);
            Assert.Equal("ETH", result.First().BlockchainName);
        }

        [Fact]
        public async Task GetByBlockchainAsync_ReturnsResultOrderedByCreatedAt()
        {
            var context = GetDbContext();
            var repository = new BlockchainRepository(context);

            var older = new BlockchainData
            {
                BlockchainName = "ETH",
                RawJson = "{}",
                CreatedAt = DateTime.UtcNow.AddMinutes(-5)
            };

            var newer = new BlockchainData
            {
                BlockchainName = "ETH",
                RawJson = "{}",
                CreatedAt = DateTime.UtcNow
            };

            await repository.AddAsync(older);
            await repository.AddAsync(newer);

            var result = await repository.GetByBlockchainAsync("ETH", 1, 10);

            Assert.Equal(2, result.Count);
            Assert.Equal(newer.CreatedAt, result.First().CreatedAt);
        }
    }
}