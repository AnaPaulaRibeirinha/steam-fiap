namespace FCG.Domain;

/// <summary>Níveis de acesso da plataforma.</summary>
public enum UserRole
{
    /// <summary>Acessa a plataforma e a biblioteca de jogos.</summary>
    User = 1,

    /// <summary>Cadastra jogos, administra usuários e cria promoções.</summary>
    Administrator = 2
}
