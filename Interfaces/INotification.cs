namespace NotificationSystem.Interfaces
{
    // O Produto define a interface das operações que todos os produtos concretos devem implementar.
    public interface INotification
    {
        void Send(string message);
    }
}