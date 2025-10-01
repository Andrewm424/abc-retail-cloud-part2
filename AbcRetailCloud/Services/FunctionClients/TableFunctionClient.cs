using System.Net.Http.Json;
using AbcRetailCloud.Models;

namespace AbcRetailCloud.Services.FunctionClients
{
    public class TableFunctionClient
    {
        private readonly HttpClient _http;

        public TableFunctionClient(HttpClient http)
        {
            _http = http;
        }

        public async Task AddCustomer(Customer customer)
        {
            var response = await _http.PostAsJsonAsync(
                "http://localhost:7245/api/InsertCustomer", customer);

            response.EnsureSuccessStatusCode();
        }

        public async Task<List<Customer>> GetCustomers()
        {
            var response = await _http.GetFromJsonAsync<List<Customer>>(
                "http://localhost:7245/api/GetCustomers");

            return response ?? new List<Customer>();
        }

        public async Task<List<Product>> GetProducts()
        {
            var response = await _http.GetFromJsonAsync<List<Product>>(
                "http://localhost:7245/api/GetProducts");

            return response ?? new List<Product>();
        }

        public async Task AddProduct(Product product)
        {
            var response = await _http.PostAsJsonAsync(
                "http://localhost:7245/api/InsertProduct", product);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteProduct(string rowKey)
        {
            var response = await _http.DeleteAsync(
                $"http://localhost:7245/api/DeleteProduct?rowKey={rowKey}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<List<Product>> GetVisibleProducts()
        {
            var response = await _http.GetFromJsonAsync<List<Product>>(
                "http://localhost:7245/api/GetVisibleProducts");

            return response ?? new List<Product>();
        }

        public async Task DeleteCustomer(string rowKey)
        {
            var response = await _http.DeleteAsync(
                $"http://localhost:7245/api/DeleteCustomer?rowKey={rowKey}");
            response.EnsureSuccessStatusCode();
        }



    }
}
