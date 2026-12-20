using System;
using System.Collections.Generic;
using System.Management;
using System.Runtime.Versioning;
using System.Threading;

namespace MRCheck.Core.Collectors.Hwid;

[SupportedOSPlatform("windows")]
internal static class Wmi
{
	internal static readonly TimeSpan CancelGrace = TimeSpan.FromSeconds(3.0);

	public static IReadOnlyList<T> Query<T>(string wql, Func<ManagementBaseObject, T> project, TimeSpan timeout, Action onFailure, CancellationToken ct = default(CancellationToken))
	{
		Func<ManagementBaseObject, T> project2 = project;
		string wql2 = wql;
		ManagementObjectSearcher searcher = null;
		try
		{
			ManagementOperationObserver observer = new ManagementOperationObserver();
			List<T> list = RunCancellable(delegate(Action<T> onItem, Action<bool> onDone)
			{
				Action<T> onItem2 = onItem;
				Action<bool> onDone2 = onDone;
				observer.ObjectReady += delegate(object _, ObjectReadyEventArgs e)
				{
					try
					{
						using ManagementBaseObject arg = e.NewObject;
						onItem2(project2(arg));
					}
					catch
					{
					}
				};
				observer.Completed += delegate(object _, CompletedEventArgs e)
				{
					onDone2(e.Status == ManagementStatus.NoError);
				};
				searcher = new ManagementObjectSearcher(new ManagementScope("\\\\.\\root\\cimv2"), new ObjectQuery(wql2));
				searcher.Get(observer);
			}, observer.Cancel, timeout, ct);
			if (list != null)
			{
				return list;
			}
			onFailure();
			return Array.Empty<T>();
		}
		catch
		{
			onFailure();
			return Array.Empty<T>();
		}
		finally
		{
			searcher?.Dispose();
		}
	}

	internal static List<T>? RunCancellable<T>(Action<Action<T>, Action<bool>> start, Action cancel, TimeSpan timeout, CancellationToken ct)
	{
		List<T> results = new List<T>();
		object gate = new object();
		bool closed = false;
		bool success = false;
		ManualResetEventSlim done = new ManualResetEventSlim();
		try
		{
			start(delegate(T item)
			{
				lock (gate)
				{
					if (!closed)
					{
						results.Add(item);
					}
				}
			}, delegate(bool ok)
			{
				success = ok;
				done.Set();
			});
			bool flag;
			try
			{
				flag = done.Wait(timeout, ct);
			}
			catch (OperationCanceledException)
			{
				flag = false;
			}
			if (!flag)
			{
				try
				{
					cancel();
				}
				catch
				{
				}
				done.Wait(CancelGrace);
				lock (gate)
				{
					closed = true;
				}
				return null;
			}
			lock (gate)
			{
				closed = true;
			}
			return success ? results : null;
		}
		finally
		{
			if (done != null)
			{
				((IDisposable)done).Dispose();
			}
		}
	}

	public static string? Str(ManagementBaseObject mo, string prop)
	{
		try
		{
			return mo[prop]?.ToString();
		}
		catch
		{
			return null;
		}
	}
}
