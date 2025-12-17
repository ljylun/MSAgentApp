using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DictionaryGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            var singlePath = @"g:\Gitee\MSAgentApp\single.json";
            var beersPath = @"g:\Gitee\MSAgentApp\beers_desc.json";
            var outputFile = @"g:\Gitee\MSAgentApp\beers_desc_sample_100.json";
            var singleText = File.ReadAllText(singlePath, Encoding.UTF8);
            var beersText = File.ReadAllText(beersPath, Encoding.UTF8);
            var singleTemplate = JsonNode.Parse(singleText);
            var beersArray = JsonNode.Parse(beersText) as JsonArray;
            if (singleTemplate is null || beersArray is null) return;
            var projected = new List<JsonNode>();
            foreach (var item in beersArray)
            {
                var projectedItem = ProjectByTemplate(singleTemplate, item);
                if (projectedItem != null) projected.Add(projectedItem);
            }
            var rnd = new Random();
            projected = projected.OrderBy(_ => rnd.Next()).ToList();
            var takeCount = Math.Min(100, projected.Count);
            var selected = projected.Take(takeCount).ToList();
            var outArray = new JsonArray();
            foreach (var node in selected) outArray.Add(node);
            var jsonOut = outArray.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputFile, jsonOut, Encoding.UTF8);
        }

        static JsonNode? ProjectByTemplate(JsonNode? template, JsonNode? source)
        {
            if (template is null || source is null) return null;
            if (template is JsonValue)
            {
                if (source is JsonValue) return source.DeepClone();
                return null;
            }
            if (template is JsonObject tobj)
            {
                if (source is not JsonObject sobj) return null;
                var result = new JsonObject();
                foreach (var kv in tobj)
                {
                    if (kv.Key is null) continue;
                    if (!sobj.TryGetPropertyValue(kv.Key, out var sVal)) continue;
                    var child = ProjectByTemplate(kv.Value, sVal);
                    if (child != null) result[kv.Key] = child;
                }
                return result;
            }
            if (template is JsonArray tarr)
            {
                if (source is not JsonArray sarr) return new JsonArray();
                var result = new JsonArray();
                var elemTemplate = tarr.Count > 0 ? tarr[0] : null;
                foreach (var sElem in sarr)
                {
                    var child = ProjectByTemplate(elemTemplate, sElem);
                    if (child != null) result.Add(child);
                }
                return result;
            }
            return null;
        }
    }
}
