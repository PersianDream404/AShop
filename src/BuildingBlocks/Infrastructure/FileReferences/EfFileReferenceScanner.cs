using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Interface;

namespace Infrastructure.FileReferences;

public sealed class EfFileReferenceScanner<TContext>(TContext context)
    : IFileReferenceScanner
    where TContext : DbContext
{
    public async Task<IReadOnlyCollection<long>> FindReferencedFileIdsAsync(
        IReadOnlyCollection<long> fileIds,
        CancellationToken cancellationToken)
    {
        if (fileIds.Count == 0)
            return [];

        var candidates = fileIds.Distinct().ToArray();
        var referencedIds = new HashSet<long>();

        foreach (var referenceType in context.Model.GetEntityTypes())
        {
            if (!referenceType.IsOwned() ||
                !typeof(IFileIdReference).IsAssignableFrom(referenceType.ClrType))
            {
                continue;
            }

            var fileIdProperty = referenceType.FindProperty(nameof(IFileIdReference.FileId));
            if (fileIdProperty?.ClrType != typeof(long?))
                continue;

            var ownership = referenceType.FindOwnership();
            var navigationName = ownership?.PrincipalToDependent?.Name;
            if (ownership is null || navigationName is null)
                continue;

            var ownerType = ownership.PrincipalEntityType.ClrType;
            var parameter = Expression.Parameter(ownerType, "entity");
            var reference = Expression.Property(parameter, navigationName);
            var fileId = Expression.Property(reference, nameof(IFileIdReference.FileId));
            var hasReference = Expression.NotEqual(
                reference,
                Expression.Constant(null, reference.Type));
            var hasValue = Expression.Property(fileId, nameof(Nullable<long>.HasValue));
            var value = Expression.Property(fileId, nameof(Nullable<long>.Value));
            var containsCandidate = Expression.Call(
                typeof(Enumerable),
                nameof(Enumerable.Contains),
                [typeof(long)],
                Expression.Constant(candidates),
                value);

            var predicate = Expression.Lambda(
                Expression.AndAlso(
                    hasReference,
                    Expression.AndAlso(hasValue, containsCandidate)),
                parameter);
            var selector = Expression.Lambda(fileId, parameter);
            var setMethod = typeof(DbContext)
                .GetMethod(nameof(DbContext.Set), Type.EmptyTypes)!
                .MakeGenericMethod(ownerType);
            var source = (IQueryable)setMethod.Invoke(context, null)!;
            var where = Expression.Call(
                typeof(Queryable),
                nameof(Queryable.Where),
                [ownerType],
                source.Expression,
                Expression.Quote(predicate));
            var select = Expression.Call(
                typeof(Queryable),
                nameof(Queryable.Select),
                [ownerType, typeof(long?)],
                where,
                Expression.Quote(selector));
            var query = source.Provider.CreateQuery<long?>(select);
            var ids = await query.ToListAsync(cancellationToken);

            foreach (var id in ids)
            {
                if (id.HasValue)
                    referencedIds.Add(id.Value);
            }
        }

        return referencedIds;
    }
}
