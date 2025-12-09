namespace SistemaNotas.Server.Services;

using SistemaNotas.Server.DTOs;

public interface ICadastroService
{
    void CadastrarNota(NotaFiscalCadastroRequestDTO notaFiscal);
    IEnumerable<NotaFiscalListagemDTO> ListarTodasNotas();
    bool NumeracaoExiste(int numeroNota);
}
