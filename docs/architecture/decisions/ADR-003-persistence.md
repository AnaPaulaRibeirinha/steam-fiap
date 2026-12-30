# ADR 003 — Persistência em avaliação

Decisão provisória. Manter PostgreSQL, EF Core e as migrations de usuários durante a avaliação do MongoDB. Nenhum segundo banco foi adicionado.

O [provider 8.0.0](https://www.nuget.org/packages/MongoDB.EntityFrameworkCore/8.0.0) declara suporte ao net8.0 e exige EF Core a partir de 8.0.4. Isso indica compatibilidade de destino com o projeto, sem comprovar que as consultas do FCG são traduzidas. A versão para a prova de conceito ainda precisa ser selecionada e testada.

A [documentação do MongoDB](https://www.mongodb.com/docs/entity-framework/current/limitations/) informa que o provider não suporta migrations do EF Core. Scripts versionados para documentos e índices não satisfazem automaticamente o requisito acadêmico de migrations. Confirmar o critério com a FIAP. Não usar Dapper diretamente com MongoDB.

## Critérios da prova de conceito pendente

- Persistir e recarregar GUIDs, e-mail normalizado, valores monetários decimais, datas UTC e listas de gêneros e plataformas.
- Testar índices únicos de e-mail, slug e (usuário, jogo). Disparar duas compras simultâneas e verificar uma gravação e um conflito.
- Verificar filtros combinados, ordenação estável e paginação no servidor. Inspecionar as consultas geradas.
- Aplicar o maior desconto vigente e conferir o valor histórico após alteração de preço.
- Derivar a biblioteca das compras incluindo jogos desativados e validar agregações do dashboard.
- Registrar por operação a versão testada, resultado, limitações e eventual necessidade do driver oficial.

Se migrations forem obrigatórias, avaliar manter usuários e aquisições no PostgreSQL e catálogo e promoções no MongoDB. Essa alternativa exige resolver consistência de preço e disponibilidade entre bancos e obter aprovação prévia do grupo.
