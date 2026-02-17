using System;
using NUnit.Framework;
using SocialNetwork.BLL.Models;
using SocialNetwork.BLL.Services;

namespace SocialNetwork.Test;

/// <summary>
/// Интеграционные тесты для сценариев добавления и чтения друзей.
/// Используются реальные сервисы и репозитории.
/// </summary>
public class FriendServiceIntegrationTests
{
    private UserService _userService = null!;
    private FriendService _friendService = null!;

    [SetUp]
    public void SetUp()
    {
        _userService = new UserService();
        _friendService = new FriendService();
    }

    [Test]
    public void SendRequest_AndGetFriends_WorksWithRealDatabase()
    {
        // Создаём двух пользователей
        var userEmail = $"user_{Guid.NewGuid():N}@example.com";
        var friendEmail = $"friend_{Guid.NewGuid():N}@example.com";

        _userService.Register(new UserRegistrationData
        {
            FirstName = "User",
            LastName = "One",
            Email = userEmail,
            Password = "password123"
        });

        _userService.Register(new UserRegistrationData
        {
            FirstName = "Friend",
            LastName = "Two",
            Email = friendEmail,
            Password = "password123"
        });

        var user = _userService.FindByEmail(userEmail);
        var friend = _userService.FindByEmail(friendEmail);

        var request = new FriendRequestData
        {
            SenderId = user.Id,
            RecipientEmail = friend.Email
        };

        // Отправляем запрос в друзья
        _friendService.SendRequest(request);

        // Читаем список друзей пользователя
        var friends = _friendService.GetFriendsByUserId(user.Id);

        Assert.Multiple(() =>
        {
            Assert.That(friends, Is.Not.Empty, "У пользователя должен появиться хотя бы один друг.");
            Assert.That(
                friends,
                Has.Some.Matches<Friend>(f =>
                    f.Email == friend.Email &&
                    f.FirstName == friend.FirstName &&
                    f.LastName == friend.LastName),
                "В списке друзей не найден ожидаемый пользователь.");
        });
    }
}

