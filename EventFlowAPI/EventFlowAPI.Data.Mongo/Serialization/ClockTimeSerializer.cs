using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace EventFlowAPI.Data.Mongo.Serialization
{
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
