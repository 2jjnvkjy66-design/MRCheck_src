using MRCheck.Core.Collectors.MailAccounts;

namespace MRCheck.Client.Services;

public sealed class MailScanHolder : IMailAccountsSink
{
	private volatile MailScanResult? _result;

	public MailScanResult? Result => _result;

	public void Publish(MailScanResult result)
	{
		_result = result;
	}
}
