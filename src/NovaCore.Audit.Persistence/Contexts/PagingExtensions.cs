namespace NovaCore.Audit.Persistence.Contexts;

public static class PagingExtensions
{
    /// <summary>
    /// Takes one page of a query
    /// </summary>
    /// <param name="query">Query</param>
    /// <param name="page">Page number from 1</param>
    /// <param name="pageSize">Items per page</param>
    /// <returns>The query of the page</returns>
    public static IFindFluent<TDocument, TResult> Page<TDocument, TResult>(
        this IFindFluent<TDocument, TResult> query,
        int page,
        int pageSize)
        => query
            .Skip((page - 1) * pageSize)
            .Limit(pageSize);

    /// <summary>
    /// Counts matching documents as far as a page result can hold
    /// </summary>
    /// <param name="collection">Collection</param>
    /// <param name="filter">Query</param>
    /// <returns>The count</returns>
    public static async Task<int> CountForPagingAsync<TDocument>(
        this IMongoCollection<TDocument> collection,
        FilterDefinition<TDocument> filter,
        CancellationToken ct)
    {
        var count = await collection.CountDocumentsAsync(
            filter,
            cancellationToken: ct);

        return (int)Math.Min(count, int.MaxValue);
    }
}
