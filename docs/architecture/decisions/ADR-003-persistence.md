# ADR 003 — Persistência híbrida

Decisão adotada para a fase 1. Cada agregado tem um único banco responsável por suas gravações.

| Dados | Banco | Motivo |
| --- | --- | --- |
| Usuários e aquisições | PostgreSQL com EF Core 8 | Integridade referencial, unicidade de aquisição e migrations versionadas |
| Jogos | MongoDB 8 com MongoDB.Driver | Leitura e atualização por documento, índices e evolução do catálogo |
| Promoções | MongoDB, planejado | Campanhas com listas de jogos e períodos de validade |
| Biblioteca | Consulta derivada, planejada | Ler aquisições do usuário e buscar jogos em lote, incluindo desativados |

## Alternativas e restrições

O [provider MongoDB para EF Core 8](https://www.nuget.org/packages/MongoDB.EntityFrameworkCore/8.0.0) tem destino net8.0. Sua [documentação de limitações](https://www.mongodb.com/docs/entity-framework/current/limitations/) aponta restrições em projeções e ausência de migrations do EF Core. A avaliação do provider foi documental. O código do catálogo usa o driver oficial 3.14.2 para controlar a representação BSON, índices e consultas diretamente.

O PostgreSQL já existente atende à necessidade de migrations em usuários e aquisições. O catálogo usa criação idempotente de índices. Mudanças futuras de formato dos documentos exigirão scripts próprios. Dapper permanece opcional para relatórios SQL se medições justificarem seu uso. A equipe deve confirmar o enquadramento acadêmico com a FIAP.

## Fluxo e consistência

1. A API valida o JWT e o estado da conta no PostgreSQL.
2. O serviço lê o documento do jogo no MongoDB. A disponibilidade e o preço são os da leitura, inclusive se o administrador alterar o jogo antes do commit. Se a consulta falhar, a compra não prossegue.
3. A compra grava somente no PostgreSQL. O valor original, o desconto (atualmente zero) e o valor final ficam registrados. A restrição de preço garante o fechamento da conta.
4. A FK de usuário restringe exclusão. GameId referencia o UUID do documento sem FK entre bancos. A API desativa o documento em vez de excluí-lo.
5. O índice UX_Purchases_UserId_GameId protege contra duplicatas simultâneas. A violação específica retorna 409. Não existe transação distribuída.

Custos operacionais incluem duas conexões, dois backups e restauração coordenada. A inicialização padrão depende dos dois bancos. Não houve conversão de dados do armazenamento anterior de jogos e compras, que era volátil.

## Evidências e limites

HybridPersistenceTests cria bases exclusivas com nomes aleatórios, aplica migrations e índices e usa HTTP para conferir login, criação e consulta de jogo, slug único, data UTC, compras concorrentes, preço persistido, desativação e histórico. A suíte foi executada em PostgreSQL 17 e MongoDB 8 locais. As instruções estão no [README do backend](../../../backend/README.md).

Ainda precisam de implementação e validação os filtros avançados, a paginação no servidor, as promoções simultâneas, a biblioteca e as agregações do dashboard.
