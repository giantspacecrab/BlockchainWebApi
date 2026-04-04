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

            RuleFor(x => x.Page)
                .GreaterThan(0)
                .WithMessage("Page must be greater than 0");

            RuleFor(x => x.PageSize)
                .GreaterThan(0)
                .WithMessage("PageSize must be greater than 0")
                .LessThanOrEqualTo(100)
                .WithMessage("PageSize must not exceed 100");
        }
    }
}
