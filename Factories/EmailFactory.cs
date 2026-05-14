using NotificationSystem.Interfaces;
using NotificationSystem.Products;

namespace NotificationSystem.Factories
{
    public class EmailFactory : NotificationFactory
    {
        public override INotification CreateNotification()
        {
            return new EmailNotification();
        }
    }
}