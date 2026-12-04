using Aya.Contract.Models;
using Aya.Contract.Services;
using Gaia.Models;
using Gaia.Services;
using Inanna.Services;

namespace Cai.Services;

public interface IFileSystemUiService
    : IUiService<AyaGetRequest, AyaPostRequest, AyaGetResponse, AyaPostResponse>;

public sealed class FileSystemUiService(
    IFileSystemHttpService fileSystemHttpService,
    IFileSystemDbService fileSystemDbService,
    IFileSystemUiCache uiCache,
    INavigator navigator,
    string serviceName,
    IStatusBarService statusBarService,
    IInannaViewModelFactory factory
)
    : UiService<
        AyaGetRequest,
        AyaPostRequest,
        AyaGetResponse,
        AyaPostResponse,
        IFileSystemHttpService,
        IFileSystemDbService,
        IFileSystemUiCache
    >(
        fileSystemHttpService,
        fileSystemDbService,
        uiCache,
        navigator,
        serviceName,
        statusBarService,
        factory
    ),
        IFileSystemUiService
{
    protected override async ValueTask<Result> RefreshServiceCore(CancellationToken ct)
    {
        var request = new AyaGetRequest { IsGetFiles = true };
        var result = await DbService.GetAsync(request, ct);

        if (!result.TryGet(out var response, out var error))
        {
            return error;
        }

        await UiCache.UpdateAsync(response, ct);

        return Result.Ok;
    }
}
