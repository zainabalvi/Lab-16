
using System;

public class SmsSender : IMessageSender
{
    public void SendMessage(string message)
    {
        Console.WriteLine("SMS: " + message);
    }
}
