namespace SistemaNotas.Server.Models;

public class NotaFiscal
{
    public int NumeroNota { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public decimal Valor {  get; set; }
    public DateTime DataEmissao { get; set; }
    public DateTime DataCadastro { get; set; }
}
