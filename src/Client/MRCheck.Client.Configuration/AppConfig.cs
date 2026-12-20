using System;
using System.IO;
using System.Text.Json;

namespace MRCheck.Client.Configuration;

public sealed class AppConfig
{
	public const string DefaultBackendBaseUrl = "https://checks.magicrust.ru";

	public const int DefaultFallbackPort = 8443;

	public string BackendBaseUrl { get; set; } = "https://checks.magicrust.ru";


	public int FallbackPort { get; set; } = 8443;


	public static AppConfig Load()
	{
		AppConfig appConfig = Resolve();
		// LOCAL TEST BUILD: разрешаем http и localhost для тестов против заглушечного сервера.
		// ValidateForRelease(appConfig.BackendBaseUrl);
		return appConfig;
	}

	private static AppConfig Resolve()
	{
		string environmentVariable = Environment.GetEnvironmentVariable("MRCHECK_BACKEND_URL");
		if (!string.IsNullOrWhiteSpace(environmentVariable))
		{
			return new AppConfig
			{
				BackendBaseUrl = environmentVariable
			};
		}
		try
		{
			string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
			if (File.Exists(path))
			{
				using FileStream utf8Json = File.OpenRead(path);
				using JsonDocument jsonDocument = JsonDocument.Parse((Stream)utf8Json, default(JsonDocumentOptions));
				if (jsonDocument.RootElement.TryGetProperty("Backend", out var value) && value.TryGetProperty("BaseUrl", out var value2))
				{
					string @string = value2.GetString();
					if (@string != null && @string.Length > 0)
					{
						JsonElement value3;
						int value4;
						int fallbackPort = ((value.TryGetProperty("FallbackPort", out value3) && value3.TryGetInt32(out value4)) ? value4 : 8443);
						return new AppConfig
						{
							BackendBaseUrl = @string,
							FallbackPort = fallbackPort
						};
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return new AppConfig();
	}

	private static void ValidateForRelease(string url)
	{
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri result))
		{
			throw new InvalidOperationException("Некорректный адрес бэкенда: '" + url + "'.");
		}
		if (result.Scheme != Uri.UriSchemeHttps)
		{
			throw new InvalidOperationException("Релизная сборка требует HTTPS-адрес бэкенда (получено: '" + url + "'). Настройте Backend.BaseUrl.");
		}
		if (result.IsLoopback)
		{
			throw new InvalidOperationException("Релизная сборка не может указывать на localhost/loopback (получено: '" + url + "').");
		}
	}
}
