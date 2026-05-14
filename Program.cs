using System;
using NotificationSystem.Factories;

namespace NotificationSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Sistema de Notificações (Factory Method) ---\n");

            // O código cliente trabalha com a fábrica abstrata, sem conhecer as classes concretas.
            NotificationFactory factory;

            // Simulação 1: Cliente quer enviar E-mail
            factory = new EmailFactory();
            factory.Notify("Olá! Seu relatório de ADS está pronto.");

            // Simulação 2: Cliente quer enviar SMS
            factory = new SmsFactory();
            factory.Notify("Código de verificação: 4582");

            Console.WriteLine("\nExecução finalizada. Pressione qualquer tecla para sair.");
            Console.ReadKey();
        }
    }
}