using System.Collections.Generic;
using System.Linq;

namespace MRCheck.Contracts;

public static class ConsentText
{
	public const string Version = "consent-2026-12b";

	public const string TitleRu = "Согласие на проверку";

	public const string IntroRu = "Для проверки соблюдения правил серверов Magic Rust программа MRust Check читает с компьютера данные и файлы, необходимые для выявления запрещённого программного обеспечения, и передаёт их модераторам Magic Rust. Собираются следующие категории данных:";

	public static readonly IReadOnlyList<string> CategoriesRu = new string[9] { "сведения об операционной системе и оборудовании компьютера;", "сведения о программах и файлах, которые находились или запускались на компьютере: названия, расположение, время, цифровая подпись;", "сведения о сетевой активности программ;", "сведения о подключавшихся к компьютеру устройствах;", "сведения об аккаунтах Steam, использовавшихся на компьютере;", "записи истории и загрузок браузеров, отобранные по правилам проверки (остальная история с компьютера не передаётся);", "идентификатор (Discord ID) и имя аккаунта Discord, в который выполнен вход в приложении на ПК;", "адреса электронной почты, используемые для входа в браузерах на ПК в необратимо преобразованном виде;", "идентификаторы других учётных записей, используемых на компьютере (игровых и сервисных), — в необратимо преобразованном виде." };

	public const string SiteRecordRu = "При подтверждении согласия на сайте сохраняются идентификатор аккаунта Steam (SteamID), время подтверждения и IP-адрес.";

	public const string NoteRu = "Сбор данных начнётся только после вашего согласия.";

	public const string CheckboxRu = "Я подтверждаю, что являюсь владельцем проверяемого аккаунта Steam, ознакомлен(а) с правилами и даю согласие на сбор перечисленных данных. Если компьютером пользуются другие люди и их данные могут попасть в проверку, я подтверждаю, что получил(а) их согласие.";

	public const string TitleEn = "Consent to the check";

	public const string IntroEn = "To check compliance with the rules of Magic Rust servers, the MRust Check program reads data and files from the computer that are needed to detect prohibited software and sends them to Magic Rust moderators. The following categories of data are collected:";

	public static readonly IReadOnlyList<string> CategoriesEn = new string[9] { "information about the operating system and the computer hardware;", "information about programs and files that were present or run on the computer: names, locations, times, digital signatures;", "information about the network activity of programs;", "information about devices that were connected to the computer;", "information about Steam accounts used on the computer;", "browser history and download records selected by the check rules (the rest of the history does not leave the computer);", "the identifier (Discord ID) and name of the Discord account signed in to the app on the PC;", "email addresses used to sign in to browsers on the PC, in an irreversibly transformed form;", "identifiers of other accounts used on the computer (gaming and service accounts), in an irreversibly transformed form." };

	public const string SiteRecordEn = "When you confirm consent on the website, your Steam account identifier (SteamID), the time of confirmation and your IP address are stored.";

	public const string NoteEn = "Data collection will begin only after your consent.";

	public const string CheckboxEn = "I confirm that I am the owner of the Steam account being checked, that I have read the rules, and that I consent to the collection of the listed data. If other people use this computer and their data may be included in the check, I confirm that I have obtained their consent.";

	public static string BodyRu => Body("Для проверки соблюдения правил серверов Magic Rust программа MRust Check читает с компьютера данные и файлы, необходимые для выявления запрещённого программного обеспечения, и передаёт их модераторам Magic Rust. Собираются следующие категории данных:", CategoriesRu, "При подтверждении согласия на сайте сохраняются идентификатор аккаунта Steam (SteamID), время подтверждения и IP-адрес.");

	public static string BodyEn => Body("To check compliance with the rules of Magic Rust servers, the MRust Check program reads data and files from the computer that are needed to detect prohibited software and sends them to Magic Rust moderators. The following categories of data are collected:", CategoriesEn, "When you confirm consent on the website, your Steam account identifier (SteamID), the time of confirmation and your IP address are stored.");

	private static string Body(string intro, IReadOnlyList<string> categories, string site)
	{
		return intro + "\n" + string.Join("\n", categories.Select((string c) => "•  " + c)) + "\n\n" + site;
	}
}
