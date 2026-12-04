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
        return Ok(clients);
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
                return NotFound(new { message = $"Không tìm thấy hồ sơ cho mã khách '{clientCode}'." });
            }

            return Ok(report);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
