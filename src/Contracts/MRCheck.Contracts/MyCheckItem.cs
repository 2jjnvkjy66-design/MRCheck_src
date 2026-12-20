using System;

namespace MRCheck.Contracts;

public sealed record MyCheckItem
{
	public string CheckId { get; set; } = "";


	public string Steamid { get; set; } = "";


	public DateTimeOffset CreatedAt { get; set; }

	public MyCheckBan Ban { get; set; } = new MyCheckBan();

}
