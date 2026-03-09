namespace Hazo.Services;

public interface IAuditService
{
    Task LogAsync(int? userId, string action, string tableName, int? recordId = null, string? details = null);
}
