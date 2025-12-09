namespace SistemaNotas.Server.DTOs;

public record NotaFiscalCadastroRequestDTO
{
    public int NumeroNota { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime DataEmissao { get; set; }
}
