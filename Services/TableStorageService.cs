using Azure;
using Azure.Data.Tables;
using DesignerCloset.Models;

public class TableStorageService
{
    public readonly TableClient _tableClient;
    public readonly TableClient _CustomerTableClient;
    private readonly TableClient _ProductTableClient;
    private readonly TableClient _OrderTableClient;


    public TableStorageService(string connectionString)
    {
        _CustomerTableClient = new TableClient(connectionString, "Customer");
        _ProductTableClient = new TableClient(connectionString, "Product");

        _OrderTableClient = new TableClient(connectionString, "Order");
        _OrderTableClient.CreateIfNotExists();

    }
    public async Task<List<Product>> GetProductsAsync()
    {
        var products = new List<Product>();
        await foreach (var product in _ProductTableClient.QueryAsync<Product>())
        {
            products.Add(product);
        }
        return products;
    }
    public async Task AddOrderAsync(Order order)
    {
        await _OrderTableClient.AddEntityAsync(order);
    }


    public async Task<List<Customer>> GetCustomersAsync()
    {
        var customers = new List<Customer>();

        await foreach (var customer in _CustomerTableClient.QueryAsync<Customer>())
        {
            customers.Add(customer);
        }
        return customers;
    }

    public async Task AddCustomerAsync(Customer customer)
    {
        if (string.IsNullOrEmpty(customer.PartitionKey) || string.IsNullOrEmpty(customer.RowKey))
        {
            throw new ArgumentException("PartionKey and RowKey must be set");
        }
        try
        {
            await _CustomerTableClient.AddEntityAsync(customer);
        }
        catch (RequestFailedException ex)
        {
            throw new InvalidOperationException("Error adding entity to table storage", ex);
        }
    }

    public async Task DeleteCustomerAsync(string partitionKey, string rowKey)
    {
        await _CustomerTableClient.DeleteEntityAsync(partitionKey, rowKey);
    }


    public TableStorageService(string connectionString, string tableName)
    {
        _tableClient = new TableClient(connectionString, tableName);
        _tableClient.CreateIfNotExists();
    }

    public async Task UpsertImageMetadataAsync(ProductEntity metadata)
    {
        await _tableClient.UpsertEntityAsync(metadata);
    }

    public async Task<List<ProductEntity>> GetAllMetadataAsync()
    {
        var results = new List<ProductEntity>();
        await foreach (var entity in _tableClient.QueryAsync<ProductEntity>())
        {
            results.Add(entity);
        }
        return results;
    }
}


public class ProductEntity : ITableEntity
{
    public string PartitionKey { get; set; }  
    public string RowKey { get; set; }      

    public string FileName { get; set; }
    public string BlobUrl { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public double Price { get; set; }
    public DateTimeOffset UploadDate { get; set; }

    public ETag ETag { get; set; }
    public DateTimeOffset? Timestamp { get; set; }
}
