using System;
using NotificationSystem.Interfaces;

namespace NotificationSystem.Products
{
    public class EmailNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"[E-mail] Enviando mensagem: {message}");
        }
    }
}