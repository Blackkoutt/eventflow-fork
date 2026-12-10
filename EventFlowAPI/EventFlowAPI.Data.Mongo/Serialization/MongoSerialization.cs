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

    internal sealed class ClockTimeSerializer : StructSerializerBase<DateTime>
    {
        public override DateTime Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
        {
            var milliseconds = context.Reader.ReadDateTime();
            return DateTime.SpecifyKind(DateTime.UnixEpoch.AddMilliseconds(milliseconds), DateTimeKind.Unspecified);
        }

        public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, DateTime value)
        {
            var clockTime = DateTime.SpecifyKind(value, DateTimeKind.Utc);
            context.Writer.WriteDateTime(BsonUtils.ToMillisecondsSinceEpoch(clockTime));
        }
    }
}
