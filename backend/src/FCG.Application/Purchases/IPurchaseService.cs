namespace FCG.Application;

public interface IPurchaseService { Task<PurchaseResponse> CreateAsync(CreatePurchaseRequest request, CancellationToken cancellationToken); Task<IReadOnlyList<PurchaseResponse>> GetByUserAsync(Guid userId, CancellationToken cancellationToken); }
