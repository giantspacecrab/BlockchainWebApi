using BlockchainWebApi.Helpers;
using BlockchainWebApi.Models;
using BlockchainWebApi.Repositories;
using BlockchainWebApi.Services;
using FluentValidation;


namespace BlockchainWebApi.Blockchain.Commands
{
    public class FetchBlockchainCommandHandler : IFetchBlockchainCommandHandler
    {
        private readonly IBlockchainRepository _repository;
        private readonly ILogger<FetchBlockchainCommandHandler> _logger;
        private readonly IHttpService _httpService;
        private readonly IValidator<FetchBlockchainCommand> _validator;

        public FetchBlockchainCommandHandler(IBlockchainRepository repository, 
            ILogger<FetchBlockchainCommandHandler> logger,
            IHttpService httpService,
            IValidator<FetchBlockchainCommand> validator)
        {
            _repository = repository;
            _logger = logger;
            _httpService = httpService;
            _validator = validator;
        }

        public async Task<BlockchainData> Handle(FetchBlockchainCommand command)
        {
            var validationResult = await _validator.ValidateAsync(command);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .Select(e => e.ErrorMessage);

                throw new ArgumentException(string.Join(", ", errors));
            }

            _logger.LogInformation($"Fetching data for {command.BlockchainName}");

            string url = BlockchainUrls.GetUrl(command.BlockchainName);


            var jsonResult = await _httpService.GetStringAsync(url);


            _logger.LogInformation("Received response from BlockCypher API");

            var data = new BlockchainData
            {
                BlockchainName = command.BlockchainName.ToUpper(),//store in db in Uppercase
                RawJson = jsonResult,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(data);

            _logger.LogInformation($"Added data to database for {command.BlockchainName}");
            return data;
        }
    }
}
