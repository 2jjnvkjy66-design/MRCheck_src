using System;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace MRCheck.Core.Collectors.Discord;

public static class DiscordIpc
{
	public const int OpHandshake = 0;

	public const int OpFrame = 1;

	public const int OpClose = 2;

	public const int MaxFrameLength = 65536;

	public static byte[] Handshake(string clientId)
	{
		byte[] array = JsonSerializer.SerializeToUtf8Bytes(new
		{
			v = 1,
			client_id = clientId
		});
		byte[] array2 = new byte[8 + array.Length];
		BitConverter.GetBytes(0).CopyTo(array2, 0);
		BitConverter.GetBytes(array.Length).CopyTo(array2, 4);
		array.CopyTo(array2, 8);
		return array2;
	}

	public static bool IsSnowflake(string? s)
	{
		if (s != null)
		{
			int length = s.Length;
			if (length >= 17 && length <= 20)
			{
				return s.All(char.IsAsciiDigit);
			}
		}
		return false;
	}

	public static (DiscordAccount? Account, string? Error) ParseResponse(int opcode, byte[] body, int pipe)
	{
		string @string;
		try
		{
			@string = Encoding.UTF8.GetString(body);
		}
		catch
		{
			return (Account: null, Error: "некорректный ответ");
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(@string);
			JsonElement rootElement = jsonDocument.RootElement;
			switch (opcode)
			{
			case 2:
			{
				JsonElement value5;
				string text2 = (rootElement.TryGetProperty("code", out value5) ? value5.ToString() : "?");
				JsonElement value6;
				string text3 = (rootElement.TryGetProperty("message", out value6) ? value6.GetString() : null);
				return (Account: null, Error: "Discord закрыл канал: " + text2 + (string.IsNullOrEmpty(text3) ? "" : (" " + text3)));
			}
			default:
				return (Account: null, Error: $"неожиданный ответ (opcode {opcode})");
			case 1:
			{
				if (!rootElement.TryGetProperty("evt", out var value) || value.GetString() != "READY")
				{
					return (Account: null, Error: "ответ без READY");
				}
				if (!rootElement.TryGetProperty("data", out var value2) || !value2.TryGetProperty("user", out var value3) || value3.ValueKind != JsonValueKind.Object)
				{
					return (Account: null, Error: "READY без аккаунта (вход в Discord не выполнен?)");
				}
				JsonElement value4;
				string text = (value3.TryGetProperty("id", out value4) ? value4.GetString() : null);
				if (!IsSnowflake(text))
				{
					return (Account: null, Error: "READY с некорректным id");
				}
				return (Account: new DiscordAccount
				{
					Id = text,
					Username = Str(value3, "username"),
					GlobalName = Str(value3, "global_name"),
					Pipe = pipe
				}, Error: null);
			}
			}
		}
		catch (JsonException)
		{
			return (Account: null, Error: "некорректный ответ");
		}
	}

	private static string? Str(JsonElement o, string name)
	{
		if (o.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String)
		{
			string @string = value.GetString();
			if (@string != null && @string.Length > 0)
			{
				if (@string.Length <= 64)
				{
					return @string;
				}
				return @string.Substring(0, 64);
			}
		}
		return null;
	}
}
