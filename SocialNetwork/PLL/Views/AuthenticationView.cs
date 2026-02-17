using SocialNetwork.BLL;
using SocialNetwork.BLL.Models;
using SocialNetwork.BLL.Services;
using SocialNetwork.PLL.Heplers;
using SocialNetwork.PLL.Views;

namespace SocialNetwork.PLL.View;

public class AuthenticationView
{
    UserService _userService;

    public AuthenticationView(UserService userService)
    {
        _userService = userService;
    }

    public void Show()
    {
        var authenticationData = new UserAuthenticationData();

        Console.WriteLine("Введите почтовый адрес:");
        authenticationData.Email = Console.ReadLine();

        Console.WriteLine("Введите пароль:");
        authenticationData.Password = Console.ReadLine();

        try
        {
            var user = _userService.Authenticate(authenticationData);

            SuccessMessage.Show("Вы успешно вошли в социальную сеть!");
            SuccessMessage.Show("Добро пожаловать " + user.FirstName);

           Program.userMenuView.Show(user);
        }

        catch (WrongPasswordException)
        {
            ErrorMessage.Show("Пароль не корректный!");
        }

        catch (UserNotFoundException)
        {
            ErrorMessage.Show("Пользователь не найден!");
        }
    }
}
