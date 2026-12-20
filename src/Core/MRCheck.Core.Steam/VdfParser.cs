using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace MRCheck.Core.Steam;

public static class VdfParser
{
	private static readonly Regex Token = new Regex("\"((?:[^\"\\\\]|\\\\.)*)\"|([{}])", RegexOptions.Compiled);

	public static Dictionary<string, object?> Parse(string? text)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		Stack<Dictionary<string, object>> stack = new Stack<Dictionary<string, object>>();
		stack.Push(dictionary);
		string text2 = null;
		foreach (Match item in Token.Matches(text ?? ""))
		{
			string value = item.Groups[2].Value;
			if (value == "{")
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				Dictionary<string, object> dictionary3 = stack.Peek();
				string key = text2 ?? dictionary3.Count.ToString();
				dictionary3[key] = dictionary2;
				stack.Push(dictionary2);
				text2 = null;
			}
			else if (value == "}")
			{
				if (stack.Count > 1)
				{
					stack.Pop();
				}
			}
			else if (item.Groups[1].Success)
			{
				string text3 = item.Groups[1].Value.Replace("\\\"", "\"").Replace("\\\\", "\\");
				if (text2 == null)
				{
					text2 = text3;
					continue;
				}
				stack.Peek()[text2] = text3;
				text2 = null;
			}
		}
		return dictionary;
	}

	public static object? Dig(Dictionary<string, object?>? node, params string[] path)
	{
		object obj = node;
		foreach (string key in path)
		{
			if (!(obj is Dictionary<string, object> dictionary))
			{
				return null;
			}
			obj = (dictionary.TryGetValue(key, out var value) ? value : null);
		}
		return obj;
	}
}
