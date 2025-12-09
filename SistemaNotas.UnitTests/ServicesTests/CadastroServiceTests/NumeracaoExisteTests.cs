namespace SistemaNotas.UnitTests.ServicesTests.CadastroServiceTests;

using SistemaNotas.Server.Services;

public class NumeracaoExisteTests
{
    [Fact]
    public void Verifica_Vazio_ReturnaFalso()
    {
        // Arrange
        var service = new CadastroService();

        // Act
        var existeNumero1 = service.NumeracaoExiste(1);

        // Assert
        Assert.False(existeNumero1);
    }

    [Fact]
    public void Verifica_Adicionado_ReturnaTrue()
    {
        // Arrange
        var service = new CadastroService();
        service.CadastrarNota(new Server.DTOs.NotaFiscalCadastroRequestDTO
        {
            NumeroNota = 1,
            Cliente = "A"
        });

        // Act
        var existeNumero1 = service.NumeracaoExiste(1);

        // Assert
        Assert.True(existeNumero1);
    }
}