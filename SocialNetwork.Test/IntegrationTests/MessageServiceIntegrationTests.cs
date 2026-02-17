using System;
using NUnit.Framework;
using SocialNetwork.BLL.Models;
using SocialNetwork.BLL.Services;

namespace SocialNetwork.Test;

/// <summary>
/// Интеграционные тесты для сценариев отправки и чтения сообщений.
/// Используются реальные сервисы и репозитории с работой по настоящей БД.
/// </summary>
public class MessageServiceIntegrationTests
{
    private UserService _userService = null!;
    private MessageService _messageService = null!;

    [SetUp]
    public void SetUp()
    {
        _userService = new UserService();
        _messageService = new MessageService();
    }

    [Test]
    public void SendMessage_AndReadBack_ThroughServices_WorksWithRealDatabase()
    {
        // Создаём два реальных пользователя
        var senderEmail = $"sender_{Guid.NewGuid():N}@example.com";
        var recipientEmail = $"recipient_{Guid.NewGuid():N}@example.com";

        _userService.Register(new UserRegistrationData
        {
            FirstName = "Sender",
            LastName = "User",
            Email = senderEmail,
            Password = "password123"
        });

        _userService.Register(new UserRegistrationData
        {
            FirstName = "Recipient",
            LastName = "User",
            Email = recipientEmail,
            Password = "password123"
        });

        var sender = _userService.FindByEmail(senderEmail);
        var recipient = _userService.FindByEmail(recipientEmail);

        var content = $"Hello at {DateTime.UtcNow:O}";

        var sendingData = new MessageSendingData
        {
            Content = content,
            SenderId = sender.Id,
            RecipientEmail = recipient.Email
        };

        // Отправляем сообщение через реальный MessageService
        _messageService.SendMessage(sendingData);

        // Читаем входящие для получателя и исходящие для отправителя
        var incoming = _messageService.GetIncomingMessagesByUserId(recipient.Id);
        var outgoing = _messageService.GetOutcomingMessagesByUserId(sender.Id);

        Assert.Multiple(() =>
        {
            Assert.That(incoming, Is.Not.Empty, "У получателя должно быть хотя бы одно входящее сообщение.");
            Assert.That(outgoing, Is.Not.Empty, "У отправителя должно быть хотя бы одно исходящее сообщение.");

            Assert.That(
                incoming,
                Has.Some.Matches<Message>(m =>
                    m.Content == content &&
                    m.SenderEmail == sender.Email &&
                    m.RecipientEmail == recipient.Email),
                "Во входящих не найдено ожидаемое сообщение.");

            Assert.That(
                outgoing,
                Has.Some.Matches<Message>(m =>
                    m.Content == content &&
                    m.SenderEmail == sender.Email &&
                    m.RecipientEmail == recipient.Email),
                "В исходящих не найдено ожидаемое сообщение.");
        });
    }
}

