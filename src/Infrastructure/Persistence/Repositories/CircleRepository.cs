using Api.Application.Circles.Exceptions;
using Api.Domain.Circles;
using Api.Domain.Users;
using Api.Infrastructure.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Api.Infrastructure.Persistence.Repositories;

public sealed class CircleRepository(AppDbContext db) : ICircleRepository
{
    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException is PostgresException { SqlState: "23505" };

    public async Task<Circle?> FindByIdAsync(CircleId id, CancellationToken ct = default)
    {
        var record = await db
            .Circles.AsNoTracking()
            .Include(c => c.Members)
            .FirstOrDefaultAsync(c => c.Id == id.Value, ct);
        return record is null ? null : ToDomain(record);
    }

    public async Task<Circle?> FindByNameAsync(CircleName name, CancellationToken ct = default)
    {
        var record = await db
            .Circles.AsNoTracking()
            .Include(c => c.Members)
            .FirstOrDefaultAsync(c => c.Name == name.Value, ct);
        return record is null ? null : ToDomain(record);
    }

    public async Task SaveAsync(Circle circle, CancellationToken ct = default)
    {
        var builder = new CircleRecordBuilder();
        circle.Notify(builder);
        var circleRecord = builder.Build();

        var existingCircle = await db
            .Circles.Include(c => c.Members)
            .FirstOrDefaultAsync(c => c.Id == circleRecord.Id, ct);

        if (existingCircle is null)
        {
            db.Circles.Add(circleRecord);
        }
        else
        {
            db.Entry(existingCircle).CurrentValues.SetValues(circleRecord);

            existingCircle.Members.RemoveAll(m =>
                !circleRecord.Members.Any(x => x.UserId == m.UserId)
            );

            existingCircle.Members.AddRange(
                circleRecord.Members.Where(m =>
                    !existingCircle.Members.Any(x => x.UserId == m.UserId)
                )
            );
        }

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            throw new CircleAlreadyExistsException(CircleName.Create(circleRecord.Name));
        }
    }

    private static Circle ToDomain(CircleRecord record) =>
        Circle.Reconstitute(
            CircleId.Create(record.Id),
            CircleName.Create(record.Name),
            UserId.Create(record.OwnerId),
            record.Members.ConvertAll(m => UserId.Create(m.UserId))
        );
}
