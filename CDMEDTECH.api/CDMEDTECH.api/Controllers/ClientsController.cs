using CDMEDTECH.api.Common;
using CDMEDTECH.api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CDMEDTECH.api.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController(ILabBatchService labBatchService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetClients(CancellationToken cancellationToken)
    {
        var clients = await labBatchService.GetLatestClientsAsync(cancellationToken);
        return Ok(ApiResponse.Ok(clients, "Lấy danh sách khách hàng thành công."));
    }

    [HttpGet("{clientCode}/report")]
    public async Task<IActionResult> GetClientReport(
        string clientCode,
        [FromQuery] DateOnly? sampleDate,
        CancellationToken cancellationToken)
    {
        try
        {
            var report = await labBatchService.GetClientReportAsync(clientCode, sampleDate, cancellationToken);
            if (report is null)
            {
                return NotFound(ApiResponse.Fail($"Không tìm thấy hồ sơ cho mã khách '{clientCode}'."));
            }

            return Ok(ApiResponse.Ok(report, "Lấy báo cáo khách hàng thành công."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse.Fail(ex.Message));
        }
    }
}
