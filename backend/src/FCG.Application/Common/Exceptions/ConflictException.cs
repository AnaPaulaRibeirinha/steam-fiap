namespace FCG.Application;

/// <summary>A operação conflita com o estado atual (ex.: e-mail já cadastrado). A API traduz para HTTP 409.</summary>
public sealed class ConflictException(string message) : Exception(message);
