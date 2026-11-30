# Guia atual de instalação e uso

## Requisitos e execução

- SDK .NET 11 e um ambiente gráfico compatível com Avalonia.
- Acesso às dependências NuGet na primeira restauração.
- Para os pacotes macOS, a versão mínima indicada é macOS 15, conforme o suporte do .NET 11.

Na raiz do projeto, execute:

```sh
dotnet restore src/CursilhoCUR/CursilhoCUR.csproj
dotnet run --project src/CursilhoCUR/CursilhoCUR.csproj
```

O banco SQLite padrão fica na pasta de dados locais do usuário, em `MCC_CUR/cursilho.db`. O caminho pode ser alterado nas configurações da aplicação. A inicialização aplica as migrações pendentes; mantenha uma cópia de segurança antes de atualizar uma instalação com dados importantes.

## Uso básico

Selecione o cursilho padrão na janela principal. Em Cadastros, gerencie cidades e cursilhistas; em GED, gerencie responsáveis, grupos, mensagens e cursilhos. Os períodos de inscrição e do cursilho são independentes, e as inscrições devem terminar antes do cursilho. Registros antigos precisam receber as datas de inscrição ao serem editados.

Em Relatórios e Impressões, escolha o tipo de relatório e gere o PDF. Existem opções de quadrante, relatório organizado por grupos, listas de cursilhistas, quartos e financeiro por cidade. A aplicação abre o PDF gerado no visualizador padrão.

## Crachás e capas

Na tela **Crachás e capas**, escolha cursilhistas ou responsáveis, defina a largura, a altura, as margens e o espaçamento dos crachás em milímetros. Escolha uma imagem PNG ou JPEG e sua posição, inclusive marca d’água com opacidade ajustável. O limite por imagem pode ser definido entre 1 e 25 MB; arquivos maiores devem ser reduzidos ou o limite ajustado.

As capas dos responsáveis usam uma imagem comum e são geradas individualmente para os integrantes da Vanguarda, com equipe funcional, função, nome e cidade. A imagem selecionada é usada como fundo dessas capas. Marque ou desmarque as opções para incluir o nome do cursilho, o período e o tema/lema; cada capa permanece em uma única página. Personalize também o texto, o título e o tamanho da imagem da capa do quadrante nessa mesma tela. Para incluir a capa no quadrante, marque a opção na tela de impressões: ela usa a imagem e o título da capa salvos para o cursilho.

Use **Salvar configurações do cursilho** para manter as opções e imagens no banco de dados; gerar crachás ou capas também salva as opções. Cada cursilho possui suas próprias configurações. Para guardar uma imagem selecionada, salve antes de trocar de cursilho. Sem imagem personalizada, o sistema utiliza o logotipo disponível no aplicativo. As mensagens de geração aparecem na própria tela.


## Verificações automatizadas

```sh
dotnet run --project tests/CursilhoCUR.Verificacoes/CursilhoCUR.Verificacoes.csproj
```

As verificações usam bancos temporários e cobrem a proteção de mensagens vinculadas, exclusão sem vínculos, limites de cadastro, datas, taxas, atualização de um banco anterior, persistência das configurações de impressão e geração de relatórios, crachás e capas em PDF. A interface e a aparência dos PDFs ainda exigem conferência visual.

## Documentos históricos

Os arquivos Markdown em `docs/historico/` registram fases anteriores da migração e podem conter versões antigas, informações divergentes ou problemas de codificação. Para o estado corrente, consulte [DOCUMENTACAO_ATUAL.md](DOCUMENTACAO_ATUAL.md) e este guia.
