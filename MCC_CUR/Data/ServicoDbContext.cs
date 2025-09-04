using MCC_CUR.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCC_CUR.Data
{
    public static class ServicoDbContext
    {
        public enum TipoListaResponsaveis
        {
            Vanguarda,
            Retaguarda,
            Todos
        }

        public static List<CursilhistaDTO> GetCursilhistas(bool listarCandidatos = true,
            bool listarResponsaveis = true)
        {
            List<CursilhistaDTO> dados = new List<CursilhistaDTO>();
            using (DBCursilho ctx = new DBCursilho())
            {
                if (listarCandidatos)
                {
                    var dsCandidatos = ctx.Candidatos.Where(c => c.CursilhoId == App.Parametros.CursilhoId)
                        .Select(x => new CursilhistaDTO
                        {
                            CursilhoRealizado = x.Cursilho.DescricaoCursilho,
                            Nome = x.Nome,
                            NomeCracha = x.NomeCracha,
                            NomeCidade = x.CandidatoCidade.NomeCidade,
                            NomeGrupo = x.Grupo.Nome,
                        }).ToList();

                    dados.AddRange(dsCandidatos);
                }

                if (listarResponsaveis)
                {
                    dados.AddRange(GetResponsaveis(TipoListaResponsaveis.Todos));
                }
            }

            return dados;
        }

        public static List<CursilhistaDTO> GetResponsaveis(TipoListaResponsaveis tipoListaResponsaveis)
        {
            List<CursilhistaDTO> lst = new List<CursilhistaDTO>();

            using (DBCursilho ctx = new DBCursilho())
            {
                IQueryable<Responsavel> lstResponsaveis;

                if (tipoListaResponsaveis == TipoListaResponsaveis.Todos)
                {
                    lstResponsaveis = ctx.Responsaveis.Where(c => c.CursilhoId == App.Parametros.CursilhoId);
                }
                else
                {
                    if (tipoListaResponsaveis == TipoListaResponsaveis.Vanguarda)
                    {
                        lstResponsaveis = ctx.Responsaveis.Where(c => c.CursilhoId == App.Parametros.CursilhoId
                            && c.Equipe == Equipe.Vanguarda);
                    }
                    else
                    {
                        lstResponsaveis = ctx.Responsaveis.Where(c => c.CursilhoId == App.Parametros.CursilhoId
                            && c.Equipe == Equipe.Retaguarda);
                    }
                }

                lst = lstResponsaveis.Select(x => new CursilhistaDTO
                {
                    CursilhoRealizado = x.Cursilho.DescricaoCursilho,
                    Nome = x.Nome,
                    NomeCracha = x.NomeCracha,
                    NomeCidade = x.Cidade.NomeCidade,
                    EquipeAtuacao = x.Equipe,
                    DescricaoFuncao = x.Funcao,
                    EquipeFuncional = x.EquipeFuncional,
                    NomeGrupo = x.Grupo.Nome,
                    Mensagem = x.Mensagem.NomeMensagem
                }).ToList();
            }

            return lst;
        }
    }
}
