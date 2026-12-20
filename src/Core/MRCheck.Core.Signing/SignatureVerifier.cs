using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

namespace MRCheck.Core.Signing;

[SupportedOSPlatform("windows")]
public static class SignatureVerifier
{
	private struct WINTRUST_FILE_INFO
	{
		public uint cbStruct;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string pcwszFilePath;

		public nint hFile;

		public nint pgKnownSubject;
	}

	private struct WINTRUST_DATA
	{
		public uint cbStruct;

		public nint pPolicyCallbackData;

		public nint pSIPClientData;

		public uint dwUIChoice;

		public uint fdwRevocationChecks;

		public uint dwUnionChoice;

		public nint pFile;

		public uint dwStateAction;

		public nint hWVTStateData;

		public nint pwszURLReference;

		public uint dwProvFlags;

		public uint dwUIContext;

		public nint pSignatureSettings;
	}

	private static readonly Guid WINTRUST_ACTION_GENERIC_VERIFY_V2 = new Guid("00AAC56B-CD44-11d0-8CC2-00C04FC295EE");

	private const uint WTD_UI_NONE = 2u;

	private const uint WTD_REVOKE_NONE = 0u;

	private const uint WTD_CHOICE_FILE = 1u;

	private const uint WTD_STATEACTION_VERIFY = 1u;

	private const uint WTD_STATEACTION_CLOSE = 2u;

	private const uint WTD_CACHE_ONLY_URL_RETRIEVAL = 4096u;

	private const uint WTD_REVOCATION_CHECK_NONE = 16u;

	private const uint WTD_UICONTEXT_EXECUTE = 0u;

	public static SignatureInfo Verify(string path, long maxSizeBytes, int timeoutMs, CancellationToken ct = default(CancellationToken))
	{
		return VerifyCore(path, maxSizeBytes, timeoutMs, ct, TryReadPublisher, OpenForPrefetch, WinVerifyTrustFile);
	}

	internal static SignatureInfo VerifyCore(string path, long maxSizeBytes, int timeoutMs, CancellationToken ct, Func<string, string?> readPublisher, Func<string, Stream> openRead, Func<string, int> verifyTrust)
	{
		string publisher = readPublisher(path);
		long length;
		try
		{
			length = new FileInfo(path).Length;
		}
		catch (Exception)
		{
			return new SignatureInfo
			{
				State = "error",
				Publisher = publisher
			};
		}
		if (maxSizeBytes > 0 && length > maxSizeBytes)
		{
			return new SignatureInfo
			{
				State = "not_checked",
				Reason = "size",
				Publisher = publisher
			};
		}
		try
		{
			if (!PrefetchWithin(path, timeoutMs, ct, openRead))
			{
				return new SignatureInfo
				{
					State = "not_checked",
					Reason = "timeout",
					Publisher = publisher
				};
			}
			var (state, reason) = MapResult(verifyTrust(path));
			return new SignatureInfo
			{
				State = state,
				Reason = reason,
				Publisher = publisher
			};
		}
		catch (Exception)
		{
			return new SignatureInfo
			{
				State = "error",
				Publisher = publisher
			};
		}
	}

