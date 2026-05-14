using System;
using NotificationSystem.Interfaces;

namespace NotificationSystem.Products
{
    public class SmsNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"[SMS] Enviando mensagem via celular: {message}");
        }
    }
}