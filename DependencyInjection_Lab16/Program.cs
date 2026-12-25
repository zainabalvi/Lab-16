
using System;

class Program
{
    static void Main(string[] args)
    {
        // Create Sms Sender
        IMessageSender sender = new SmsSender();

        // Inject dependency into MessageService
        MessageService service =
            new MessageService(sender);

        // Send notification
        service.Notify();

        Console.ReadLine();
    }
}
