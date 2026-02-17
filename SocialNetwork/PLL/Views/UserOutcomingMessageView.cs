using SocialNetwork.BLL.Models;

namespace SocialNetwork.PLL.Views;

public class UserOutcomingMessageView
{
    public void Show(IEnumerable<Message> outcomingMessages)
    {
        Console.WriteLine("");
        Console.WriteLine("Исходящие сообщения");
        Console.WriteLine("");
        if (outcomingMessages.Count() == 0)
        {
            Console.WriteLine("Исходящих сообщений нет");
            return;
        }

        outcomingMessages.ToList().ForEach(message =>
        {
            Console.WriteLine("Кому: {0}. Текст сообщения: {1}", message.RecipientEmail, message.Content);
        });
        Console.WriteLine("");

    }
}
