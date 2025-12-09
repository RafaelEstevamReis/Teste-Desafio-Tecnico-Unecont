namespace SistemaNotas.Server.Controllers;

using Microsoft.AspNetCore.Mvc;
using SistemaNotas.Server.Services;

[Controller]
[Route("/api/notas")]
public class CadastroControllers : ControllerBase
{
    private readonly ICadastroService cadastro;

    public CadastroControllers(ICadastroService cadastro)
    {
        this.cadastro = cadastro;
    }

    [HttpPost()]
    public IActionResult CadastrarNota([FromBody] DTOs.NotaFiscalCadastroRequestDTO notaFiscal)
    {
        // Validação básica
        if (notaFiscal == null) return BadRequest(new DTOs.NotaFiscalCadastroResponseDTO
        {
            Sucesso = false,
            MensagemErro = "Nota fiscal não enviada"
        });

        if (string.IsNullOrEmpty(notaFiscal.Cliente)) return BadRequest(new DTOs.NotaFiscalCadastroResponseDTO
        {
            Sucesso = false,
            MensagemErro = "O cliente deve ser preenchido"
        });

        if (notaFiscal.Valor < 0) return BadRequest(new DTOs.NotaFiscalCadastroResponseDTO
        {
            Sucesso = false,
            MensagemErro = "O valor da nota deve ser maior ou igual a zero"
        });

        // Duplicidade
        if (cadastro.NumeracaoExiste(notaFiscal.NumeroNota)) return BadRequest(new DTOs.NotaFiscalCadastroResponseDTO
        {
            Sucesso = false,
            MensagemErro = $"A nota de numeração {notaFiscal.NumeroNota} já foi cadastrada"
        });

        // Executa cadastro
        try
        {
            cadastro.CadastrarNota(notaFiscal);
        }
        catch (Exception ex)
        {
            // Log da exception
            return BadRequest(new DTOs.NotaFiscalCadastroResponseDTO
            {
                Sucesso = false,
                MensagemErro = "Falha ao cadastrar nota: " + ex.Message
            });
        }

        return Ok(new DTOs.NotaFiscalCadastroResponseDTO
        {
            Sucesso = true,
        });

    }

}
