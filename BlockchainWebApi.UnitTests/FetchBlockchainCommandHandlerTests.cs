using BlockchainWebApi.Blockchain.Commands;
using BlockchainWebApi.Models;
using BlockchainWebApi.Repositories;
using BlockchainWebApi.Services;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using Moq;

namespace BlockchainWebApi.Tests
{
    public class FetchBlockchainCommandHandlerTests
    {
        [Fact]
        public async Task Handle_SavesData_ReturnsResult()
        {
            var mockRepository = new Mock<IBlockchainRepository>();
            var mockHttp = new Mock<IHttpService>();
            var mockLogger = new Mock<ILogger<FetchBlockchainCommandHandler>>();
            var mockValidator = new Mock<IValidator<FetchBlockchainCommand>>();

            mockValidator
                .Setup(v => v.ValidateAsync(It.IsAny<FetchBlockchainCommand>(), default))
                .ReturnsAsync(new ValidationResult());

            var fakeJson = """
                { "name": "ETH.main" }
                """;

            mockHttp
                .Setup(x => x.GetStringAsync(It.IsAny<string>()))
                .ReturnsAsync(fakeJson);

            var handler = new FetchBlockchainCommandHandler(
                mockRepository.Object,
                mockLogger.Object,
                mockHttp.Object,
                mockValidator.Object);

            var command = new FetchBlockchainCommand { BlockchainName = "eth" };


            var result = await handler.Handle(command);

            Assert.NotNull(result);
            Assert.Equal(result.RawJson, fakeJson);

            mockRepository.Verify(x => x.AddAsync(It.IsAny<BlockchainData>()), Times.Once);
        }

        [Fact]
        public async Task Handle_HttpFails_ThrowsException()
        {
            var mockRepository = new Mock<IBlockchainRepository>();
            var mockHttp = new Mock<IHttpService>();
            var mockLogger = new Mock<ILogger<FetchBlockchainCommandHandler>>();
            var mockValidator = new Mock<IValidator<FetchBlockchainCommand>>();

            mockValidator
                .Setup(v => v.ValidateAsync(It.IsAny<FetchBlockchainCommand>(), default))
                .ReturnsAsync(new ValidationResult());

            mockHttp
                .Setup(x => x.GetStringAsync(It.IsAny<string>()))
                .ThrowsAsync(new Exception("HTTP failed"));

            var handler = new FetchBlockchainCommandHandler(
                mockRepository.Object,
                mockLogger.Object,
                mockHttp.Object,
                mockValidator.Object);

            var command = new FetchBlockchainCommand
            {
                BlockchainName = "eth"
            };

            Func<Task> act = async () => await handler.Handle(command);

            var exception = await Assert.ThrowsAsync<Exception>(act);
            Assert.Equal("HTTP failed", exception.Message);

            mockRepository.Verify(x => x.AddAsync(It.IsAny<BlockchainData>()), Times.Never);
        }

        [Fact]
        public async Task Handle_RepositoryFails_ThrowsException()
        {
            var mockRepository = new Mock<IBlockchainRepository>();
            var mockHttp = new Mock<IHttpService>();
            var mockLogger = new Mock<ILogger<FetchBlockchainCommandHandler>>();
            var mockValidator = new Mock<IValidator<FetchBlockchainCommand>>();

            mockValidator
                .Setup(v => v.ValidateAsync(It.IsAny<FetchBlockchainCommand>(), default))
                .ReturnsAsync(new ValidationResult());

            var fakeJson = """
                { "name": "ETH.main" }
                """;

            mockHttp
                .Setup(x => x.GetStringAsync(It.IsAny<string>()))
                .ReturnsAsync(fakeJson);

            mockRepository
                .Setup(x => x.AddAsync(It.IsAny<BlockchainData>()))
                .ThrowsAsync(new Exception("DB failed"));

            var handler = new FetchBlockchainCommandHandler(
                mockRepository.Object,
                mockLogger.Object,
                mockHttp.Object,
                mockValidator.Object);

            var command = new FetchBlockchainCommand
            {
                BlockchainName = "eth"
            };

            Func<Task> act = async () => await handler.Handle(command);

            var exception = await Assert.ThrowsAsync<Exception>(act);
            Assert.Equal("DB failed", exception.Message);
        }
    

    
        [Fact]
        public async Task Handle_InvalidCommand_ThrowsArgumentException()
        {
            var mockRepository = new Mock<IBlockchainRepository>();
            var mockHttp = new Mock<IHttpService>();
            var mockLogger = new Mock<ILogger<FetchBlockchainCommandHandler>>();
            var mockValidator = new Mock<IValidator<FetchBlockchainCommand>>();

            mockValidator
                .Setup(v => v.ValidateAsync(It.IsAny<FetchBlockchainCommand>(), default))
                .ReturnsAsync(new ValidationResult(new[]{
                    new ValidationFailure("BlockchainName", "Invalid blockchain")
                }));

            var handler = new FetchBlockchainCommandHandler(
                mockRepository.Object,
                mockLogger.Object,
                mockHttp.Object,
                mockValidator.Object);

            var command = new FetchBlockchainCommand
            {
                BlockchainName = "invalid"
            };

            var act = async () => await handler.Handle(command);

            await Assert.ThrowsAsync<ArgumentException>(act);

            mockRepository.Verify(x => x.AddAsync(It.IsAny<BlockchainData>()), Times.Never);
        } 
    }
    
}