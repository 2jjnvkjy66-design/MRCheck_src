using System;
using System.Collections.Generic;

namespace MRCheck.Client.Progress;

public sealed class CollectionProgressModel
{
	public const int DefaultWeight = 1;

	private static readonly IReadOnlyDictionary<string, int> Weights = new Dictionary<string, int>(StringComparer.Ordinal)
	{
		["downloads"] = 8,
		["browser_history"] = 8,
		["srum"] = 8,
		["amcache"] = 8,
		["usn_journal"] = 3
	};

	private const double PrepareShare = 0.05;

	private const double CollectShare = 0.9;

	private ProgressPhase _phase = ProgressPhase.Prepare;

	private int _totalCount;

	private int _completedCount;

	private int _totalWeight;

	private int _completedWeight;

	private bool _done;

	public void BeginPrepare()
	{
		_phase = ProgressPhase.Prepare;
	}

	public void BeginCollect(IReadOnlyList<string> taskIds)
	{
		_phase = ProgressPhase.Collect;
		_totalCount = taskIds.Count;
		_totalWeight = TotalWeight(taskIds);
		_completedCount = 0;
		_completedWeight = 0;
		_done = false;
	}

	public void CollectorFinished(string taskId)
	{
		if (_totalCount <= 0 || _completedCount < _totalCount)
		{
			_completedCount++;
			_completedWeight = Math.Min(_completedWeight + Weight(taskId), Math.Max(_totalWeight, 0));
		}
	}

	public void BeginFinish()
	{
		_phase = ProgressPhase.Finish;
		FillCompleted();
	}

	public void Complete()
	{
		_phase = ProgressPhase.Finish;
		_done = true;
		FillCompleted();
	}

	private void FillCompleted()
	{
		if (_totalCount > 0)
		{
			_completedCount = _totalCount;
		}
		if (_totalWeight > 0)
		{
			_completedWeight = _totalWeight;
		}
	}

	public ProgressView Snapshot()
	{
		return new ProgressView
		{
			Fraction = Fraction(_phase, _completedWeight, _totalWeight, _done),
			CompletedCollectors = _completedCount,
			TotalCollectors = _totalCount,
			Phase = _phase,
			StatusLabel = StatusLabel(_phase, Percent(_completedWeight, _totalWeight)),
			Pulse = !_done
		};
	}

	public static int Weight(string taskId)
	{
		if (!Weights.TryGetValue(taskId, out var value))
		{
			return 1;
		}
		return value;
	}

	public static int TotalWeight(IReadOnlyList<string> taskIds)
	{
		int num = 0;
		for (int i = 0; i < taskIds.Count; i++)
		{
			num += Weight(taskIds[i]);
		}
		return num;
	}

	public static double Fraction(ProgressPhase phase, int completedWeight, int totalWeight, bool done)
	{
		if (done)
		{
			return 1.0;
		}
		return phase switch
		{
			ProgressPhase.Prepare => 0.0, 
			ProgressPhase.Collect => (totalWeight <= 0) ? 0.05 : (0.05 + 0.9 * Math.Clamp((double)completedWeight / (double)totalWeight, 0.0, 1.0)), 
			_ => 0.9500000000000001, 
		};
	}

	public static int Percent(int completedWeight, int totalWeight)
	{
		if (totalWeight <= 0)
		{
			return 0;
		}
		return (int)Math.Round(Math.Clamp((double)completedWeight / (double)totalWeight, 0.0, 1.0) * 100.0);
	}

	public static string StatusLabel(ProgressPhase phase, int percent)
	{
		if (phase != ProgressPhase.Prepare)
		{
			return $"Сбор необходимой информации · {percent}%";
		}
		return "Сбор необходимой информации";
	}
}
