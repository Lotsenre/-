using Microsoft.EntityFrameworkCore;
using Hazo.Data;
using Hazo.Models;

namespace Hazo.Services;

public class AuditService : IAuditService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public AuditService(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task LogAsync(int? userId, string action, string tableName, int? recordId = null, string? details = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.AuditLogs.Add(new AuditLog
        {
            UserId = userId,
            Action = action,
            TableName = tableName,
            RecordId = recordId,
            Details = details
        });
        await db.SaveChangesAsync();
    }
}
