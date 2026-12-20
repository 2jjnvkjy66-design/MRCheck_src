namespace MRCheck.Core.Collectors.MailAccounts;

public interface IMailAccountsSink
{
	void Publish(MailScanResult result);
}
