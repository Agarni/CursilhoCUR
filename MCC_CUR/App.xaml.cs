using MCC_CUR.Data;
using MCC_CUR.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace MCC_CUR
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static Parametrizacao Parametros { get; set; }

        public App()
        {
            App.Current.DispatcherUnhandledException += Application_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            try
            {
                using (DBCursilho ctx = new DBCursilho())
                {
                    // Atualizando cidades
                    if (ctx.Cidades.Count() == 0)
                    {
                        var cidades = new List<Cidade>()
                    {
                        new Cidade() { NomeCidade = "Jaboticabal", CidadeAtiva = 1},
                        new Cidade() { NomeCidade = "Monte Alto", CidadeAtiva = 1},
                        new Cidade() { NomeCidade = "Pirangi", CidadeAtiva = 1},
                        new Cidade() { NomeCidade = "Bebedouro", CidadeAtiva = 1},
                        new Cidade() { NomeCidade = "Viradouro", CidadeAtiva = 1},
                        new Cidade() { NomeCidade = "Vista Alegre do Alto", CidadeAtiva = 1},
                        new Cidade() { NomeCidade = "Taquaritinga", CidadeAtiva = 1},
                        new Cidade() { NomeCidade = "Taquaral", CidadeAtiva = 1},
                        new Cidade() { NomeCidade = "Monte Azul Paulista", CidadeAtiva = 1}
                    };

                        ctx.Cidades.AddRange(cidades);
                        ctx.SaveChanges();
                    }

                    // Atualizando cursilhos
                    var cursilho = ctx.Cursilhos.FirstOrDefault();
                    if (cursilho == null)
                    {
                        cursilho = new Cursilho()
                        {
                            DescricaoCursilho = "Cursilho de Cristandade",
                            Cidade = ctx.Cidades.FirstOrDefault(),
                            DataInicioCUR = DateTime.Now.AddDays(15),
                            DataFimCUR = DateTime.Now.AddDays(17),
                            TemaCursilho = "A nossa sorte está em fazer parte da família de Deus"
                        };

                        ctx.Cursilhos.Add(cursilho);
                        ctx.SaveChanges();
                    }

                    // Atualizando parametrizações
                    var parametros = ctx.Parametros.FirstOrDefault();
                    if (parametros == null)
                    {
                        parametros = new Parametrizacao()
                        {
                            Cursilho = ctx.Cursilhos.FirstOrDefault(),
                            CoordenadorGED = "Coordenador do GED"
                        };

                        ctx.Parametros.Add(parametros);
                        ctx.SaveChanges();
                    }

                    // Populando Grupos
                    if (ctx.Grupos.Count() == 0)
                    {
                        var cursilhoAtual = ctx.Cursilhos.FirstOrDefault();
                        var grupos = new List<Grupo>()
                    {
                        new Grupo() { Cursilho = parametros.Cursilho, Nome = "#Sem Grupo#" },
                        new Grupo() { Cursilho = parametros.Cursilho, Nome = "Grupo 1" }
                    };

                        ctx.Grupos.AddRange(grupos);
                        ctx.SaveChanges();
                    }

                    if (ctx.Grupos.FirstOrDefault(g => g.CursilhoId == parametros.Cursilho.CursilhoId &&
                        g.Nome.ToUpper().Contains("#SEM GRUPO#")) == null)
                    {
                        ctx.Grupos.Add(new Grupo()
                        {
                            CursilhoId = parametros.Cursilho.CursilhoId,
                            Nome = "#Sem Grupo#"
                        });
                        ctx.SaveChanges();
                    }

                    // Populando Mensagens
                    if (ctx.Mensagens.Count() == 0)
                    {
                        var mensagens = new List<Mensagem>()
                        {
                            new Mensagem() { NomeMensagem = "#Não dará mensagem#", MensagemAtiva = true },
                            new Mensagem() { NomeMensagem = "Inicial", MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "O Pai Rico Em Misericórdia / Um Olhar Sobre Si Mesmo", MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "Os Encontros Com Cristo", EhMeditacao = true, MensagemAtiva = true },
                            new Mensagem() { NomeMensagem = "O Sentido Da Vida", MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "O Plano de Deus - A Graça", MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "Jesus Cristo, Homem e Deus Libertador", MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "Igreja: Comunidade do Povo de Deus", MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "Sacramentos", MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "Sacramentos - Matrimônio", MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "Maria: Mãe de Deus e da Igreja", EhMeditacao = true, MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "Oração", EhMeditacao = true, MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "A Semeadura e a Vinha do Senhor", EhMeditacao = true, MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "O Cristão Comprometido", MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "Explicação do método Ver, Discernir e Agir", MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "Ver", MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "Discernir", MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "Agir", MensagemAtiva = true},
                            new Mensagem() { NomeMensagem = "Esperança", MensagemAtiva = true}
                        };

                        ctx.Mensagens.AddRange(mensagens);
                        ctx.SaveChanges();
                    }

                    // Criando um responsável
                    var responsavel = ctx.Responsaveis.FirstOrDefault();
                    if (responsavel == null)
                    {
                        responsavel = new Responsavel()
                        {
                            Nome = "Jesus de Nazaré",
                            NomeCracha = "Jesus",
                            Profissao = "Carpinteiro",
                            Cursilho = ctx.Cursilhos.FirstOrDefault(),
                            Equipe = Equipe.Vanguarda,
                            Cidade = ctx.Cidades.FirstOrDefault(),
                            Grupo = ctx.Grupos.FirstOrDefault(),
                            Mensagem = ctx.Mensagens.FirstOrDefault(x => x.NomeMensagem.Contains("Esperança"))
                        };

                        ctx.Responsaveis.Add(responsavel);
                        ctx.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gerar dados iniciais:" + Environment.NewLine + Environment.NewLine +
                    ex.InnerException?.StackTrace ?? ex.StackTrace, "Dados iniciais",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            MessageBox.Show((e.ExceptionObject as Exception).Message + Environment.NewLine +
                Environment.NewLine + "Aplicação será encerrada", "Erro inesperado na aplicação", MessageBoxButton.OK, MessageBoxImage.Error);
            App.Current.Shutdown();
        }

        private void Application_DispatcherUnhandledException(object sender,
            System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show(e.Exception.Message + Environment.NewLine +
                Environment.NewLine + "Aplicação será encerrada", "Erro na aplicação", MessageBoxButton.OK, MessageBoxImage.Error);
            App.Current.Shutdown();
        }
    }
}
