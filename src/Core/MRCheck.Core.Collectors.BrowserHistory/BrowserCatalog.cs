using System.Collections.Generic;

namespace MRCheck.Core.Collectors.BrowserHistory;

public static class BrowserCatalog
{
	public static readonly IReadOnlyList<BrowserSpec> Default = new BrowserSpec[10]
	{
		new BrowserSpec("Chrome", BrowserEngine.Chromium, BrowserBase.LocalAppData, "Google\\Chrome\\User Data", ProfileLayout.ChromiumUserData, "google\\chrome\\user data"),
		new BrowserSpec("Edge", BrowserEngine.Chromium, BrowserBase.LocalAppData, "Microsoft\\Edge\\User Data", ProfileLayout.ChromiumUserData, "microsoft\\edge\\user data"),
		new BrowserSpec("Brave", BrowserEngine.Chromium, BrowserBase.LocalAppData, "BraveSoftware\\Brave-Browser\\User Data", ProfileLayout.ChromiumUserData, "bravesoftware\\brave-browser"),
		new BrowserSpec("Vivaldi", BrowserEngine.Chromium, BrowserBase.LocalAppData, "Vivaldi\\User Data", ProfileLayout.ChromiumUserData, "vivaldi\\user data"),
		new BrowserSpec("Yandex", BrowserEngine.Chromium, BrowserBase.LocalAppData, "Yandex\\YandexBrowser\\User Data", ProfileLayout.ChromiumUserData, "yandex\\yandexbrowser"),
		new BrowserSpec("Chromium", BrowserEngine.Chromium, BrowserBase.LocalAppData, "Chromium\\User Data", ProfileLayout.ChromiumUserData, "chromium\\user data"),
		new BrowserSpec("Opera", BrowserEngine.Chromium, BrowserBase.Roaming, "Opera Software\\Opera Stable", ProfileLayout.SingleDir, "opera software\\opera stable"),
		new BrowserSpec("Opera GX", BrowserEngine.Chromium, BrowserBase.Roaming, "Opera Software\\Opera GX Stable", ProfileLayout.SingleDir, "opera software\\opera gx stable"),
		new BrowserSpec("Firefox", BrowserEngine.Firefox, BrowserBase.Roaming, "Mozilla\\Firefox", ProfileLayout.FirefoxProfilesIni, "mozilla\\firefox"),
		new BrowserSpec("Steam htmlcache", BrowserEngine.Chromium, BrowserBase.LocalAppData, "Steam\\htmlcache", ProfileLayout.ChromiumUserData, "steam\\htmlcache", "webview")
	};
}
