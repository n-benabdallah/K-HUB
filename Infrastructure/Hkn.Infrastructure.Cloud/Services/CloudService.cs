using Hkn.Infrastructure.Cloud.Exceptions;
using Microsoft.Graph;
using Microsoft.Graph.Drives.Item.Items.Item.CreateUploadSession;
using Microsoft.Graph.Models;

namespace Hkn.Infrastructure.Cloud.Services;

public class CloudService
{
    private readonly GraphServiceClient _graphClient;

    public CloudService(GraphServiceClient graphClient)
    {
        _graphClient = graphClient;
    }

    public async Task<Stream> GetCloudElementAsync(
        string driveId,
        string driveItemId,
        string? specificWantedFormat = null,
        CancellationToken cancellationToken = default)
    {
        var file = await _graphClient.Drives[driveId]
            .Items[driveItemId]
            .GetAsync(x =>
            {
                if (specificWantedFormat is not null)
                {
                    x.QueryParameters.Select = new string[] { "format", specificWantedFormat };
                }
            }, cancellationToken);

        if (file is null || file.Content is null)
        {
            throw new NotFoundElementException(driveItemId);
        }

        return new MemoryStream(file.Content);
    }

    public async Task<Stream> CreateCloudElementAsync(
        string driveId,
        string driveItemId,
        Stream stream,
        CancellationToken cancellationToken = default)
    {
        // https://learn.microsoft.com/en-us/graph/sdks/large-file-upload?tabs=csharp
        var uploadSession = await _graphClient.Drives[driveId]
            .Items[driveItemId]
            .CreateUploadSession
            .PostAsync(new CreateUploadSessionPostRequestBody
            {
                Item = new Microsoft.Graph.Models.DriveItemUploadableProperties
                {
                    Description = driveItemId,
                    Name = driveItemId,
                }
            }, config =>
            {
                config.Headers.Add("@microsoft.graph.conflictBehavior", "fail");
                config.Headers.Add("fileSize", stream.Length.ToString());
            }, cancellationToken);

        int maxSliceSize = 320 * 1024;
        var fileUploadTask = new LargeFileUploadTask<DriveItem>(
            uploadSession, stream, maxSliceSize, _graphClient.RequestAdapter);

        IProgress<long> progress = new Progress<long>(prog =>
        {
            Console.WriteLine($"Uploaded {prog} bytes of {stream.Length} bytes");
        });
            
        UploadResult<DriveItem>? uploadResult = await fileUploadTask.UploadAsync(progress,3, cancellationToken);

        return stream;
    }
}
