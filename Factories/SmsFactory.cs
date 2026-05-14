using NotificationSystem.Interfaces;
using NotificationSystem.Products;

namespace NotificationSystem.Factories
{
    public class SmsFactory : NotificationFactory
    {
        public override INotification CreateNotification()
        {
            return new SmsNotification();
        }
    }
}