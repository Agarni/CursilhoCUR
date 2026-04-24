using Microsoft.EntityFrameworkCore;
using MCC_CUR_NET9.Models;

namespace MCC_CUR_NET9.Dados;

public class DatabaseInitializationService
{
    public static async Task InitializeDatabaseAsync()
    {
        System.Diagnostics.Debug.WriteLine("DatabaseInitializationService: Iniciando inicialização do banco");
        using var context = new CursilhoDbContext();
        
        // Aplica migrations pendentes
        await context.Database.MigrateAsync();
        System.Diagnostics.Debug.WriteLine("DatabaseInitializationService: Migrations aplicadas");
        
        // Executa carga inicial se necessário
        await SeedDataAsync(context);
        System.Diagnostics.Debug.WriteLine("DatabaseInitializationService: Inicialização concluída");
    }

    private static async Task SeedDataAsync(CursilhoDbContext context)
    {
        // Carga inicial de Cidades
        if (!await context.Cidades.AnyAsync())
        {
            await context.Cidades.AddAsync(new Cidade { NomeCidade = "Jaboticabal", CidadeAtiva = true });
            await context.SaveChangesAsync();
        }

        // Carga inicial de Mensagens
        if (!await context.Mensagens.AnyAsync())
        {
            var mensagens = new[]
            {
                new Mensagem { NomeMensagem = "Inicial", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "O Sentido da Vida", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "A Graça", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Jesus Cristo, Homem e Deus Libertador", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "A Graça", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Sacramentos", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Sacramento do Matrimônio", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "O Cristão Comprometido", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Explicação do Método", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Levantamento do Ver", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Levantamento do Discernir", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Levantamento do Agir", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Esperança", EhMeditacao = false, MensagemAtiva = true },
                
                // Meditações
                new Mensagem { NomeMensagem = "Um olhar sobre si mesmo", EhMeditacao = true, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Um Pai rico em misericórdia", EhMeditacao = true, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Os Encontros com Cristo", EhMeditacao = true, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Maria: Mãe de Deus e da Igreja", EhMeditacao = true, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Oração", EhMeditacao = true, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "A Semeadura e a Ceia do Senhor", EhMeditacao = true, MensagemAtiva = true },
            };

            await context.Mensagens.AddRangeAsync(mensagens);
            await context.SaveChangesAsync();
        }

        // Carga inicial de Cursilhos
        if (!await context.Cursilhos.AnyAsync())
        {
            // Busca primeira cidade para associar aos cursilhos (opcional)
            var primeiraCidade = await context.Cidades.FirstOrDefaultAsync();

            var cursilhos = new[]
            {
                new Cursilho
                {
                    DescricaoCursilho = "Cursilho",
                    TemaCursilho = "Peregrinos da Esperança",
                    LemaCursilho = "Alegrai-vos sempre no Senhor",
                    DataInicioCUR = DateTime.Now.AddMonths(1).AddDays(-2),
                    DataFimCUR = DateTime.Now.AddMonths(1),
                    TaxaResponsavel = 0,
                    TaxaCursilhista = 0,
                    CidadeId = primeiraCidade?.CidadeId
                },
            };

            await context.Cursilhos.AddRangeAsync(cursilhos);
            await context.SaveChangesAsync();
        }

        // Carga inicial de Grupos
        if (!await context.Grupos.AnyAsync())
        {
            // Busca cursilhos para associar aos grupos
            var cursilhos = await context.Cursilhos.ToListAsync();
            if (cursilhos.Count > 0)
            {
                var grupos = new[]
                {
                    new Grupo { Nome = "Grupo São Pedro", CursilhoId = cursilhos[0].CursilhoId },
                    new Grupo { Nome = "Grupo São Paulo", CursilhoId = cursilhos[0].CursilhoId },
                    new Grupo { Nome = "Grupo Santa Maria", CursilhoId = cursilhos.Count > 1 ? cursilhos[1].CursilhoId : cursilhos[0].CursilhoId },
                    new Grupo { Nome = "Grupo Santo Antônio", CursilhoId = cursilhos.Count > 1 ? cursilhos[1].CursilhoId : cursilhos[0].CursilhoId },
                    new Grupo { Nome = "Grupo Nossa Senhora", CursilhoId = cursilhos.Count > 2 ? cursilhos[2].CursilhoId : cursilhos[0].CursilhoId }
                };

                await context.Grupos.AddRangeAsync(grupos);
                await context.SaveChangesAsync();
                System.Diagnostics.Debug.WriteLine($"DatabaseInitializationService: Criados {grupos.Length} grupos de exemplo");
            }
        }
    }
}