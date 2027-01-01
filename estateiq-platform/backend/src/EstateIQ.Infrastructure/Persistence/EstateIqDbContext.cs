using Microsoft.EntityFrameworkCore;

namespace EstateIQ.Infrastructure.Persistence;

/// <summary>
/// Persistence context for future modules. Phase 0 intentionally defines no business entities.
/// </summary>
public sealed class EstateIqDbContext : DbContext
{
    public EstateIqDbContext(DbContextOptions<EstateIqDbContext> options)
        : base(options)
    {
    }
}
