using SocialNetwork.BLL.Models;

namespace SocialNetwork.PLL.Views;

public class UserIncomingMessageView
{
    public void Show(IEnumerable<Message> incomingMessages)
    {
        Console.WriteLine("");
        Console.WriteLine("Входящие сообщения");

        if (incomingMessages.Count() == 0)
        {
            Console.WriteLine("Входящих сообщений нет");
            return;
        }

        Console.WriteLine("");
        incomingMessages.ToList().ForEach(message =>
        {
            Console.WriteLine("От кого: {0}. Текст сообщения: {1}", message.SenderEmail, message.Content);
        });
        Console.WriteLine("");
    }
}
