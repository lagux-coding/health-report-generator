using CTMEDTECH.api.Common;
using CTMEDTECH.api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CTMEDTECH.api.Controllers;

[ApiController]
[Route("api/batches")]
public class BatchesController(ILabBatchService labBatchService) : ControllerBase
{
    [HttpPost("import")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> ImportCsv(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(ApiResponse.Fail("Vui lòng chọn tệp CSV hợp lệ để nhập."));
        }

        try
        {
            await using var stream = file.OpenReadStream();
            var result = await labBatchService.ImportCsvAsync(file.FileName, stream, cancellationToken);
            return Ok(ApiResponse.Ok(result, "Nhập tệp CSV thành công."));
        }
        catch (FormatException ex)
        {
            return BadRequest(ApiResponse.Fail(ex.Message));
        }
    }
}
