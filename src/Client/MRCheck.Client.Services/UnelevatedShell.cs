using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MRCheck.Client.Services;

[SupportedOSPlatform("windows")]
internal static class UnelevatedShell
{
	[ComImport]
	[Guid("85CB6900-4D95-11CF-960C-0080C7F4EE85")]
	[InterfaceType(ComInterfaceType.InterfaceIsDual)]
	private interface IShellWindows
	{
		int Count { get; }

		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item(object index);

		[return: MarshalAs(UnmanagedType.IUnknown)]
		object _NewEnum();

		int Register([MarshalAs(UnmanagedType.IDispatch)] object pid, int hwnd, int swClass);

		int RegisterPending(int threadId, ref object pvarloc, ref object pvarlocRoot, int swClass);

		void Revoke(int cookie);

		void OnNavigate(int cookie, ref object pvarLoc);

		void OnActivated(int cookie, bool fActive);

		[return: MarshalAs(UnmanagedType.IDispatch)]
		object FindWindowSW(ref object pvarloc, ref object pvarlocRoot, int swClass, out int phwnd, int swfwOptions);
	}

	[ComImport]
	[Guid("6D5140C1-7436-11CE-8034-00AA006009FA")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IServiceProvider
	{
		void QueryService(ref Guid guidService, ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out object ppvObject);
	}

	[ComImport]
	[Guid("000214E2-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IShellBrowser
	{
		void GetWindow(out nint phwnd);

		void ContextSensitiveHelp(bool fEnterMode);

		void InsertMenusSB(nint hmenuShared, nint lpMenuWidths);

		void SetMenuSB(nint hmenuShared, nint holemenuRes, nint hwndActiveObject);

		void RemoveMenusSB(nint hmenuShared);

		void SetStatusTextSB(nint pszStatusText);

		void EnableModelessSB(bool fEnable);

		void TranslateAcceleratorSB(nint pmsg, ushort wID);

		void BrowseObject(nint pidl, uint wFlags);

		void GetViewStateStream(uint grfMode, out nint ppStrm);

		void GetControlWindow(uint id, out nint phwnd);

		void SendControlMsg(uint id, uint uMsg, nint wParam, nint lParam, out nint pret);

		void QueryActiveShellView(out IShellView ppshv);
	}

	[ComImport]
	[Guid("000214E3-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IShellView
	{
		void GetWindow(out nint phwnd);

		void ContextSensitiveHelp(bool fEnterMode);

		void TranslateAccelerator(nint pmsg);

		void EnableModeless(bool fEnable);

		void UIActivate(uint uState);

		void Refresh();

		void CreateViewWindow(nint psvPrevious, nint pfs, nint psb, nint prcView, out nint phWnd);

		void DestroyViewWindow();

		void GetCurrentInfo(nint pfs);

		void AddPropertySheetPages(uint dwReserved, nint pfn, nint lparam);

		void SaveViewState();

		void SelectItem(nint pidlItem, uint uFlags);

		void GetItemObject(uint uItem, ref Guid riid, [MarshalAs(UnmanagedType.IDispatch)] out object ppv);
	}

	private const int SWC_DESKTOP = 8;

	private const int SWFO_NEEDDISPATCH = 1;

	private const uint SVGIO_BACKGROUND = 0u;

	private static readonly Guid CLSID_ShellWindows = new Guid("9BA05972-F6A8-11CF-A442-00A0C90A8F39");

	private static readonly Guid SID_STopLevelBrowser = new Guid("4C96BE40-915C-11CF-99D3-00AA004AE837");

	private static readonly Guid IID_IShellBrowser = new Guid("000214E2-0000-0000-C000-000000000046");

	private static readonly Guid IID_IDispatch = new Guid("00020400-0000-0000-C000-000000000046");

	private static readonly object Missing = System.Reflection.Missing.Value;

	public static bool ShellExecute(string file, string arguments)
	{
		object obj = null;
		try
		{
			Type typeFromCLSID = Type.GetTypeFromCLSID(CLSID_ShellWindows);
			if ((object)typeFromCLSID == null)
			{
				return false;
			}
			obj = Activator.CreateInstance(typeFromCLSID);
			if (obj == null)
			{
				return false;
			}
			object pvarloc = 0;
			object pvarlocRoot = Missing;
			if (!(((IShellWindows)obj).FindWindowSW(ref pvarloc, ref pvarlocRoot, 8, out var _, 1) is IServiceProvider serviceProvider))
			{
				return false;
			}
			Guid guidService = SID_STopLevelBrowser;
			Guid riid = IID_IShellBrowser;
			serviceProvider.QueryService(ref guidService, ref riid, out object ppvObject);
			((IShellBrowser)ppvObject).QueryActiveShellView(out IShellView ppshv);
			Guid riid2 = IID_IDispatch;
			ppshv.GetItemObject(0u, ref riid2, out dynamic ppv);
			dynamic val = ppv.Application;
			val.ShellExecute(file, arguments, "", "open", 1);
			return true;
		}
		catch
		{
			return false;
		}
		finally
		{
			if (obj != null)
			{
				try
				{
					Marshal.ReleaseComObject(obj);
				}
				catch
				{
				}
			}
		}
	}
}
