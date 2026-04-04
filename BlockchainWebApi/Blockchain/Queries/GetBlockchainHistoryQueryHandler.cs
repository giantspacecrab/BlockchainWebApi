using BlockchainWebApi.Models;
using BlockchainWebApi.Repositories;
using FluentValidation;

namespace BlockchainWebApi.Blockchain.Queries
{
    public class GetBlockchainHistoryQueryHandler : IGetBlockchainHistoryQueryHandler
    {
        private readonly IBlockchainRepository _repository;
        IValidator<GetBlockchainHistoryQuery> _validator;

        public GetBlockchainHistoryQueryHandler(IBlockchainRepository repository,
            IValidator<GetBlockchainHistoryQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<List<BlockchainData>> Handle(GetBlockchainHistoryQuery query)
        {
            var validationResult = await _validator.ValidateAsync(query);

            if (!validationResult.IsValid)
            {
                throw new ArgumentException(
                    string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage))
                );
            }

            return await _repository.GetByBlockchainAsync(query.BlockchainName.ToUpper(),
                query.Page, query.PageSize);
        }
    }
}
