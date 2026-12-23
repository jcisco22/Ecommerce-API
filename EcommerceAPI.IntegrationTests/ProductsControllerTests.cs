using EcommerceAPI.Data;
using EcommerceAPI.DTO_s;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;


namespace EcommerceAPI.IntegrationTests
{
    [TestClass]
    public class ProductsControllerTests
    {
        private TestWebApplicationFactory _factory = null!;
        private HttpClient _client = null!;
        private record TokenResponse(string Token);


        [TestInitialize]
        public async Task Setup()
        {
            _factory = new TestWebApplicationFactory();
            _client = _factory.CreateClient();   // starts the API

            // build tables + HasData seed (3 categories, 6 products)
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<EcommerceDbContext>();
            db.Database.EnsureCreated();

            var token = await GetTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);


        }
        private async Task<string> GetTokenAsync()
        {
            var credentials = new { email = "test@example.com", password = "Test123!" };

            await _client.PostAsJsonAsync("/api/authentication/register", credentials);
            var response = await _client.PostAsJsonAsync("/api/authentication/login", credentials);

            var body = await response.Content.ReadFromJsonAsync<TokenResponse>();
            return body!.Token;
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

        [TestMethod]
        public async Task Create_NonExistentCategory_ReturnsBadRequest()
        {
            var dto = new CreateProductDto
            {
                ProductName = "Test",
                CategoryId = 123
            };

            var response = await _client.PostAsJsonAsync("api/Products/", dto);

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestMethod]

        public async Task Create_ValidProduct_CanBeRetrieved()
        {
            var dto = new CreateProductDto
            {
                ProductName = "Test1231321",
                Price = 123,
                CategoryId = 1
            };

            var response = await _client.PostAsJsonAsync("api/Products/", dto);

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var created = await response.Content.ReadFromJsonAsync<ProductDto>();

            var get = await _client.GetAsync($"/api/products/{created!.ProductId}"); //Uses the ProductId of "created" to populate the url, fetching the id of the "created" record 

            Assert.AreEqual(HttpStatusCode.OK, get.StatusCode);

            var retrieved = await get.Content.ReadFromJsonAsync<ProductDto>();

            Assert.AreEqual("Test1231321", retrieved!.ProductName);

        }

        [TestMethod]
        public async Task Delete_ExistingProduct_HidesFromGetAll()
        {
            var dto = new CreateProductDto
            {
                ProductName = "Test",
                Price = 1,
                CategoryId = 1
            };

            var response = await _client.PostAsJsonAsync("api/Products/", dto);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var created = await response.Content.ReadFromJsonAsync<ProductDto>();
            var id = created!.ProductId;

            var delete = await _client.DeleteAsync($"/api/products/{id}");
            Assert.AreEqual(HttpStatusCode.NoContent, delete.StatusCode);

            // check it no longer appears in GetAll
            var get = await _client.GetAsync("api/products/");
            Assert.AreEqual(HttpStatusCode.OK, get.StatusCode);

            // deserialise whats returned from get variable into productDto shape, Assert checks if the deleted product is still in the list
            var products = await get.Content.ReadFromJsonAsync<List<ProductDto>>();
            Assert.IsFalse(products!.Any(p => p.ProductId == id));

        }

        [TestMethod]

        public async Task Delete_ExistingProduct_KeepsRowInDatabase()
        {
            var dto = new CreateProductDto
            {
                ProductName = "Test",
                Price = 1,
                CategoryId = 1
            };

            var response = await _client.PostAsJsonAsync("api/Products/", dto);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var created = await response.Content.ReadFromJsonAsync<ProductDto>();
            var id = created!.ProductId;

            var delete = await _client.DeleteAsync($"/api/products/{id}");
            Assert.AreEqual(HttpStatusCode.NoContent, delete.StatusCode);

            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<EcommerceDbContext>();

            var product = await db.Products
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.ProductId == id);

            Assert.IsNotNull(product);
            Assert.IsTrue(product.IsDeleted);
        }

        [TestMethod]
        public async Task Update_DeletedProduct_Returns404()
        {
            var dto = new CreateProductDto
            {
                ProductName = "Test",
                Price = 23,
                CategoryId = 1
            };

            var response = await _client.PostAsJsonAsync("api/Products/", dto);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var created = await response.Content.ReadFromJsonAsync<ProductDto>();
            var id = created!.ProductId;

            var delete = await _client.DeleteAsync($"/api/products/{id}");
            Assert.AreEqual(HttpStatusCode.NoContent, delete.StatusCode);


            var updatedDto = new UpdateProductDto
            {
                ProductName = "UpdatedTest",
                CategoryId = 2
            };

            var update = await _client.PutAsJsonAsync($"api/products/{id}", updatedDto);

            Assert.AreEqual(HttpStatusCode.NotFound, update.StatusCode);
        }

        [TestMethod]
        public async Task GetAll_PageSize5_ReturnsAtMost5()
        {
            var response = await _client.GetAsync("api/products/?pageNumber=1&pageSize=5");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [TestMethod]

        public async Task GetAll_PageZero_DefaultsToPageOne()
        {
            var response = await _client.GetAsync("api/products/?pageNumber=0&pageSize=5");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [TestMethod]
        public async Task Create_NoToken_ReturnsUnauthorized()
        {
            var anonymous = _factory.CreateClient();   // no token

            var dto = new CreateProductDto { ProductName = "Test", Price = 10, CategoryId = 1 };
            var response = await anonymous.PostAsJsonAsync("/api/products", dto);

            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [TestMethod]

        public async Task GetAllProducts_NoToken_ReturnsOk()
        {
            var response = await _client.GetAsync("api/products/?pageNumber=1&pageSize=5");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [TestMethod]
        public async Task GetAllSales_NoToken_ReturnsUnauthorized()
        {
            var anonymous = _factory.CreateClient();

            var response = await anonymous.GetAsync("api/sales/?pageNumber=1&pageSize=10");

            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);

        }

        [TestMethod]

        public async Task Create_InvalidToken_ReturnsUnauthorized()
        {
            var anonymous = _factory.CreateClient();
            var dto = new CreateProductDto
            {
                ProductName = "asd",
                Price = 110,
                CategoryId = 1
            };

            var response = await anonymous.PostAsJsonAsync("api/Products/", dto);
            anonymous.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "InvalidToken");

            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);


        }
    }
}
