namespace SistemaNotas.Server.Controllers;

using Microsoft.AspNetCore.Mvc;
using SistemaNotas.Server.Services;

[Controller]
[Route("/api/notas")]
public class ListagemControllers : ControllerBase
{
    private readonly ICadastroService cadastro;

    public ListagemControllers(ICadastroService cadastro)
    {
        this.cadastro = cadastro;
    }

    [HttpGet()]
    public IActionResult ListarNotas()
    {
        var listagemNotas = cadastro.ListarTodasNotas();
        return Ok(listagemNotas);
    }

}
