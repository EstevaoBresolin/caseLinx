using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(AppDbContext context, ILogger logger)
    {
        var migrations = context.Database.GetMigrations();
        if (!migrations.Any())
        {
            throw new InvalidOperationException("Nenhuma migration encontrada. Gere uma migration com 'dotnet ef migrations add <Nome>' antes de iniciar a API.");
        }

        await context.Database.MigrateAsync();

        if (await context.Arquivos.AnyAsync())
        {
            return;
        }

        var dadosIniciais = new List<Arquivo>
        {
            new()
            {
                TipoDeRegistro = 1,
                DataProcessamento = new DateTime(2019, 5, 26),
                Estabelecimento = "32165487",
                Empresa = "FagammonCard",
                Sequência = "0002451",
                PeriodoInicial = null,
                PeriodoFinal = null
            },
            new()
            {
                TipoDeRegistro = 0,
                Estabelecimento = "0987564321",
                DataProcessamento = new DateTime(2019, 6, 26),
                PeriodoInicial = new DateTime(2019, 6, 25),
                PeriodoFinal = new DateTime(2019, 6, 25),
                Sequência = "0000001",
                Empresa = "UfCard"
            }
        };

        context.Arquivos.AddRange(dadosIniciais);
        await context.SaveChangesAsync();
        logger.LogInformation("Dados iniciais de Arquivos inseridos com sucesso.");
    }
}
