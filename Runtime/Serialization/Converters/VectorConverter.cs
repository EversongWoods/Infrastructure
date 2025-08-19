using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;

public class Vector2IntConverter : JsonConverter<Vector2Int>
{
    public override void WriteJson(JsonWriter writer, Vector2Int value, JsonSerializer serializer)
    {
        writer.WriteValue(value.x);
        writer.WriteValue(value.y);
    }

    public override Vector2Int ReadJson(JsonReader reader, Type objectType, Vector2Int existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        return new Vector2Int(reader.ReadAsInt32() ?? 0, reader.ReadAsInt32() ?? 0);
    }
}
