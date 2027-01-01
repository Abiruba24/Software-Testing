namespace OrderService;
public record Order(int Id, decimal Total);
public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id);
    Task SaveAsync(Order order);
}
public class OrderManager(IOrderRepository repository)
{
    public async Task<decimal> GetTotalAsync(int id)
    {
        var order = await repository.GetByIdAsync(id);
        if (order is null) throw new KeyNotFoundException("Order not found.");
        return order.Total;
    }
    public Task SaveAsync(Order order)
    {
        if (order.Total <= 0) throw new ArgumentOutOfRangeException(nameof(order.Total));
        return repository.SaveAsync(order);
    }
}
