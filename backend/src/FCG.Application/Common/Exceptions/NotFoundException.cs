namespace FCG.Application;

/// <summary>O recurso solicitado não existe. A API traduz para HTTP 404.</summary>
public sealed class NotFoundException(string message) : Exception(message);
