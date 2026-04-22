
namespace LabAPI.Services;



public class ConsoleMessenger : IMessageService
{
    public void SendMessage(string message)
    {
        Console.WriteLine(message);
    }
}