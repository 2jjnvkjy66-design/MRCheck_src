using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using MRCheck.Contracts;
using MRCheck.Core.Collectors;

namespace MRCheck.Client.Services;

public static class ReportMapper
{
	public static IReadOnlyList<CollectionTaskRequest> ToCoreTasks(IEnumerable<CollectionTask> tasks)
	{
		return tasks.Select((CollectionTask t) => new CollectionTaskRequest
		{
			Id = t.Id,
			Params = ConvertParams(t.Params)
		}).ToList();
	}

	public static ReportRequest ToReportRequest(string sessionToken, ReportMeta meta, CollectionOutcome outcome)
	{
		return new ReportRequest
		{
			SchemaVersion = "1.0",
			SessionToken = sessionToken,
			Meta = meta,
			Collected = new Dictionary<string, object>(outcome.Collected),
			TaskErrors = outcome.TaskErrors.Select((CollectionTaskError e) => new TaskError
			{
				Task = e.Task,
				Error = e.Error
			}).ToList()
		};
	}

	private static IReadOnlyDictionary<string, object?>? ConvertParams(object? p)
	{
		if (p != null)
		{
			if (p is JsonElement jsonElement)
			{
				if (jsonElement.ValueKind == JsonValueKind.Object)
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
					foreach (JsonProperty item in jsonElement.EnumerateObject())
					{
						dictionary[item.Name] = item.Value;
					}
					if (dictionary.Count <= 0)
					{
						return null;
					}
					return dictionary;
				}
			}
			else
			{
				if (p is IReadOnlyDictionary<string, object> result)
				{
					return result;
				}
				if (p is IDictionary<string, object> dictionary2)
				{
					return new Dictionary<string, object>(dictionary2);
				}
			}
			return null;
		}
		return null;
	}
}
