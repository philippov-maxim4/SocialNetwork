using ConsoleSocialNetwork.DAL.Entities;
using SocialNetwork.BLL.Models;
using SocialNetwork.DAL.Repositories;
using System.ComponentModel.DataAnnotations;

namespace SocialNetwork.BLL.Services;

public class UserService
{
    IUserRepository repository;
    MessageService messageService;
    FriendService friendService;

    public UserService()
    {
        repository = new UserRepository();
        messageService = new MessageService();
        friendService = new FriendService();
    }

    public UserService(IUserRepository repository, MessageService messageService, FriendService friendService)
    {
        this.repository = repository;
        this.messageService = messageService;
        this.friendService = friendService;
    }
    public void Register(UserRegistrationData data)
    {

        if (String.IsNullOrEmpty(data.FirstName))
            throw new ArgumentNullException();
        if (String.IsNullOrEmpty(data.LastName))
            throw new ArgumentNullException();
        if (String.IsNullOrEmpty(data.Password))
            throw new ArgumentNullException();
        if (String.IsNullOrEmpty(data.Email))
            throw new ArgumentNullException();
        if (data.Password.Length < 8)
            throw new PasswordInvalidException("Пароль должен быть боше 8 символов");

        if (!(new EmailAddressAttribute().IsValid(data.Email)))
            throw new EmailInvalidException("Введён некорректный email");

        if(repository.FindByEmail(data.Email)!=null)
            throw new UserExistsException("Пользователь с такие email существует");

        UserEntity user = new UserEntity()
        {
            firstname= data.FirstName,
            lastname= data.LastName,
            email= data.Email,
            password= data.Password
        };
        if (repository.Create(user) == 0)
        {
            throw new DataBaseException("Ошибка при добавлении пользователя");
        }
    }

    public User Authenticate(UserAuthenticationData data)
    {
        var findUser = repository.FindByEmail(data.Email);
        if (findUser == null)
            throw new UserNotFoundException("Пользователь с " + data.Email + " не найден!");
        if (findUser.password != data.Password)
            throw new WrongPasswordException("Парольне подходит");
        return ConstructUserModel(findUser);
    }
    public User FindByEmail(string email)
    {
        var findUserEntity = repository.FindByEmail(email);
        if (findUserEntity is null) throw new UserNotFoundException("Пользователь с " + email + " не найден!");

        return ConstructUserModel(findUserEntity);
    }
    public User FindById(int id)
    {
        var findUserEntity = repository.FindById(id);
        if (findUserEntity is null) throw new UserNotFoundException("Пользователь с " + id + " не найден!");

        return ConstructUserModel(findUserEntity);
    }

    public void Update(User user)
    {
        var updatableUserEntity = new UserEntity()
        {
            id = user.Id,
            firstname = user.FirstName,
            lastname = user.LastName,
            password = user.Password,
            email = user.Email,
            photo = user.Photo,
            favorite_movie = user.FavoriteMovie,
            favorite_book = user.FavoriteBook
        };

        if (this.repository.Update(updatableUserEntity) == 0)
            throw new DataBaseException("Ошибка при записи изменений");
    }
    private User ConstructUserModel(UserEntity userEntity)
    {
        return new User(userEntity.id,
                      userEntity.firstname,
                      userEntity.lastname,
                      userEntity.password,
                      userEntity.email,
                      userEntity.photo,
                      userEntity.favorite_movie,
                      userEntity.favorite_book,
                     messageService.GetIncomingMessagesByUserId(userEntity.id),
                     messageService.GetOutcomingMessagesByUserId(userEntity.id),
                     friendService.GetFriendsByUserId(userEntity.id)
                     );
    }
}
