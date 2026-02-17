using Moq;
using SocialNetwork.BLL.Models;
using SocialNetwork.BLL.Services;
using SocialNetwork.DAL.Repositories;
using SocialNetwork.BLL;

namespace SocialNetwork.Test;

public class MessageServiceTests
{
    private Mock<IMessageRepository> _messageRepositoryMock = null!;
    private Mock<IUserRepository> _userRepositoryMock = null!;
    private MessageService _messageService = null!;

    [SetUp]
    public void Setup()
    {
        _messageRepositoryMock = new Mock<IMessageRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();

        _messageService = new MessageService(
            _messageRepositoryMock.Object,
            _userRepositoryMock.Object);
    }

    [Test]
    public void SendMessage_ThrowsArgumentNullException_WhenContentIsNull()
    {
        var data = new MessageSendingData
        {
            Content = null!,
            RecipientEmail = "user@example.com",
            SenderId = 1
        };

        Assert.Throws<ArgumentNullException>(() => _messageService.SendMessage(data));
    }

    [Test]
    public void SendMessage_ThrowsMessageIsTooLongException_WhenContentTooLong()
    {
        var data = new MessageSendingData
        {
            Content = new string('a', 5001),
            RecipientEmail = "user@example.com",
            SenderId = 1
        };

        Assert.Throws<MessageIsTooLongException>(() => _messageService.SendMessage(data));
    }

    [Test]
    public void SendMessage_ThrowsUserNotFoundException_WhenRecipientNotFound()
    {
        var data = new MessageSendingData
        {
            Content = "Hello",
            RecipientEmail = "user@example.com",
            SenderId = 1
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.RecipientEmail))
            .Returns((ConsoleSocialNetwork.DAL.Entities.UserEntity?)null);

        Assert.Throws<UserNotFoundException>(() => _messageService.SendMessage(data));
    }

    [Test]
    public void SendMessage_ThrowsDataBaseException_WhenCreateReturnsZero()
    {
        var data = new MessageSendingData
        {
            Content = "Hello",
            RecipientEmail = "user@example.com",
            SenderId = 1
        };

        var recipient = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            id = 2,
            email = data.RecipientEmail
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.RecipientEmail))
            .Returns(recipient);

        _messageRepositoryMock
            .Setup(r => r.Create(It.IsAny<ConsoleSocialNetwork.DAL.Entities.MessageEntity>()))
            .Returns(0);

        Assert.Throws<DataBaseException>(() => _messageService.SendMessage(data));
    }

    [Test]
    public void SendMessage_CallsCreate_WhenDataIsValid()
    {
        var data = new MessageSendingData
        {
            Content = "Hello",
            RecipientEmail = "user@example.com",
            SenderId = 1
        };

        var recipient = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            id = 2,
            email = data.RecipientEmail
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.RecipientEmail))
            .Returns(recipient);

        _messageRepositoryMock
            .Setup(r => r.Create(It.IsAny<ConsoleSocialNetwork.DAL.Entities.MessageEntity>()))
            .Returns(1);

        _messageService.SendMessage(data);

        _messageRepositoryMock.Verify(r => r.Create(It.IsAny<ConsoleSocialNetwork.DAL.Entities.MessageEntity>()), Times.Once);
    }

    [Test]
    public void GetIncomingMessagesByUserId_ReturnsMappedMessages()
    {
        var userId = 1;

        var recipient = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            id = userId,
            email = "recipient@example.com"
        };

        var sender = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            id = 2,
            email = "sender@example.com"
        };

        var messageEntities = new[]
        {
            new ConsoleSocialNetwork.DAL.Entities.MessageEntity
            {
                id = 10,
                content = "Hello",
                sender_id = sender.id,
                recipient_id = recipient.id
            }
        };

        _messageRepositoryMock
            .Setup(r => r.FindByRecipientId(userId))
            .Returns(messageEntities);

        _userRepositoryMock
            .Setup(r => r.FindById(recipient.id))
            .Returns(recipient);

        _userRepositoryMock
            .Setup(r => r.FindById(sender.id))
            .Returns(sender);

        var result = _messageService.GetIncomingMessagesByUserId(userId);

        Assert.Multiple(() =>
        {
            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].Content, Is.EqualTo("Hello"));
            Assert.That(result[0].SenderEmail, Is.EqualTo(sender.email));
            Assert.That(result[0].RecipientEmail, Is.EqualTo(recipient.email));
        });
    }

    [Test]
    public void GetOutcomingMessagesByUserId_ReturnsMappedMessages()
    {
        var userId = 1;

        var sender = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            id = userId,
            email = "sender@example.com"
        };

        var recipient = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            id = 2,
            email = "recipient@example.com"
        };

        var messageEntities = new[]
        {
            new ConsoleSocialNetwork.DAL.Entities.MessageEntity
            {
                id = 10,
                content = "Hello",
                sender_id = sender.id,
                recipient_id = recipient.id
            }
        };

        _messageRepositoryMock
            .Setup(r => r.FindBySenderId(userId))
            .Returns(messageEntities);

        _userRepositoryMock
            .Setup(r => r.FindById(sender.id))
            .Returns(sender);

        _userRepositoryMock
            .Setup(r => r.FindById(recipient.id))
            .Returns(recipient);

        var result = _messageService.GetOutcomingMessagesByUserId(userId);

        Assert.Multiple(() =>
        {
            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].Content, Is.EqualTo("Hello"));
            Assert.That(result[0].SenderEmail, Is.EqualTo(sender.email));
            Assert.That(result[0].RecipientEmail, Is.EqualTo(recipient.email));
        });
    }
}

