using System;

namespace OOPS_Questions_Practice_in_CSharp
{
    public interface INotification
    {
        void send(string message);
    }
    public class EmailNotification:INotification
    {
        public void send(string message)
        {
            Console.WriteLine("email sent : " + message);
        }
    }
    public class SMSNotification : INotification
    {
        public void send(string message)
        {
            Console.WriteLine("email sent : " + message);
        }
    }
    public class PushNotification : INotification
    {
        public void send(string message)
        {
            Console.WriteLine("email sent : " + message);
        }
    }
    public class NotificationService
    {
        private readonly INotification _notification;
        public NotificationService(INotification notification)
        {
            _notification = notification;
        }
        public void Notify(string message)
        {
            _notification.send(message);
        }

    }
    internal class Notification_System
    {
        static void Main(string[] args)
        {
            NotificationService emailService = new NotificationService(new EmailNotification());
            emailService.Notify("Hello via Email!");

            NotificationService smsService = new NotificationService(new SMSNotification());
            smsService.Notify("Hello via SMS!");

            NotificationService pushService = new NotificationService(new PushNotification());
            pushService.Notify("Hello via Push!");
        }
    }
}