	internal static bool PrefetchWithin(string path, int timeoutMs, CancellationToken ct, Func<string, Stream> openRead)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		byte[] array = new byte[1048576];
		using Stream stream = openRead(path);
		do
		{
			if (ct.IsCancellationRequested || (timeoutMs > 0 && stopwatch.ElapsedMilliseconds > timeoutMs))
			{
				return false;
			}
		}
		while (stream.Read(array, 0, array.Length) > 0);
		return true;
	}

	private static Stream OpenForPrefetch(string path)
	{
		return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 1, FileOptions.SequentialScan);
	}

	public static Func<string, SignatureInfo?> BudgetedVerifier(long maxSizeBytes, int perFileTimeoutMs, int budgetMs, CancellationToken ct = default(CancellationToken))
	{
		Stopwatch sw = Stopwatch.StartNew();
		return (string path) => BudgetGate(sw.ElapsedMilliseconds, budgetMs) ?? Verify(path, maxSizeBytes, perFileTimeoutMs, ct);
	}

	public static SignatureInfo? BudgetGate(long elapsedMs, int budgetMs)
	{
		if (budgetMs <= 0 || elapsedMs < budgetMs)
		{
			return null;
		}
		return new SignatureInfo
		{
			State = "not_checked",
			Reason = "budget"
		};
	}

	public static (string state, string? reason) MapResult(int hr)
	{
		return (uint)hr switch
		{
			0u => (state: "verified", reason: null), 
			2148204800u => (state: "unsigned", reason: null), 
			2148098064u => (state: "unverified", reason: "bad_digest"), 
			2148204809u => (state: "unverified", reason: "untrusted_root"), 
			2148204811u => (state: "unverified", reason: "untrusted_root"), 
			2148204810u => (state: "unverified", reason: "chain"), 
			2148204801u => (state: "unverified", reason: "expired"), 
			2148204545u => (state: "error", reason: null), 
			2148204546u => (state: "error", reason: null), 
			2148204547u => (state: "error", reason: null), 
			_ => (state: "unverified", reason: "other"), 
		};
	}

	private static string? TryReadPublisher(string path)
	{
		try
		{
			using X509Certificate2 x509Certificate = new X509Certificate2(X509Certificate.CreateFromSignedFile(path));
			string nameInfo = x509Certificate.GetNameInfo(X509NameType.SimpleName, forIssuer: false);
			return string.IsNullOrWhiteSpace(nameInfo) ? null : nameInfo;
		}
		catch (CryptographicException)
		{
			return null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static int WinVerifyTrustFile(string path)
	{
		WINTRUST_FILE_INFO wINTRUST_FILE_INFO = default(WINTRUST_FILE_INFO);
		wINTRUST_FILE_INFO.cbStruct = (uint)Marshal.SizeOf<WINTRUST_FILE_INFO>();
		wINTRUST_FILE_INFO.pcwszFilePath = path;
		wINTRUST_FILE_INFO.hFile = IntPtr.Zero;
		wINTRUST_FILE_INFO.pgKnownSubject = IntPtr.Zero;
		WINTRUST_FILE_INFO structure = wINTRUST_FILE_INFO;
		nint num = Marshal.AllocHGlobal(Marshal.SizeOf<WINTRUST_FILE_INFO>());
		try
		{
			Marshal.StructureToPtr(structure, num, fDeleteOld: false);
			WINTRUST_DATA wINTRUST_DATA = default(WINTRUST_DATA);
			wINTRUST_DATA.cbStruct = (uint)Marshal.SizeOf<WINTRUST_DATA>();
			wINTRUST_DATA.pPolicyCallbackData = IntPtr.Zero;
			wINTRUST_DATA.pSIPClientData = IntPtr.Zero;
			wINTRUST_DATA.dwUIChoice = 2u;
			wINTRUST_DATA.fdwRevocationChecks = 0u;
			wINTRUST_DATA.dwUnionChoice = 1u;
			wINTRUST_DATA.pFile = num;
			wINTRUST_DATA.dwStateAction = 1u;
			wINTRUST_DATA.hWVTStateData = IntPtr.Zero;
			wINTRUST_DATA.pwszURLReference = IntPtr.Zero;
			wINTRUST_DATA.dwProvFlags = 4112u;
			wINTRUST_DATA.dwUIContext = 0u;
			wINTRUST_DATA.pSignatureSettings = IntPtr.Zero;
			WINTRUST_DATA pWVTData = wINTRUST_DATA;
			Guid wINTRUST_ACTION_GENERIC_VERIFY_V = WINTRUST_ACTION_GENERIC_VERIFY_V2;
			int result = WinVerifyTrust(IntPtr.Zero, wINTRUST_ACTION_GENERIC_VERIFY_V, ref pWVTData);
			pWVTData.dwStateAction = 2u;
			WinVerifyTrust(IntPtr.Zero, wINTRUST_ACTION_GENERIC_VERIFY_V, ref pWVTData);
			return result;
		}
		finally
		{
			Marshal.DestroyStructure<WINTRUST_FILE_INFO>(num);
			Marshal.FreeHGlobal(num);
		}
	}

	[DllImport("wintrust.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern int WinVerifyTrust(nint hWnd, [MarshalAs(UnmanagedType.LPStruct)] Guid pgActionID, ref WINTRUST_DATA pWVTData);
}
