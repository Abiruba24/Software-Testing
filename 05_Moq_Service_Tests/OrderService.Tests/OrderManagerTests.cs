using Moq;
using OrderService;
using Xunit;

public class OrderManagerTests
{
    [Fact]
    public async Task GetTotalAsync_WhenOrderExists_ReturnsTotal()
    {
        var repo = new Mock<IOrderRepository>();
        repo.Setup(x => x.GetByIdAsync(7)).ReturnsAsync(new Order(7, 1250m));
        var service = new OrderManager(repo.Object);

        var result = await service.GetTotalAsync(7);

        Assert.Equal(1250m, result);
        repo.Verify(x => x.GetByIdAsync(It.Is<int>(id => id == 7)), Times.Once);
    }

    [Fact]
    public async Task SaveAsync_ValidOrder_CallsRepository()
    {
        var repo = new Mock<IOrderRepository>();
        var service = new OrderManager(repo.Object);
        var order = new Order(10, 500m);

        await service.SaveAsync(order);

        repo.Verify(x => x.SaveAsync(It.Is<Order>(o => o.Id == 10 && o.Total == 500m)), Times.Once);
    }
}
