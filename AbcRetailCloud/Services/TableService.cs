using Azure.Data.Tables;
using AbcRetailCloud.Models;

namespace AbcRetailCloud.Services
{
    public class TableService
    {
        private readonly TableClient _tableClient;

        public TableService(IConfiguration config)
        {
            var connection = config["AzureStorage:TableConnection"];
            var serviceClient = new TableServiceClient(connection);
            _tableClient = serviceClient.GetTableClient("CustomerTable");
            _tableClient.CreateIfNotExists();
        }

        public async Task AddCustomer(Customer customer)
        {
            customer.PartitionKey = "Customer"; // ✅ explicitly set
            customer.RowKey = Guid.NewGuid().ToString(); // ✅ unique row
            await _tableClient.AddEntityAsync(customer);
        }


        public async Task<List<Customer>> GetCustomers()
        {
            var customers = _tableClient
                .Query<Customer>(c => c.PartitionKey == "Customer")
                .ToList();

            return await Task.FromResult(customers);
        }


        public async Task AddProduct(Product product)
        {
            product.PartitionKey = "Product";
            product.RowKey = product.RowKey ?? Guid.NewGuid().ToString();
            product.IsVisibleToCustomer = true; // ✅ Always visible
            await _tableClient.AddEntityAsync(product);
        }


        public async Task<List<Product>> GetProducts()
        {
            var products = _tableClient.Query<Product>()
                .Where(p => p.PartitionKey == "Product")
                .ToList();

            return await Task.FromResult(products);
        }

        public async Task DeleteCustomer(string partitionKey, string rowKey)
        {
            await _tableClient.DeleteEntityAsync(partitionKey, rowKey);
        }



        public async Task DeleteProduct(string partitionKey, string rowKey)
        {
            await _tableClient.DeleteEntityAsync(partitionKey, rowKey);
        }

        public async Task<List<Product>> GetVisibleProducts()
        {
            var products = _tableClient.Query<Product>()
                .Where(p => p.PartitionKey == "Product" && p.IsVisibleToCustomer)
                .ToList();

            return await Task.FromResult(products);
        }




    }
}
