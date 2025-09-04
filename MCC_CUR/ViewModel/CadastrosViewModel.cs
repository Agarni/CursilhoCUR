using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MCC_CUR.Models;
using MCC_CUR.Data;
using MCC_CUR.View;
using MCC_CUR.Domain;
using System.Windows.Controls;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;

namespace MCC_CUR.ViewModel
{
    public class CadastrosViewModel : ViewModelBase
    {
        #region Propriedades
        public TabItem[] Opcoes { get; }
        #endregion Propriedades

        #region Variáveis globais
        private object _cadastro;
        #endregion Variáveis globais

        #region Variáveis de binding
        private TabItem _opcaoSelecionada;
        public TabItem OpcaoSelecionada
        {
            get => _opcaoSelecionada;
            set
            {
                if (_opcaoSelecionada == value)
                    return;

                _opcaoSelecionada = value;
                RaisePropertyChanged(() => OpcaoSelecionada);
                _cadastro = _opcaoSelecionada.Content;
                var dataContext = ((UserControl)_cadastro).DataContext;

                if (_cadastro.GetType() == typeof(CandidatosView))
                {
                    ((CandidatosViewModel)dataContext).CarregarCidades();
                }
            }
        }
        private BindingList<Cidade> _ListaCidadesSelecionaveis;
        public BindingList<Cidade> ListaCidadesSelecionaveis
        {
            get => _ListaCidadesSelecionaveis;
            set
            {
                if (value == _ListaCidadesSelecionaveis)
                    return;

                _ListaCidadesSelecionaveis = value;
                RaisePropertyChanged(() => ListaCidadesSelecionaveis);
            }
        }
        private Cidade _cidadeSelecionada;
        public Cidade CidadeSelecionada
        {
            get => _cidadeSelecionada;
            set
            {
                if (_cidadeSelecionada == value)
                    return;

                _cidadeSelecionada = value;
                RaisePropertyChanged(() => CidadeSelecionada);
            }
        }
        #endregion Variáveis de binding

        public CadastrosViewModel()
        {
            Opcoes = new[]
            {
                new TabItem { Header = "Candidatos", Content = new CandidatosView()},
                new TabItem { Header = "Responsáveis", Content = new ResponsaveisView(),
                    DataContext = new ResponsaveisViewModel(this)},
                new TabItem { Header = "Grupos", Content = new GruposView(),
                    DataContext = new GruposViewModel(this)},
                new TabItem { Header = "Cursilhos", Content = new CursilhosView(),
                    DataContext = new CursilhosViewModel(this)}/*,
                new TabItem { Header = "Cadastros básicos", Content = new CadBasicosView()},*/
            };
        }

        public BindingList<Grupo> ListarGrupos()
        {
            var grupos = new BindingList<Grupo>();

            using (var ctx = new DBCursilho())
            {
                grupos = new BindingList<Grupo>(ctx.Grupos
                    .Where(g => g.Cursilho.CursilhoId == App.Parametros.CursilhoId)
                    .OrderBy(g => g.Nome).ToList());
            }

            return grupos;
        }

        public BindingList<Cidade> ListarCidadesSelecionaveis()
        {
            var cidades = new List<Cidade>()
            {
                new Cidade()
                {
                    CidadeId = 0, NomeCidade = "Todas cidades"
                }
            };

            using (var DbContext = new DBCursilho())
            {
                DbContext.Cidades.Where(x => x.CidadeAtiva == 1).OrderBy(x => x.NomeCidade).Load();
                cidades.AddRange(DbContext.Cidades.Local);
            }

            return new BindingList<Cidade>(cidades);
        }

        public BindingList<Mensagem> ListarMensagens()
        {
            var mensagens = new BindingList<Mensagem>();

            using (var ctx = new DBCursilho())
            {
                mensagens = new BindingList<Mensagem>(ctx.Mensagens
                    .Where(m => m.MensagemAtiva)
                    .OrderBy(g => g.NomeMensagem).ToList());
            }

            return mensagens;
        }
    }
}
