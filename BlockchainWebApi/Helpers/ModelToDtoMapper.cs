using BlockchainWebApi.DTO;
using BlockchainWebApi.Models;

namespace BlockchainWebApi.Helpers
{
    public static class ModelToDtoMapper
    {
        public static BlockchainResponseDto ToDto(this BlockchainData data)
        {
            return new BlockchainResponseDto
            {
                BlockchainName = data.BlockchainName,
                RawJson = data.RawJson,
                CreatedAt = data.CreatedAt
            };
        }
    }
}
