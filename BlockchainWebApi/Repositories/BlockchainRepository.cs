using BlockchainWebApi.Data;
using BlockchainWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BlockchainWebApi.Repositories
{
    public class BlockchainRepository : IBlockchainRepository
    {
        private readonly AppDbContext _context;

        public BlockchainRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(BlockchainData data)
        {
            _context.BlockchainData.Add(data);
            await _context.SaveChangesAsync();
        }

        public async Task<List<BlockchainData>> GetByBlockchainAsync(string blockchainName,               
            int page, int pageSize)
        {
            return await _context.BlockchainData
                .Where(x => x.BlockchainName == blockchainName)
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
