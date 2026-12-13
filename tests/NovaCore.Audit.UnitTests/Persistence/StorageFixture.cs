using MongoDB.Driver;

using NovaCore.Audit.Persistence.Engine;
using NovaCore.BuildingBlock.Mongo;

namespace NovaCore.Audit.UnitTests.Persistence;

public static class StorageFixture
{
    /// <summary>
    /// Builds a context that renders queries without connecting.
    /// </summary>
    /// <returns>The context</returns>
    public static AuditMongoContext Context()
    {
        MongoDocumentConventions.Register();
        var client = new MongoClient("mongodb://localhost:27017");

        return new AuditMongoContext(client.GetDatabase("audit_tests"));
    }
}
