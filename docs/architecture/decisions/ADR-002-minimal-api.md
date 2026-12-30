# ADR 002 — Minimal API versionada

Decisão aceita para a fase 1.

Os clientes passam a usar /api/v1. As rotas anteriores sem versão foram removidas. A API agrupa endpoints com MapGroup por funcionalidade e aplica a política AdminOnly às operações administrativas. A autorização consulta o usuário atual para recusar tokens de contas inativas ou com perfil divergente. Isso acrescenta uma leitura por requisição com JWT válido.

O filtro ValidateBody executa Data Annotations nos DTOs planos do .NET 8. Propriedades obrigatórias ausentes no JSON são tratadas na desserialização. O domínio continua responsável pelas invariantes. DTOs aninhados exigirão validação adicional.

O cadastro passa para POST /auth/register. A edição pessoal usa PUT /users/me. A ativação e desativação usam PATCH /users/{id}/status. Compras e histórico pessoal usam a identidade autenticada. Consultas públicas do catálogo deverão filtrar jogos inativos quando houver desativação lógica.
