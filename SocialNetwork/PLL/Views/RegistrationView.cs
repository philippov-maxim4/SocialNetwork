using SocialNetwork.BLL;
using SocialNetwork.BLL.Models;
using SocialNetwork.BLL.Services;
using SocialNetwork.PLL.Heplers;

namespace SocialNetwork.PLL.Views;

public class RegistrationView
{
    UserService userService;
    public RegistrationView(UserService userService)
    {
        this.userService = userService;
    }
    public void Show()
    {
        var userRegistrationData = new UserRegistrationData();
        string message;
        Console.WriteLine("Для создания нового профиля введите ваше имя:");
        userRegistrationData.FirstName = Console.ReadLine();

        Console.Write("Ваша фамилия:");
        userRegistrationData.LastName = Console.ReadLine();

        Console.Write("Пароль:");
        userRegistrationData.Password = Console.ReadLine();

        Console.Write("Почтовый адрес:");

        userRegistrationData.Email = Console.ReadLine();
        try
        {
            userService.Register(userRegistrationData);
            SuccessMessage.Show("Регистрация произошла успешно");
        }
        catch (ArgumentNullException)
        {
            ErrorMessage.Show("Поля не должны быть пустыми");
        }
        catch (PasswordInvalidException)
        {
            ErrorMessage.Show("Пароль должен быть больше 8 символов");

        }
        catch (UserExistsException)
        {
            ErrorMessage.Show("Пользователь с таким email существует");
        }
        catch (EmailInvalidException)
        {
            ErrorMessage.Show("Введите корректный email");
        }
        catch (DataBaseException)
        {
            ErrorMessage.Show("Произошла ошибка при регистрации");
        }
        catch (Exception)
        {
            ErrorMessage.Show("Произошла неизвеcтная ошибка");
        }
    }
}
