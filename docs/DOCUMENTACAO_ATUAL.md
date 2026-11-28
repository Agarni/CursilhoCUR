# Estado atual dos cadastros e próximos passos

Este documento reúne os ajustes recentes nas telas de cadastro e GED. Para instalação e uso, consulte o [guia atual](GUIA_ATUAL.md). Os documentos de etapas anteriores estão em `historico/` e podem conter informações ou pendências já superadas.

## Ajustes nas telas

- Os formulários de responsáveis, grupos, cursilhos e mensagens usam um objeto de edição disponível mesmo quando não há uma seleção, evitando erros de binding durante a abertura e o fechamento dos formulários.
- Os textos da cidade e do grupo selecionados em Cadastros e do cursilho padrão em Grupos tratam seleções ausentes.
- Os botões de edição e exclusão das listas de cursilhistas e responsáveis encaminham o registro selecionado aos comandos correspondentes. A atualização das listas não troca mais temporariamente o contexto de dados da tela.
- O formulário de mensagens e meditações segue o padrão visual dos demais cadastros. O nome é obrigatório e falhas ao salvar são apresentadas ao usuário, mantendo o formulário aberto.
- As confirmações e mensagens de erro na exclusão de cursilhos e mensagens usam o serviço de diálogos compartilhado. Quando um cursilho possui grupos, candidatos ou responsáveis associados, é solicitada uma confirmação adicional antes da exclusão dos registros relacionados.
- Os cadastros apresentam mensagens para campos obrigatórios e limites definidos nos modelos. Cursilhos verificam a ordem das datas e taxas negativas; cursilhistas e responsáveis verificam a data de nascimento. Uma falha de validação ou de salvamento mantém o formulário aberto.
- Os períodos de inscrição e do cursilho têm datas independentes; as inscrições devem terminar antes do início do cursilho. Em registros anteriores à atualização, as datas de inscrição permanecem vazias até serem informadas na edição.
- A exclusão de mensagens consulta os responsáveis associados no banco e é impedida enquanto houver vínculos.
- As taxas são verificadas antes da gravação: valores inválidos, negativos, com mais de duas casas decimais ou acima do limite são recusados.
- Ao abrir os formulários de cadastro, a rolagem retorna ao início e a primeira aba é selecionada. Após salvar um cursilho, a navegação permanece na seção que estava aberta.
- Foram removidas mensagens de depuração rotineiras, preservando o registro de falhas para diagnóstico.
- A aplicação foi reorganizada como CursilhoCUR; o caminho de dados e a identidade das instalações existentes foram preservados.
- A aplicação e as verificações usam .NET 11. As dependências diretas foram atualizadas; a migração e a geração de PDF são verificadas com dados temporários.

## Validação

O projeto pode ser compilado com `dotnet build src/CursilhoCUR/CursilhoCUR.csproj --no-restore`. As verificações automatizadas são executadas conforme o [guia atual](GUIA_ATUAL.md) e usam um banco temporário. A aplicação reorganizada e o retorno dos formulários ao início foram confirmados em uso. Os instaladores macOS arm64 e Windows x64 foram gerados em diretórios temporários; a instalação sobre versões existentes e a aparência dos PDFs ainda precisam de conferência.

## Próximos passos

1. Validar os formulários em execução, inclusive entradas nas taxas e exclusões com e sem vínculos.
2. Ampliar as verificações automatizadas para criação e edição dos demais cadastros.
3. Definir conforme a necessidade de uso se os relatórios precisam de filtro para um grupo específico, logo configurável ou novos formatos. Já existe um relatório organizado por grupos.
4. Validar os instaladores finais e sua atualização sobre uma instalação existente. O modo `universal` do script macOS gera dois instaladores separados, identificados como arm64 e x64.
