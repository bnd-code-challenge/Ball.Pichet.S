using System.ComponentModel.DataAnnotations;

namespace FictitiousBanking.Api.Accounts.Dtos;

public class AccountCreationDto
{
    [Required]
    public string? FirstName { get; set; }

    [Required]
    public string? LastName { get; set; }
}
