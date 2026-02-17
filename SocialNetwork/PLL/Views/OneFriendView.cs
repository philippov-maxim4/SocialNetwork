using SocialNetwork.BLL;
using SocialNetwork.BLL.Models;
using SocialNetwork.BLL.Services;
using SocialNetwork.PLL.Heplers;

namespace SocialNetwork.PLL.Views;
public class OneFriendView
{
    UserService userService;
    MessageService messageService;
    FriendService friendService;
    public OneFriendView(MessageService messageService, UserService userService, FriendService friendService)
    {
        this.messageService = messageService;
        this.userService = userService;
        this.friendService = friendService;
    }

    public void Show(User friend, User user)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("");
        Console.WriteLine("Информация о профиле друга");
        Console.WriteLine("Идентификатор: {0}", friend.Id);
        Console.WriteLine("Зовут: {0}", friend.FirstName);
        Console.WriteLine("Фамилия: {0}", friend.LastName);
        Console.WriteLine("Почтовый адрес: {0}", friend.Email);
        Console.WriteLine("Ссылка на фото: {0}", friend.Photo);
        Console.WriteLine("Любимый фильм: {0}", friend.FavoriteMovie);
        Console.WriteLine("Любимая книга: {0}", friend.FavoriteBook);
        Console.WriteLine("Любимая книга: {0}", friend.FavoriteBook);
        Console.ForegroundColor = ConsoleColor.White;

        Console.WriteLine("");
        Console.WriteLine("Назад - 0");
        Console.WriteLine("Написать сообщение - 1");
        Console.WriteLine("Удалить из друзей - 2");
        Console.WriteLine("");
        var s = Console.ReadLine();

        switch (s)
        {
            case "1":
                Program.messageSendingView.Show(user, friend.Email);
                break;
            case "2":
                FriendRequestData requestData = new FriendRequestData() { RecipientEmail = friend.Email, SenderId= user.Id };
                try
                {
                    friendService.DeleteFriend(requestData);
                    SuccessMessage.Show("Друг удалён");
                    break;
                }
                catch (Exception)
                {
                    ErrorMessage.Show("Произошла ошибка");
                    break;
                }
            case "0":
                break;
        }
      
    }
}
