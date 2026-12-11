using MongoDB.Bson;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Context
{
    internal sealed record PendingWrite(object Entity, object? Document, BsonDocument? Bson, BsonDocument? Previous, Func<IClientSessionHandle?, Task> Execute);
}
