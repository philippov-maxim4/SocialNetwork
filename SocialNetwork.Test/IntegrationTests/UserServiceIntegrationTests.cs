using System;
using NUnit.Framework;
using SocialNetwork.BLL.Models;
using SocialNetwork.BLL.Services;

namespace SocialNetwork.Test;

/// <summary>
/// Интеграционные тесты для полного сценария регистрации и аутентификации пользователя.
/// Используются настоящие сервисы и репозитории, которые работают с реальной БД.
/// </summary>
public class UserServiceIntegrationTests
{
    private UserService _userService = null!;

    [SetUp]
    public void SetUp()
    {
        // Используем конструктор без параметров — он создаст реальные репозитории/сервисы
        _userService = new UserService();
    }

    [Test]
    public void RegisterAndAuthenticate_User_WorksWithRealDatabase()
    {
        var email = $"int_{Guid.NewGuid():N}@example.com";

        var registrationData = new UserRegistrationData
        {
            FirstName = "Integration",
            LastName = "User",
            Email = email,
            Password = "password123"
        };

        // Регистрация должна пройти без исключений
        _userService.Register(registrationData);

        var authData = new UserAuthenticationData
        {
            Email = email,
            Password = "password123"
        };

        var user = _userService.Authenticate(authData);

        Assert.Multiple(() =>
        {
            Assert.That(user, Is.Not.Null);
            Assert.That(user.Email, Is.EqualTo(email));
            Assert.That(user.FirstName, Is.EqualTo("Integration"));
            Assert.That(user.LastName, Is.EqualTo("User"));
        });
    }
}

