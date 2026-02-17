using Moq;
using SocialNetwork.BLL.Models;
using SocialNetwork.BLL.Services;
using SocialNetwork.DAL.Repositories;
using SocialNetwork.BLL;

namespace SocialNetwork.Test;

public class FriendServiceTests
{
    private Mock<IUserRepository> _userRepositoryMock = null!;
    private Mock<IFriendRepository> _friendRepositoryMock = null!;
    private FriendService _friendService = null!;

    [SetUp]
    public void Setup()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _friendRepositoryMock = new Mock<IFriendRepository>();

        _friendService = new FriendService(
            _userRepositoryMock.Object,
            _friendRepositoryMock.Object);
    }

    [Test]
    public void GetFriendsByUserId_ReturnsMappedFriends()
    {
        var userId = 1;

        var friendUser = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            id = 2,
            firstname = "FriendFirst",
            lastname = "FriendLast",
            email = "friend@example.com"
        };

        var friendEntities = new[]
        {
            new ConsoleSocialNetwork.DAL.Entities.FriendEntity
            {
                id = 10,
                user_id = userId,
                friend_id = friendUser.id
            }
        };

        _friendRepositoryMock
            .Setup(r => r.FindAllByUserId(userId))
            .Returns(friendEntities);

        _userRepositoryMock
            .Setup(r => r.FindById(friendUser.id))
            .Returns(friendUser);

        var result = _friendService.GetFriendsByUserId(userId);

        Assert.Multiple(() =>
        {
            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].FirstName, Is.EqualTo(friendUser.firstname));
            Assert.That(result[0].LastName, Is.EqualTo(friendUser.lastname));
            Assert.That(result[0].Email, Is.EqualTo(friendUser.email));
        });
    }

    [Test]
    public void SendRequest_ThrowsEmailInvalidException_WhenEmailInvalid()
    {
        var data = new FriendRequestData
        {
            SenderId = 1,
            RecipientEmail = "not-an-email"
        };

        Assert.Throws<EmailInvalidException>(() => _friendService.SendRequest(data));
    }

    [Test]
    public void SendRequest_ThrowsUserNotFoundException_WhenRecipientNotFound()
    {
        var data = new FriendRequestData
        {
            SenderId = 1,
            RecipientEmail = "friend@example.com"
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.RecipientEmail))
            .Returns((ConsoleSocialNetwork.DAL.Entities.UserEntity?)null);

        Assert.Throws<UserNotFoundException>(() => _friendService.SendRequest(data));
    }

    [Test]
    public void SendRequest_ThrowsDataBaseException_WhenCreateReturnsZero()
    {
        var data = new FriendRequestData
        {
            SenderId = 1,
            RecipientEmail = "friend@example.com"
        };

        var friendUser = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            id = 2,
            email = data.RecipientEmail
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.RecipientEmail))
            .Returns(friendUser);

        _friendRepositoryMock
            .Setup(r => r.Create(It.IsAny<ConsoleSocialNetwork.DAL.Entities.FriendEntity>()))
            .Returns(0);

        Assert.Throws<DataBaseException>(() => _friendService.SendRequest(data));
    }

    [Test]
    public void SendRequest_CallsCreate_WhenDataIsValid()
    {
        var data = new FriendRequestData
        {
            SenderId = 1,
            RecipientEmail = "friend@example.com"
        };

        var friendUser = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            id = 2,
            email = data.RecipientEmail
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.RecipientEmail))
            .Returns(friendUser);

        _friendRepositoryMock
            .Setup(r => r.Create(It.IsAny<ConsoleSocialNetwork.DAL.Entities.FriendEntity>()))
            .Returns(1);

        _friendService.SendRequest(data);

        _friendRepositoryMock.Verify(r => r.Create(It.IsAny<ConsoleSocialNetwork.DAL.Entities.FriendEntity>()), Times.Once);
    }

    [Test]
    public void DeleteFriend_ThrowsEmailInvalidException_WhenEmailInvalid()
    {
        var data = new FriendRequestData
        {
            SenderId = 1,
            RecipientEmail = "not-an-email"
        };

        Assert.Throws<EmailInvalidException>(() => _friendService.DeleteFriend(data));
    }

    [Test]
    public void DeleteFriend_ThrowsUserNotFoundException_WhenRecipientNotFound()
    {
        var data = new FriendRequestData
        {
            SenderId = 1,
            RecipientEmail = "friend@example.com"
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.RecipientEmail))
            .Returns((ConsoleSocialNetwork.DAL.Entities.UserEntity?)null);

        Assert.Throws<UserNotFoundException>(() => _friendService.DeleteFriend(data));
    }

    [Test]
    public void DeleteFriend_ThrowsFriendNotFound_WhenFriendRelationNotFound()
    {
        var data = new FriendRequestData
        {
            SenderId = 1,
            RecipientEmail = "friend@example.com"
        };

        var friendUser = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            id = 2,
            email = data.RecipientEmail
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.RecipientEmail))
            .Returns(friendUser);

        _friendRepositoryMock
            .Setup(r => r.FindAllByUserId(data.SenderId))
            .Returns(Array.Empty<ConsoleSocialNetwork.DAL.Entities.FriendEntity>());

        Assert.Throws<FriendNotFound>(() => _friendService.DeleteFriend(data));
    }

    [Test]
    public void DeleteFriend_ThrowsDataBaseException_WhenDeleteReturnsZero()
    {
        var data = new FriendRequestData
        {
            SenderId = 1,
            RecipientEmail = "friend@example.com"
        };

        var friendUser = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            id = 2,
            email = data.RecipientEmail
        };

        var friendRelation = new ConsoleSocialNetwork.DAL.Entities.FriendEntity
        {
            id = 10,
            user_id = data.SenderId,
            friend_id = friendUser.id
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.RecipientEmail))
            .Returns(friendUser);

        _friendRepositoryMock
            .Setup(r => r.FindAllByUserId(data.SenderId))
            .Returns(new[] { friendRelation });

        _friendRepositoryMock
            .Setup(r => r.Delete(friendRelation.id))
            .Returns(0);

        Assert.Throws<DataBaseException>(() => _friendService.DeleteFriend(data));
    }

    [Test]
    public void DeleteFriend_CallsDelete_WhenDataIsValid()
    {
        var data = new FriendRequestData
        {
            SenderId = 1,
            RecipientEmail = "friend@example.com"
        };

        var friendUser = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            id = 2,
            email = data.RecipientEmail
        };

        var friendRelation = new ConsoleSocialNetwork.DAL.Entities.FriendEntity
        {
            id = 10,
            user_id = data.SenderId,
            friend_id = friendUser.id
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.RecipientEmail))
            .Returns(friendUser);

        _friendRepositoryMock
            .Setup(r => r.FindAllByUserId(data.SenderId))
            .Returns(new[] { friendRelation });

        _friendRepositoryMock
            .Setup(r => r.Delete(friendRelation.id))
            .Returns(1);

        _friendService.DeleteFriend(data);

        _friendRepositoryMock.Verify(r => r.Delete(friendRelation.id), Times.Once);
    }
}

