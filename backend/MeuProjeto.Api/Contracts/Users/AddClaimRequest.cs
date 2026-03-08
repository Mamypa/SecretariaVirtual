namespace MeuProjeto.Api.Contracts.Users;

public class AddClaimRequest
{
    public string Email { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
