# FIAP Cloud Games · Frontend

Aplicação React 19 com TypeScript, Vite, Tailwind CSS e React Router. As fontes Inter e Space Grotesk são distribuídas pelo próprio build. A ilustração vetorial está em `src/assets/orbit.svg`.

## Execução local

1. Inicie o PostgreSQL e a API conforme o [README do backend](../backend/README.md). Verifique o Swagger em http://localhost:5013/swagger.
2. Use Node.js 24 e npm. Dentro de `frontend`, execute `npm ci` e depois `npm run dev`.
3. Abra http://localhost:5173. Use o nome localhost para corresponder à origem permitida pela API.
4. Para mudar a URL da API, copie `.env.example` para `.env.local`, ajuste `VITE_API_URL` mantendo o sufixo `/api/v1` e reinicie o Vite. Variáveis VITE_ são públicas. Nunca inclua chaves ou senhas.

## Fluxo implementado

- `/register` valida os dados com React Hook Form e Zod e envia apenas nome, e-mail e senha para POST /auth/register.
- `/login` chama POST /auth/login. O cadastro bem-sucedido redireciona para essa tela.
- `/profile` consulta GET /auth/me via TanStack Query e exibe nome, e-mail e perfil de acesso. A edição da conta e a loja ainda estão pendentes.

O token permanece em memória. Recarregar a página ou sair encerra a sessão local. Ao expirar ou receber 401 na consulta da conta, o cliente volta ao login. A saída limpa o cache local. O servidor ainda não oferece renovação ou revogação do JWT.

O servidor que hospedar o build em produção deve encaminhar rotas do React Router para index.html e servir a aplicação e a API por HTTPS.

## Verificação

- `npm test` executa os testes de validação com o executor nativo do Node.
- `npm run lint` verifica os arquivos TypeScript do frontend.
- `npm run build` verifica os tipos e gera os arquivos de produção em dist.

Para conferir a integração, cadastre um usuário de teste, repita o cadastro e verifique o conflito, tente uma senha incorreta e depois a correta. Confira os dados da conta, saia e abra /profile novamente. A aplicação deve pedir novo login.
