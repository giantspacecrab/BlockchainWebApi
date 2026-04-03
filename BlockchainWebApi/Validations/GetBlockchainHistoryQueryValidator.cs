using BlockchainWebApi.Blockchain.Queries;
using BlockchainWebApi.Helpers;
using FluentValidation;

namespace BlockchainWebApi.Validations
{
    public class GetBlockchainHistoryQueryValidator : AbstractValidator<GetBlockchainHistoryQuery>
    {
        public GetBlockchainHistoryQueryValidator()
        {
            RuleFor(x => x.BlockchainName)
                .NotEmpty()
                .WithMessage("Blockchain name is required")
                .Must(BlockchainUrls.IsValid)
                .WithMessage("Invalid blockchain name");
        }
    }
}
