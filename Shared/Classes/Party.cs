using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaymentsAPI.Shared.Classes
{
    public class Party
    {
        public Party(string _partyId, PartyIdType _partyIdType)
        {
            Validate(_partyId, _partyIdType);
            partyId = _partyId;
            partyIdType = _partyIdType;
        }

        public PartyIdType partyIdType { get; }
        public string partyId { get; }

        private void Validate(string _partyId, PartyIdType _partyIdType)
        {
            // your validation
        }
    }

    [JsonConverter(typeof(PartyIdTypeEnumMemberConverter))]
    public enum PartyIdType
    {
        [EnumMember(Value = "MSISDN")]
        Msisdn,

        [EnumMember(Value = "EMAIL")]
        Email,

        [EnumMember(Value = "PARTY_CODE")]
        Party_Code
    }

    public sealed class PartyIdTypeEnumMemberConverter : JsonConverter<PartyIdType>
    {
        public override PartyIdType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var value = reader.GetString();

            foreach (var field in typeof(PartyIdType).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                var enumMember = field.GetCustomAttribute<EnumMemberAttribute>();
                if (string.Equals(enumMember?.Value, value, StringComparison.OrdinalIgnoreCase))
                    return (PartyIdType)field.GetValue(null)!;

                if (string.Equals(field.Name, value, StringComparison.OrdinalIgnoreCase))
                    return (PartyIdType)field.GetValue(null)!;
            }

            throw new JsonException($"Unknown PartyIdType value: '{value}'.");
        }

        public override void Write(Utf8JsonWriter writer, PartyIdType value, JsonSerializerOptions options)
        {
            var field = typeof(PartyIdType).GetField(value.ToString());
            var enumMember = field?.GetCustomAttribute<EnumMemberAttribute>();

            writer.WriteStringValue(enumMember?.Value ?? value.ToString());
        }
    }
}