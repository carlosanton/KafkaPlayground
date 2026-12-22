using Microsoft.VisualStudio.TestTools.UnitTesting;
using Notifications.Domain;

namespace Notifications.Tests;

[TestClass]
public sealed class NotificationTests
{
    [TestMethod]
    public void Constructor_PreservesOrderId()
    {
        var orderId = Guid.NewGuid();

        var notification = new Notification(Guid.NewGuid(), orderId, "user@example.org", NotificationStatus.Pending);

        Assert.AreEqual(orderId, notification.OrderId);
    }
}
