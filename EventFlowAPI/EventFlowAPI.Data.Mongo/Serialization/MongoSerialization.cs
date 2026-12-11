using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;

namespace EventFlowAPI.Data.Mongo.Serialization
{
    internal static class MongoSerialization
    {
        private static readonly Lock RegistrationLock = new();
        private static bool _registered;

        public static void Register()
        {
            lock (RegistrationLock)
            {
                if (_registered)
                {
                    return;
                }

                var conventions = new ConventionPack
                {
                    new CamelCaseElementNameConvention(),
                    new EnumRepresentationConvention(BsonType.String),
                    new IgnoreExtraElementsConvention(true)
                };
                ConventionRegistry.Register("EventFlow", conventions, type => type.Namespace?.StartsWith("EventFlowAPI.Data.Mongo", StringComparison.Ordinal) == true);

                BsonSerializer.TryRegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
                BsonSerializer.TryRegisterSerializer(new DecimalSerializer(BsonType.Decimal128));
                BsonSerializer.TryRegisterSerializer(new NullableSerializer<decimal>(new DecimalSerializer(BsonType.Decimal128)));
                BsonSerializer.TryRegisterSerializer(new ClockTimeSerializer());
                BsonSerializer.TryRegisterSerializer(new NullableSerializer<DateTime>(new ClockTimeSerializer()));

                _registered = true;
            }
        }
    }
}
