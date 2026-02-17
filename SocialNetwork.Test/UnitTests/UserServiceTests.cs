using Moq;
using SocialNetwork.BLL.Models;
using SocialNetwork.BLL.Services;
using SocialNetwork.DAL.Repositories;
using SocialNetwork.BLL;

namespace SocialNetwork.Test;

public class UserServiceTests
{
    private Mock<IUserRepository> _userRepositoryMock = null!;
    private Mock<MessageService> _messageServiceMock = null!;
    private Mock<FriendService> _friendServiceMock = null!;
    private UserService _userService = null!;

    [SetUp]
    public void Setup()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _messageServiceMock = new Mock<MessageService>();
        _friendServiceMock = new Mock<FriendService>();

        _userService = new UserService(
            _userRepositoryMock.Object,
            _messageServiceMock.Object,
            _friendServiceMock.Object);
    }

    [Test]
    public void Register_ThrowsArgumentNullException_WhenFirstNameIsNull()
    {
        var data = new UserRegistrationData
        {
            FirstName = null!,
            LastName = "Last",
            Email = "test@example.com",
            Password = "password123"
        };

        Assert.Throws<ArgumentNullException>(() => _userService.Register(data));
    }

    [Test]
    public void Register_ThrowsPasswordInvalidException_WhenPasswordTooShort()
    {
        var data = new UserRegistrationData
        {
            FirstName = "First",
            LastName = "Last",
            Email = "test@example.com",
            Password = "short"
        };

        Assert.Throws<PasswordInvalidException>(() => _userService.Register(data));
    }

    [Test]
    public void Register_ThrowsEmailInvalidException_WhenEmailInvalid()
    {
        var data = new UserRegistrationData
        {
            FirstName = "First",
            LastName = "Last",
            Email = "not-an-email",
            Password = "password123"
        };

        Assert.Throws<EmailInvalidException>(() => _userService.Register(data));
    }

    [Test]
    public void Register_ThrowsUserExistsException_WhenUserAlreadyExists()
    {
        var data = new UserRegistrationData
        {
            FirstName = "First",
            LastName = "Last",
            Email = "test@example.com",
            Password = "password123"
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.Email))
            .Returns(new ConsoleSocialNetwork.DAL.Entities.UserEntity());

        Assert.Throws<UserExistsException>(() => _userService.Register(data));
    }

    [Test]
    public void Register_ThrowsDataBaseException_WhenCreateReturnsZero()
    {
        var data = new UserRegistrationData
        {
            FirstName = "First",
            LastName = "Last",
            Email = "test@example.com",
            Password = "password123"
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.Email))
            .Returns((ConsoleSocialNetwork.DAL.Entities.UserEntity?)null);

        _userRepositoryMock
            .Setup(r => r.Create(It.IsAny<ConsoleSocialNetwork.DAL.Entities.UserEntity>()))
            .Returns(0);

        Assert.Throws<DataBaseException>(() => _userService.Register(data));
    }

    [Test]
    public void Register_CallsRepositoryCreate_WhenDataIsValid()
    {
        var data = new UserRegistrationData
        {
            FirstName = "First",
            LastName = "Last",
            Email = "test@example.com",
            Password = "password123"
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.Email))
            .Returns((ConsoleSocialNetwork.DAL.Entities.UserEntity?)null);

        _userRepositoryMock
            .Setup(r => r.Create(It.IsAny<ConsoleSocialNetwork.DAL.Entities.UserEntity>()))
            .Returns(1);

        _userService.Register(data);

        _userRepositoryMock.Verify(r => r.Create(It.IsAny<ConsoleSocialNetwork.DAL.Entities.UserEntity>()), Times.Once);
    }

    [Test]
    public void Authenticate_ThrowsUserNotFoundException_WhenUserDoesNotExist()
    {
        var data = new UserAuthenticationData
        {
            Email = "notfound@example.com",
            Password = "password123"
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.Email))
            .Returns((ConsoleSocialNetwork.DAL.Entities.UserEntity?)null);

        Assert.Throws<UserNotFoundException>(() => _userService.Authenticate(data));
    }

    [Test]
    public void Authenticate_ThrowsWrongPasswordException_WhenPasswordDoesNotMatch()
    {
        var data = new UserAuthenticationData
        {
            Email = "user@example.com",
            Password = "wrong"
        };

        var userEntity = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            email = data.Email,
            password = "correct"
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.Email))
            .Returns(userEntity);

        Assert.Throws<WrongPasswordException>(() => _userService.Authenticate(data));
    }

    [Test]
    public void Authenticate_ReturnsUser_WhenCredentialsAreValid()
    {
        var data = new UserAuthenticationData
        {
            Email = "user@example.com",
            Password = "password123"
        };

        var userEntity = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            id = 1,
            firstname = "First",
            lastname = "Last",
            email = data.Email,
            password = data.Password
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(data.Email))
            .Returns(userEntity);

        _messageServiceMock
            .Setup(m => m.GetIncomingMessagesByUserId(userEntity.id))
            .Returns(new List<Message>());

        _messageServiceMock
            .Setup(m => m.GetOutcomingMessagesByUserId(userEntity.id))
            .Returns(new List<Message>());

        _friendServiceMock
            .Setup(f => f.GetFriendsByUserId(userEntity.id))
            .Returns(new List<Friend>());

        var result = _userService.Authenticate(data);

        Assert.Multiple(() =>
        {
            Assert.That(result.Email, Is.EqualTo(data.Email));
            Assert.That(result.Id, Is.EqualTo(userEntity.id));
        });
    }

    [Test]
    public void FindByEmail_ThrowsUserNotFoundException_WhenUserDoesNotExist()
    {
        var email = "notfound@example.com";

        _userRepositoryMock
            .Setup(r => r.FindByEmail(email))
            .Returns((ConsoleSocialNetwork.DAL.Entities.UserEntity?)null);

        Assert.Throws<UserNotFoundException>(() => _userService.FindByEmail(email));
    }

    [Test]
    public void FindByEmail_ReturnsUser_WhenUserExists()
    {
        var email = "user@example.com";
        var userEntity = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            id = 1,
            firstname = "First",
            lastname = "Last",
            email = email,
            password = "password123"
        };

        _userRepositoryMock
            .Setup(r => r.FindByEmail(email))
            .Returns(userEntity);

        _messageServiceMock
            .Setup(m => m.GetIncomingMessagesByUserId(userEntity.id))
            .Returns(new List<Message>());

        _messageServiceMock
            .Setup(m => m.GetOutcomingMessagesByUserId(userEntity.id))
            .Returns(new List<Message>());

        _friendServiceMock
            .Setup(f => f.GetFriendsByUserId(userEntity.id))
            .Returns(new List<Friend>());

        var result = _userService.FindByEmail(email);

        Assert.That(result.Email, Is.EqualTo(email));
    }

    [Test]
    public void FindById_ThrowsUserNotFoundException_WhenUserDoesNotExist()
    {
        var id = 1;

        _userRepositoryMock
            .Setup(r => r.FindById(id))
            .Returns((ConsoleSocialNetwork.DAL.Entities.UserEntity?)null);

        Assert.Throws<UserNotFoundException>(() => _userService.FindById(id));
    }

    [Test]
    public void FindById_ReturnsUser_WhenUserExists()
    {
        var id = 1;
        var userEntity = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            id = id,
            firstname = "First",
            lastname = "Last",
            email = "user@example.com",
            password = "password123"
        };

        _userRepositoryMock
            .Setup(r => r.FindById(id))
            .Returns(userEntity);

        _messageServiceMock
            .Setup(m => m.GetIncomingMessagesByUserId(userEntity.id))
            .Returns(new List<Message>());

        _messageServiceMock
            .Setup(m => m.GetOutcomingMessagesByUserId(userEntity.id))
            .Returns(new List<Message>());

        _friendServiceMock
            .Setup(f => f.GetFriendsByUserId(userEntity.id))
            .Returns(new List<Friend>());

        var result = _userService.FindById(id);

        Assert.That(result.Id, Is.EqualTo(id));
    }

    [Test]
    public void Update_ThrowsDataBaseException_WhenUpdateReturnsZero()
    {
        var user = new User(
            id: 1,
            firstName: "First",
            lastName: "Last",
            password: "password123",
            email: "user@example.com",
            photo: null,
            favoriteMovie: null,
            favoriteBook: null,
            incomingMessages: new List<Message>(),
            outgoingMessages: new List<Message>(),
            friends: new List<Friend>());

        _userRepositoryMock
            .Setup(r => r.Update(It.IsAny<ConsoleSocialNetwork.DAL.Entities.UserEntity>()))
            .Returns(0);

        Assert.Throws<DataBaseException>(() => _userService.Update(user));
    }

    [Test]
    public void Update_CallsRepositoryUpdate_WhenDataIsValid()
    {
        var user = new User(
            id: 1,
            firstName: "First",
            lastName: "Last",
            password: "password123",
            email: "user@example.com",
            photo: null,
            favoriteMovie: null,
            favoriteBook: null,
            incomingMessages: new List<Message>(),
            outgoingMessages: new List<Message>(),
            friends: new List<Friend>());

        _userRepositoryMock
            .Setup(r => r.Update(It.IsAny<ConsoleSocialNetwork.DAL.Entities.UserEntity>()))
            .Returns(1);

        _userService.Update(user);

        _userRepositoryMock.Verify(r => r.Update(It.IsAny<ConsoleSocialNetwork.DAL.Entities.UserEntity>()), Times.Once);
    }
}

