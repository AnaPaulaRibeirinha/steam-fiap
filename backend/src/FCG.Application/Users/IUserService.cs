namespace FCG.Application;

public interface IUserService { Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken cancellationToken); Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken); }
