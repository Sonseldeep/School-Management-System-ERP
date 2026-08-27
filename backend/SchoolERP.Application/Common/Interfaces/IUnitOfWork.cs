namespace SchoolERP.Application.Common.Interfaces;

// ApplicationDbContext implements this directly (DbContext, IUnitOfWork) --

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
