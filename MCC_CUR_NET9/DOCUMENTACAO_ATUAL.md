# Estado atual dos cadastros e próximos passos

Este documento reúne os ajustes recentes nas telas de cadastro e GED. Os demais arquivos Markdown da raiz registram etapas anteriores da migração e podem conter informações ou pendências já superadas.

## Ajustes nas telas

- Os formulários de responsáveis, grupos, cursilhos e mensagens usam um objeto de edição disponível mesmo quando não há uma seleção, evitando erros de binding durante a abertura e o fechamento dos formulários.
- Os textos da cidade e do grupo selecionados em Cadastros e do cursilho padrão em Grupos tratam seleções ausentes.
- Os botões de edição e exclusão das listas de cursilhistas e responsáveis encaminham o registro selecionado aos comandos correspondentes. A atualização das listas não troca mais temporariamente o contexto de dados da tela.
- O formulário de mensagens e meditações segue o padrão visual dos demais cadastros. O nome é obrigatório e falhas ao salvar são apresentadas ao usuário, mantendo o formulário aberto.
- As confirmações e mensagens de erro na exclusão de cursilhos e mensagens usam o serviço de diálogos compartilhado. Quando um cursilho possui grupos, candidatos ou responsáveis associados, é solicitada uma confirmação adicional antes da exclusão dos registros relacionados.

## Validação

O projeto pode ser compilado com `dotnet build MCC_CUR_NET9/MCC_CUR_NET9.csproj --no-restore`. Além da compilação, a validação funcional deve cobrir a abertura e o fechamento dos formulários, a edição e a exclusão nas listas e os diálogos para registros com vínculos.

## Próximos passos

1. Levantar as regras de validação dos cadastros e tratar campos obrigatórios, datas e valores de forma consistente.
2. Adicionar testes automatizados aos fluxos de criação, edição e exclusão, incluindo registros vinculados.
3. Revisar a detecção de responsáveis associados antes da exclusão de mensagens, verificando os vínculos persistidos no banco.
4. Avaliar as melhorias de relatórios documentadas em [RELATORIO_CURSILHISTAS.md](RELATORIO_CURSILHISTAS.md), conforme as necessidades de uso.
5. Consolidar gradualmente os documentos históricos e atualizar informações de instalação e uso.
