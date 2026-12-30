# ADR 001 — Monólito modular

Decisão aceita para a fase 1.

A equipe mantém uma única API e quatro projetos. Domain concentra invariantes sem dependências externas. Application coordena casos de uso. Infrastructure implementa persistência e serviços técnicos. Api compõe as dependências e publica os contratos HTTP.

Identidade, catálogo e aquisições compartilham o processo. Essa escolha reduz o custo de implantação e evita transações distribuídas. Em contrapartida, as mudanças exigem publicar a API inteira.

Os serviços de jogos e compras ainda estão em Infrastructure e usam memória. A evolução desses módulos deve mover a orquestração para Application e preservar os contratos de domínio.
