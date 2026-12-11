using System.Text.Json;
using System.Text.Json.Serialization;

namespace PersianCat.Resume.Models;

/// <summary>
/// Source-generated JSON context: سریع‌تر از Reflection و با Trimming سازگار.
/// </summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(ResumeData))]
[JsonSerializable(typeof(Dictionary<string, string>))]
public sealed partial class ResumeJsonContext : JsonSerializerContext;
