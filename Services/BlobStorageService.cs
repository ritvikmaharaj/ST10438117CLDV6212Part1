using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;
using Azure.Data.Tables;


public class BlobStorageService


{
    private readonly string _connectionString;
    private readonly string _containerName;



    public BlobStorageService(string connectionString, string containerName)
    {
        _connectionString = "DefaultEndpointsProtocol=https;AccountName=st10438117storage;AccountKey=07CSlXi3Gos+S+p+Gr/o1CCOX/ItZo4oqeXAwewcQPepZFHl4BDA/yBNA/sx3kKpjBQ9pLgE7aZs+AStRrn4+g==;EndpointSuffix=core.windows.net";
        _containerName = "abcretail";
    }

    public async Task<List<string>> FetchImageUrlsAsync()
    {
        var imageUrls = new List<string>();
        var containerClient = new BlobContainerClient("DefaultEndpointsProtocol=https;AccountName=st10438117storage;AccountKey=07CSlXi3Gos+S+p+Gr/o1CCOX/ItZo4oqeXAwewcQPepZFHl4BDA/yBNA/sx3kKpjBQ9pLgE7aZs+AStRrn4+g==;EndpointSuffix=core.windows.net", "abcretail");

        await foreach (BlobItem blobItem in containerClient.GetBlobsAsync())
        {
            var blobClient = containerClient.GetBlobClient(blobItem.Name);
            imageUrls.Add(blobClient.Uri.ToString());
        }

        return imageUrls;
    }

    public async Task UploadFileToBlobStorageAsync(IFormFile uploadedFile)
    {
        var containerClient = new BlobContainerClient("DefaultEndpointsProtocol=https;AccountName=st10438117storage;AccountKey=07CSlXi3Gos+S+p+Gr/o1CCOX/ItZo4oqeXAwewcQPepZFHl4BDA/yBNA/sx3kKpjBQ9pLgE7aZs+AStRrn4+g==;EndpointSuffix=core.windows.net", "abcretail");
        await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

        var blobClient = containerClient.GetBlobClient(uploadedFile.FileName);

        using (var stream = uploadedFile.OpenReadStream())
        {
            await blobClient.UploadAsync(stream, true);
        }
    }
    public string GetBlobUrl(string fileName)
    {
        var containerClient = new BlobContainerClient(_connectionString, _containerName);
        var blobClient = containerClient.GetBlobClient(fileName);
        return blobClient.Uri.ToString();
    }

}


