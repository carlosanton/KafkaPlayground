using Microsoft.VisualStudio.TestTools.UnitTesting;
using Inventory.Domain;

namespace Inventory.Tests;

[TestClass]
public sealed class StockItemTests
{
    [TestMethod]
    public void Constructor_PreservesProductId()
    {
        var productId = Guid.NewGuid();

        var stockItem = new StockItem(productId, 0);

        Assert.AreEqual(productId, stockItem.ProductId);
    }
}
