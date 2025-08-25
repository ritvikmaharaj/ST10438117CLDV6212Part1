using Azure;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using DesignerCloset.Models;
using System;
using System.IO;
using System.Threading.Tasks;

namespace DesignerCloset.Services
{
    public class FileStorageService
    {
        private readonly string _connectionString;
        private readonly string _fileShareName;

        public FileStorageService(string connectionString, string fileShareName)
        {
            _connectionString = connectionString ??
                throw new ArgumentNullException(nameof(connectionString));
            _fileShareName = fileShareName ??
                throw new ArgumentNullException(nameof(fileShareName));
        }

        public async Task UploadFileAsync(string directoryName, string fileName, Stream filestream)
        {
            try
            {
                var serviceClient = new ShareServiceClient(_connectionString);
                var shareClient = serviceClient.GetShareClient(_fileShareName);

                var directoryClient = shareClient.GetDirectoryClient(directoryName);
                await directoryClient.CreateIfNotExistsAsync();

                var fileClient = directoryClient.GetFileClient(fileName);

                await fileClient.CreateAsync(filestream.Length);
                await fileClient.UploadRangeAsync(new HttpRange(0, filestream.Length), filestream);

            }
            catch (Exception ex)
            {

                throw new Exception("Error uploading file:" + ex.Message, ex);
            }
        }
        public async Task<Stream> DownloadFileAsync(string directoryName, string fileName)
        {
            try
            {
                var serviceClient = new ShareServiceClient(_connectionString);

                var shareClient = serviceClient.GetShareClient(_fileShareName);

                var directoryClient = shareClient.GetDirectoryClient(directoryName);

                var fileClient = directoryClient.GetFileClient(fileName);

                var downloadInfo = await fileClient.DownloadAsync();

                return downloadInfo.Value.Content;
            }

            catch (Exception ex)
            {
                throw new Exception("Error uploading file:" + ex.Message, ex);
            }
        }

        public async Task<List<FileModel>> ListFilesAsync(string directoryName)
        {
            var fileModels = new List<FileModel>();
            try
            {
                var serviceClient = new ShareServiceClient(_connectionString);
                var shareClient = serviceClient.GetShareClient(_fileShareName);

                var directoryClient = shareClient.GetDirectoryClient(directoryName);
                await foreach (ShareFileItem item in
                    directoryClient.GetFilesAndDirectoriesAsync())
                {
                    if (!item.IsDirectory)
                    {
                        var fileClient = directoryClient.GetFileClient(item.Name);
                        var properties = await fileClient.GetPropertiesAsync();
                        fileModels.Add(new FileModel
                        {
                            Name = item.Name,
                            Size = properties.Value.ContentLength,
                            LastModified = properties.Value.LastModified,
                        });
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error uploading file:" + ex.Message, ex); 
            } return fileModels;
    }
    }
}



