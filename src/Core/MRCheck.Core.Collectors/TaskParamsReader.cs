using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace MRCheck.Core.Collectors;

public static class TaskParamsReader
{
	public static IReadOnlyList<string>? GetStringList(IReadOnlyDictionary<string, object?>? p, string key)
	{
		if (p == null || !p.TryGetValue(key, out object value) || value == null)
		{
			return null;
		}
		if (!(value is IEnumerable<string> source))
		{
			if (!(value is string text))
			{
				if (value is JsonElement { ValueKind: var valueKind } jsonElement)
				{
					switch (valueKind)
					{
					case JsonValueKind.Array:
						return (from e in jsonElement.EnumerateArray()
							select (e.ValueKind != JsonValueKind.String) ? e.ToString() : (e.GetString() ?? "") into x
							where x.Length > 0
							select x).ToList();
					case JsonValueKind.String:
					{
						JsonElement jsonElement2 = jsonElement;
						return new string[1] { jsonElement2.GetString() ?? "" };
					}
					}
				}
				else if (value is IEnumerable source2)
				{
					return (from object o in source2
						select o?.ToString() ?? "" into x
						where x.Length > 0
						select x).ToList();
				}
				return null;
			}
			return new string[1] { text };
		}
		return source.ToList();
	}

	public static string? GetString(IReadOnlyDictionary<string, object?>? p, string key)
	{
		if (p == null || !p.TryGetValue(key, out object value) || value == null)
		{
			return null;
		}
		if (!(value is string result))
		{
			if (value is JsonElement { ValueKind: JsonValueKind.String } jsonElement)
			{
				return jsonElement.GetString();
			}
			return value.ToString();
		}
		return result;
	}

	public static bool GetBool(IReadOnlyDictionary<string, object?>? p, string key, bool fallback = false)
	{
		if (p == null || !p.TryGetValue(key, out object value) || value == null)
		{
			return fallback;
		}
		if (value is bool)
		{
			return (bool)value;
		}
		if (value is JsonElement jsonElement)
		{
			switch (jsonElement.ValueKind)
			{
			case JsonValueKind.True:
				return true;
			case JsonValueKind.False:
				return false;
			case JsonValueKind.String:
				switch (jsonElement.GetString())
				{
				case "true":
				case "1":
				case "True":
					return true;
				default:
					return false;
				}
			}
		}
		else if (value is string text)
		{
			switch (text)
			{
			case "true":
			case "1":
			case "True":
				return true;
			default:
				return false;
			}
		}
		return fallback;
	}

	public static long? GetLong(IReadOnlyDictionary<string, object?>? p, string key)
	{
		if (p == null || !p.TryGetValue(key, out object value) || value == null)
		{
			return null;
		}
		object obj = value;
		if (!(obj is long))
		{
			if (!(obj is int num))
			{
				if (!(obj is double num2))
				{
					long result;
					if (obj is JsonElement jsonElement)
					{
						if (jsonElement.ValueKind == JsonValueKind.Number)
						{
							JsonElement jsonElement2 = jsonElement;
							if (jsonElement2.TryGetInt64(out var value2))
							{
								return value2;
							}
						}
					}
					else if (obj is string s && long.TryParse(s, out result))
					{
						return result;
					}
					return null;
				}
				return (long)num2;
			}
			return num;
		}
		return (long)obj;
	}
}
