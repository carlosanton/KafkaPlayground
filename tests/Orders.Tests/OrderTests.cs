using Microsoft.VisualStudio.TestTools.UnitTesting;
using Orders.Domain;

namespace Orders.Tests;

[TestClass]
public sealed class OrderTests
{
    [TestMethod]
    public void Constructor_PreservesProductId()
    {
        var productId = Guid.NewGuid();

        var order = new Order(Guid.NewGuid(), Guid.NewGuid(), [new OrderLine(productId, 2)], OrderStatus.Pending);

        Assert.AreEqual(productId, order.Lines.Single().ProductId);
    }
}
