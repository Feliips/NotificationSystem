using NotificationSystem.Interfaces;

namespace NotificationSystem.Factories
{
    // A classe Creator declara o método de fábrica que deve retornar um objeto do tipo INotification.
    public abstract class NotificationFactory
    {
        public abstract INotification CreateNotification();

        // Opcional: Lógica de negócio que usa o produto criado pela fábrica
        public void Notify(string message)
        {
            var notification = CreateNotification();
            notification.Send(message);
        }
    }
}