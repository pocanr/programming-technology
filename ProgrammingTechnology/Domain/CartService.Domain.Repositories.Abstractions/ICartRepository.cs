using Domain.Base;

namespace CartService.Domain.Repositories.Abstractions;

public interface ICartRepository : IRepository<Cart, Guid>
{
    Task<Cart?> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken);
}
