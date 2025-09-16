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
            var cidades = new[]
            {
                new Cidade { NomeCidade = "São Paulo", CidadeAtiva = true },
                new Cidade { NomeCidade = "Rio de Janeiro", CidadeAtiva = true },
                new Cidade { NomeCidade = "Belo Horizonte", CidadeAtiva = true },
                new Cidade { NomeCidade = "Salvador", CidadeAtiva = true },
                new Cidade { NomeCidade = "Brasília", CidadeAtiva = true },
                new Cidade { NomeCidade = "Fortaleza", CidadeAtiva = true },
                new Cidade { NomeCidade = "Recife", CidadeAtiva = true },
                new Cidade { NomeCidade = "Porto Alegre", CidadeAtiva = true },
                new Cidade { NomeCidade = "Curitiba", CidadeAtiva = true },
                new Cidade { NomeCidade = "Goiânia", CidadeAtiva = true }
            };

            await context.Cidades.AddRangeAsync(cidades);
            await context.SaveChangesAsync();
        }

        // Carga inicial de Mensagens
        if (!await context.Mensagens.AnyAsync())
        {
            var mensagens = new[]
            {
                new Mensagem { NomeMensagem = "Ideais", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Piedade", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Estudo", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Ação", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Dirigentes", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Ambiente", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Cristão em seu Ambiente", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Vida em Graça", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Sacramentos", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Figura de Cristo", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Apostolado Seglar", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Cristão em Comunidade", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Hora Santa", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Clausura", EhMeditacao = false, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Quarta Dia", EhMeditacao = false, MensagemAtiva = true },
                
                // Meditações
                new Mensagem { NomeMensagem = "Três Olhadas de Cristo", EhMeditacao = true, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Pecado", EhMeditacao = true, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Prodigal", EhMeditacao = true, MensagemAtiva = true },
                new Mensagem { NomeMensagem = "Obstacles to Grace", EhMeditacao = true, MensagemAtiva = true }
            };

            await context.Mensagens.AddRangeAsync(mensagens);
            await context.SaveChangesAsync();
        }

        // Carga inicial de Cursilhos
        if (!await context.Cursilhos.AnyAsync())
        {
            // Busca primeira cidade para associar aos cursilhos
            var primeiraCidade = await context.Cidades.FirstAsync();

            var cursilhos = new[]
            {
                new Cursilho
                {
                    DescricaoCursilho = "91º Cursilho Feminino",
                    TemaCursilho = "Perseverança na Fé",
                    LemaCursilho = "Com Jesus, sempre em frente!",
                    DataInicioCUR = new DateTime(2024, 3, 15),
                    DataFimCUR = new DateTime(2024, 3, 17),
                    CidadeId = primeiraCidade.CidadeId
                },
                new Cursilho
                {
                    DescricaoCursilho = "90º Cursilho Masculino",
                    TemaCursilho = "Coragem para Testemunhar",
                    LemaCursilho = "Sede corajosos na fé!",
                    DataInicioCUR = new DateTime(2024, 4, 5),
                    DataFimCUR = new DateTime(2024, 4, 7),
                    CidadeId = primeiraCidade.CidadeId
                },
                new Cursilho
                {
                    DescricaoCursilho = "92º Cursilho Feminino",
                    TemaCursilho = "Unidos na Esperança",
                    LemaCursilho = "Esperança que não decepciona!",
                    DataInicioCUR = new DateTime(2024, 9, 15),
                    DataFimCUR = new DateTime(2024, 9, 17),
                    CidadeId = primeiraCidade.CidadeId
                }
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