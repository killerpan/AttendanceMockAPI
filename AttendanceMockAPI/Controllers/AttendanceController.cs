using AttendanceMockAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceMockAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttendanceController : ControllerBase
{
    private readonly ILogger<AttendanceController> _logger;

    public AttendanceController(ILogger<AttendanceController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Obtiene registros de asistencia simulados para una empresa
    /// </summary>
    [HttpGet("company/{companyId}")]
    public ActionResult<AttendanceResponse> GetAttendance(
        int companyId,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        _logger.LogInformation("Generando asistencia simulada para empresa {CompanyId}", companyId);

        var start = startDate ?? DateTime.Now.AddDays(-30);
        var end = endDate ?? DateTime.Now;

        var mockData = GenerateMockAttendance(companyId, start, end);

        return Ok(new AttendanceResponse
        {
            Success = true,
            Message = "Datos simulados generados correctamente",
            Data = mockData,
            TotalRecords = mockData.Count
        });
    }

    /// <summary>
    /// Endpoint para que el sistema de liquidaciones consulte asistencia
    /// </summary>
    [HttpPost("query")]
    public ActionResult<AttendanceResponse> QueryAttendance([FromBody] AttendanceQueryRequest request)
    {
        _logger.LogInformation("Query de asistencia para empresa {CompanyId} desde {Start} hasta {End}",
            request.CompanyId, request.StartDate, request.EndDate);

        var mockData = GenerateMockAttendance(request.CompanyId, request.StartDate, request.EndDate);

        return Ok(new AttendanceResponse
        {
            Success = true,
            Message = $"Encontrados {mockData.Count} registros",
            Data = mockData,
            TotalRecords = mockData.Count
        });
    }

    /// <summary>
    /// Simula exportación en formato compatible con la API de integración
    /// </summary>
    [HttpGet("export/{companyId}")]
    public ActionResult<object> ExportForIntegration(int companyId)
    {
        var mockData = GenerateMockAttendance(companyId, DateTime.Now.AddDays(-7), DateTime.Now);

        // Formato compatible con AttendanceImportRequest
        var exportData = new
        {
            companyId = companyId,
            records = mockData.Select(m => new
            {
                employeeId = m.EmployeeId,
                employeeName = m.EmployeeName,
                date = m.Date,
                checkIn = m.CheckIn,
                checkOut = m.CheckOut,
                totalHours = m.TotalHours,
                overtimeHours = m.OvertimeHours,
                companyId = m.CompanyId
            }).ToList()
        };

        _logger.LogInformation("Exportando {Count} registros en formato de integración", exportData.records.Count);

        return Ok(exportData);
    }

    /// <summary>
    /// Health check del sistema de asistencia
    /// </summary>
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new
        {
            status = "Healthy",
            service = "Mock Attendance System",
            timestamp = DateTime.UtcNow,
            version = "1.0.0"
        });
    }

    private List<EmployeeAttendance> GenerateMockAttendance(int companyId, DateTime startDate, DateTime endDate)
    {
        var random = new Random();
        var employees = new[]
        {
            new { Id = "E001", Name = "Juan Pérez" },
            new { Id = "E002", Name = "María González" },
            new { Id = "E003", Name = "Carlos Rodríguez" },
            new { Id = "E004", Name = "Ana Martínez" },
            new { Id = "E005", Name = "Luis Fernández" },
            new { Id = "E006", Name = "Carmen López" },
            new { Id = "E007", Name = "Pedro Sánchez" },
            new { Id = "E008", Name = "Laura Torres" }
        };

        var records = new List<EmployeeAttendance>();
        var currentDate = startDate;

        while (currentDate <= endDate)
        {
            // Solo días laborales (lunes a viernes)
            if (currentDate.DayOfWeek != DayOfWeek.Saturday && currentDate.DayOfWeek != DayOfWeek.Sunday)
            {
                foreach (var employee in employees)
                {
                    // 90% de probabilidad de asistencia
                    if (random.Next(100) < 90)
                    {
                        var checkInHour = 8 + random.Next(-15, 30) / 60.0;
                        var workHours = 9 + random.Next(-30, 60) / 60.0;

                        var checkIn = TimeSpan.FromHours(checkInHour);
                        var checkOut = TimeSpan.FromHours(checkInHour + workHours);

                        var totalHours = (decimal)workHours;
                        var overtimeHours = totalHours > 9 ? totalHours - 9 : 0;

                        records.Add(new EmployeeAttendance
                        {
                            EmployeeId = employee.Id,
                            EmployeeName = employee.Name,
                            Date = currentDate,
                            CheckIn = checkIn,
                            CheckOut = checkOut,
                            TotalHours = Math.Round(totalHours, 2),
                            OvertimeHours = Math.Round(overtimeHours, 2),
                            CompanyId = companyId
                        });
                    }
                }
            }

            currentDate = currentDate.AddDays(1);
        }

        return records;
    }
}
