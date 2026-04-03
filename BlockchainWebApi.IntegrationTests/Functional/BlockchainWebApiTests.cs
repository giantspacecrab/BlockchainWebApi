using BlockchainWebApi.DTO;
using System.Net.Http.Json;

namespace BlockchainWebApi.IntegrationTests.Functional
{

    public class BlockchainApiTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public BlockchainApiTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Fetch_ReturnsOk()
        {
            var response = await _client.PostAsync("/api/blockchain/eth/fetch", null);

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            Assert.NotNull(content);
        }

        [Fact]
        public async Task GetHistory_ReturnsData()
        {
            await _client.PostAsync("/api/blockchain/eth/fetch", null);

            var response = await _client.GetAsync("/api/blockchain/eth/history");

            response.EnsureSuccessStatusCode();

            var data = await response.Content.ReadFromJsonAsync<List<BlockchainResponseDto>>();

            Assert.NotNull(data);
            Assert.NotEmpty(data);
        }

        [Fact]
        public async Task Fetch_Invalid_Blockchain_ReturnsBadRequest()
        {
            var response = await _client.PostAsync("/api/blockchain/invalid/fetch", null);

            Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
