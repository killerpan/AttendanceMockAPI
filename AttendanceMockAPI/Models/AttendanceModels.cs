namespace AttendanceMockAPI.Models;

public class EmployeeAttendance
{
    public string EmployeeId { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public TimeSpan? CheckIn { get; set; }
    public TimeSpan? CheckOut { get; set; }
    public decimal TotalHours { get; set; }
    public decimal OvertimeHours { get; set; }
    public int CompanyId { get; set; }
}

public class AttendanceResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<EmployeeAttendance> Data { get; set; } = new();
    public int TotalRecords { get; set; }
}

public class AttendanceQueryRequest
{
    public int CompanyId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
