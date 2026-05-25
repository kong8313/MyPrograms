using System.IO;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Infrastructure;

public class FileResponseProvider
{
    private readonly TimeService _timeService;

    public FileResponseProvider(TimeService timeService)
    {
        _timeService = timeService;
    }

    public async Task<FileStreamResult> GetExcelFileResponse(int companyId, Stream fileStream, string namePrefix)
    {
        var currentDate = await _timeService.GetCurrentLocalDateTime(companyId);
        var fileName = $"{namePrefix}_{currentDate.ToString("yyyy'-'MM'-'dd'T'HH'-'mm'-'ss")}.xlsx";

        fileStream.Seek(0, SeekOrigin.Begin);
        return new FileStreamResult(fileStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet") {
            FileDownloadName = fileName
        };
    }
}