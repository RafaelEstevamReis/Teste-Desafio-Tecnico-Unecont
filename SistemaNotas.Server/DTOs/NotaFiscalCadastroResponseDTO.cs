namespace SistemaNotas.Server.DTOs;

public record NotaFiscalCadastroResponseDTO
{
    public bool Sucesso { get; set; }
    public string? MensagemErro {  get; set; }
}