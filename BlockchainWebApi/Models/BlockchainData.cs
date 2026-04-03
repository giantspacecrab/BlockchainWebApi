namespace BlockchainWebApi.Models
{
    public class BlockchainData
    {
        public int Id { get; set; }
        public string BlockchainName { get; set; }
        public string RawJson { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
