using CTMEDTECH.api.Common;
using CTMEDTECH.api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CTMEDTECH.api.Controllers;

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

    [HttpGet("{clientCode}/doctor-review")]
    public async Task<IActionResult> GetDoctorReview(
        string clientCode,
        [FromQuery] DateOnly? sampleDate,
        CancellationToken cancellationToken)
    {
        var review = await labBatchService.GetDoctorReviewAsync(clientCode, sampleDate, cancellationToken);
        if (review is null)
        {
            return NotFound(ApiResponse.Fail($"Không tìm thấy hồ sơ cho mã khách '{clientCode}'."));
        }

        return Ok(ApiResponse.Ok(review, "Lấy thông tin kiểm duyệt bác sĩ thành công."));
    }

    [HttpPost("{clientCode}/approve")]
    public async Task<IActionResult> ApproveClient(
        string clientCode,
        [FromQuery] DateOnly? sampleDate,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await labBatchService.ApproveClientAsync(clientCode, sampleDate, cancellationToken);
            if (result is null)
            {
                return NotFound(ApiResponse.Fail($"Không tìm thấy hồ sơ cho mã khách '{clientCode}'."));
            }

            return Ok(ApiResponse.Ok(result, "Bác sĩ đã duyệt báo cáo."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse.Fail(ex.Message));
        }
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
