using EcommerceAPI.Data;
using EcommerceAPI.DTO_s;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;


namespace EcommerceAPI.IntegrationTests
{
    [TestClass]
    public class ProductsControllerTests
    {
        private TestWebApplicationFactory _factory = null!;
        private HttpClient _client = null!;

        [TestInitialize]
        public void Setup()
        {
            _factory = new TestWebApplicationFactory();
            _client = _factory.CreateClient();   // starts the API

            // build tables + HasData seed (3 categories, 6 products)
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<EcommerceDbContext>();
            db.Database.EnsureCreated();
        }

        [TestCleanup]
        public void Cleanup()
        {
            _client.Dispose();
            _factory.Dispose();   // shuts API down, destroys the database
        }

        [TestMethod]
        public async Task GetById_ExistingProduct_ReturnsCategoryName()
        {
            var response = await _client.GetAsync("/api/products/1");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var product = await response.Content.ReadFromJsonAsync<ProductDto>();
            Assert.AreEqual("Running Shoes", product!.CategoryName);
        }

        [TestMethod]

        public async Task Update_NonExistentCategory_ReturnsNotFound()
        {
            var dto = new UpdateProductDto
            {
                ProductName = "UPDATED",
                CategoryId = 99
            };

            var response = await _client.PutAsJsonAsync("/api/products/1", dto);


            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [TestMethod]

        public async Task GetById_NonExistentId_Returns404()
        {
            var response = await _client.GetAsync("/api/products/111");

            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [TestMethod]
        public async Task GetById_NonNumericId_ReturnsBadRequest()
        {
            var response = await _client.GetAsync("/api/products/abc");
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
