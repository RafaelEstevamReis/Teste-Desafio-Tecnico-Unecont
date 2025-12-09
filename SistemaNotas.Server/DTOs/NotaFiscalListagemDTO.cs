namespace SistemaNotas.Server.DTOs;

public record NotaFiscalListagemDTO
{
    public int NumeroNota { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public decimal ValorDecimal { get; set; }
    public string ValorFormatado { get; set; } = string.Empty;
    public DateTime DataEmissao { get; set; }
    public DateTime DataCadastro { get; set; }
}
