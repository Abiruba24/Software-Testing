# Lab 05 – Useful Moq patterns

```csharp
repo.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
    .ReturnsAsync((int id) => new Order(id, 100m));

repo.Verify(x => x.SaveAsync(It.IsAny<Order>()), Times.Never);
```
Use mocks to isolate the unit under test. Do not mock every simple data object or the class being tested.
