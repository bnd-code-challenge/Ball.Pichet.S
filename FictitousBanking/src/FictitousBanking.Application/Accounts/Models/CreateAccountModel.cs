namespace FictitousBanking.Application.Accounts.Models;

public class CreateAccountModel
{
    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? AccountId { get; set; }

    public string? Iban { get; set; }
}
