using System.Text.Json.Serialization;
using Courser.Common.Models;

namespace Courser.Common;

[JsonSerializable(typeof(ApiLecture[]))]
[JsonSerializable(typeof(RoomApiResponse))]
[JsonSourceGenerationOptions(UseStringEnumConverter = true)]
internal sealed partial class JsonDefinitions : JsonSerializerContext;
