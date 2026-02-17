using SocialNetwork.BLL;
using SocialNetwork.BLL.Models;
using SocialNetwork.BLL.Services;
using SocialNetwork.PLL.Heplers;

namespace SocialNetwork.PLL.Views;
public class MessageSendingView
{
    UserService userService;
    MessageService messageService;
    public MessageSendingView(MessageService messageService, UserService userService)
    {
        this.messageService = messageService;
        this.userService = userService;
    }


    public void Show(User user)
    {
        var messageSendingData = new MessageSendingData();

        Console.Write("Введите почтовый адрес получателя: ");
        messageSendingData.RecipientEmail = Console.ReadLine();

        Console.WriteLine("Введите сообщение (не больше 5000 символов): ");
        messageSendingData.Content = Console.ReadLine();

        messageSendingData.SenderId = user.Id;

        try
        {
            messageService.SendMessage(messageSendingData);

            SuccessMessage.Show("Сообщение успешно отправлено!");

            user = userService.FindById(user.Id);
        }

        catch (UserNotFoundException)
        {
            ErrorMessage.Show("Пользователь не найден!");
        }

        catch (ArgumentNullException)
        {
            ErrorMessage.Show("Введите корректное значение!");
        }
        catch (MessageIsTooLongException)
        {
            ErrorMessage.Show("Сообщение слишком длинное");
        }
        catch (DataBaseException)
        {
            ErrorMessage.Show("Ошибка при записи сообщения");
        }
        catch (Exception)
        {
            ErrorMessage.Show("Произошла неизвесная ошибка");
        }

    }



    public void Show(User user, string mail)
    {
        var messageSendingData = new MessageSendingData();

        messageSendingData.RecipientEmail = mail;

        Console.WriteLine("Введите сообщение (не больше 5000 символов): ");
        messageSendingData.Content = Console.ReadLine();

        messageSendingData.SenderId = user.Id;

        try
        {
            messageService.SendMessage(messageSendingData);

            SuccessMessage.Show("Сообщение успешно отправлено!");

            user = userService.FindById(user.Id);
        }

        catch (UserNotFoundException)
        {
            ErrorMessage.Show("Пользователь не найден!");
        }

        catch (ArgumentNullException)
        {
            ErrorMessage.Show("Введите корректное значение!");
        }
        catch (MessageIsTooLongException)
        {
            ErrorMessage.Show("Сообщение слишком длинное");
        }
        catch (DataBaseException)
        {
            ErrorMessage.Show("Ошибка при записи сообщения");
        }
        catch (Exception)
        {
            ErrorMessage.Show("Произошла неизвесная ошибка");
        }

    }
}
