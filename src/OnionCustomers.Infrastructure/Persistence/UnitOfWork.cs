using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OnionCustomers.Domain.Common;

namespace OnionCustomers.Infrastructure.Persistence;

internal sealed class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    // SQL Server error numbers for a unique index or unique constraint violation
    private static readonly int[] DuplicateKeyNumbers = [2601, 2627];

    public async Task<Result> SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql && DuplicateKeyNumbers.Contains(sql.Number))
        {
            return Result.Failure(DatabaseErrors.DuplicateKey);
        }
    }
}
