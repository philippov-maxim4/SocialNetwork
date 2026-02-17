using SocialNetwork.BLL;
using SocialNetwork.BLL.Models;
using SocialNetwork.BLL.Services;
using SocialNetwork.PLL.Heplers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialNetwork.PLL.Views;
public class FriendRequestSendingView
{
    UserService userService;
    FriendService friendService;
    public FriendRequestSendingView(FriendService friendService, UserService userService)
    {
        this.friendService = friendService;
        this.userService = userService;
    }


    public void Show(User user)
    {
        var requestData = new FriendRequestData();

        Console.Write("Введите почтовый адрес друга: ");
        requestData.RecipientEmail = Console.ReadLine();
        
        requestData.SenderId = user.Id;

        try
        {
            friendService.SendRequest(requestData);

            SuccessMessage.Show("Друг добавлен");

            user = userService.FindById(user.Id);
        }

        catch (UserNotFoundException)
        {
            ErrorMessage.Show("Пользователь не найден!");
        }

        catch (EmailInvalidException)
        {
            ErrorMessage.Show("Введите корректное значение email!");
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

