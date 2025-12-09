using SistemaNotas.Server.DTOs;
using System.Globalization;

namespace SistemaNotas.Server.Services;

public class CadastroService : ICadastroService
{
    static readonly CultureInfo ptBR = new CultureInfo("pt-bR");
    private readonly Dictionary<int, Models.NotaFiscal> notasFiscais = [];

    public void CadastrarNota(NotaFiscalCadastroRequestDTO notaFiscal)
    {
        // Validação básica
        ArgumentNullException.ThrowIfNull(notaFiscal);
        ArgumentException.ThrowIfNullOrEmpty(notaFiscal.Cliente);
        // Verifica duplicidade
        if (notasFiscais.ContainsKey(notaFiscal.NumeroNota)) throw new ArgumentException("Nota Já cadastrada");
        // Cadastra
        notasFiscais.Add(notaFiscal.NumeroNota, new Models.NotaFiscal
        {
            NumeroNota = notaFiscal.NumeroNota,
            Cliente = notaFiscal.Cliente,
            Valor = notaFiscal.Valor,
            DataEmissao = notaFiscal.DataEmissao,
            DataCadastro = DateTime.Now
        });
    }

    public bool NumeracaoExiste(int numeroNota) => notasFiscais.ContainsKey(numeroNota);

    public IEnumerable<NotaFiscalListagemDTO> ListarTodasNotas() => notasFiscais.Values.Select(n => new NotaFiscalListagemDTO
    {
        NumeroNota = n.NumeroNota,
        Cliente = n.Cliente,
        ValorDecimal = n.Valor,
        ValorFormatado = n.Valor.ToString("C2", ptBR),
        DataEmissao = n.DataEmissao,
        DataCadastro = n.DataCadastro
    });

    internal void IniciaizaValoresTeste()
    {
        // Simula aplicação iniciando já com dados
        notasFiscais.Add(1, new Models.NotaFiscal { NumeroNota = 1, Valor = 12.34M, Cliente = "João da Silva", DataEmissao = new DateTime(2025, 12, 01), DataCadastro = DateTime.Now });
        notasFiscais.Add(2, new Models.NotaFiscal { NumeroNota = 2, Valor = 23.45M, Cliente = "Maria da Silva", DataEmissao = new DateTime(2025, 12, 02), DataCadastro = DateTime.Now });
        notasFiscais.Add(3, new Models.NotaFiscal { NumeroNota = 3, Valor = 04.56M, Cliente = "Mateus da Silva", DataEmissao = new DateTime(2025, 12, 03), DataCadastro = DateTime.Now });

    }
}