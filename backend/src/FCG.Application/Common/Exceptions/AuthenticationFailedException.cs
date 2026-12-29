namespace FCG.Application;

/// <summary>Credenciais inválidas ou usuário sem permissão de acesso. A API traduz para HTTP 401.</summary>
public sealed class AuthenticationFailedException(string message = "E-mail ou senha inválidos.") : Exception(message);
