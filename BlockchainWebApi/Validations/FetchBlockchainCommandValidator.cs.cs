using BlockchainWebApi.Blockchain.Commands;
using BlockchainWebApi.Helpers;
using FluentValidation;

namespace BlockchainWebApi.Validations
{
    public class FetchBlockchainCommandValidator : AbstractValidator<FetchBlockchainCommand>
    {
        public FetchBlockchainCommandValidator()
        {
            RuleFor(x => x.BlockchainName)
                .NotEmpty()
                .WithMessage("Blockchain name is required")
                .Must(BlockchainUrls.IsValid)
                .WithMessage("Invalid blockchain name");
        }
    }
}
