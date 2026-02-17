using ConsoleSocialNetwork.DAL.Entities;
using SocialNetwork.BLL.Models;
using SocialNetwork.DAL.Repositories;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace SocialNetwork.BLL.Services;

/// <summary>
/// Сервис для управления списком друзей пользователя.
/// </summary>
public class FriendService
{
    IUserRepository userRepository;
    IFriendRepository friendRepository;

    /// <summary>
    /// Создает экземпляр сервиса с репозиториями по умолчанию.
    /// </summary>
    public FriendService()
    {
        userRepository = new UserRepository();
        friendRepository = new FriendRepository();
    }

    /// <summary>
    /// Создает экземпляр сервиса с переданными репозиториями.
    /// </summary>
    /// <param name="userRepository">Репозиторий пользователей.</param>
    /// <param name="friendRepository">Репозиторий связей дружбы.</param>
    public FriendService(IUserRepository userRepository, IFriendRepository friendRepository)
    {
        this.userRepository = userRepository;
        this.friendRepository = friendRepository;
    }

    /// <summary>
    /// Возвращает список друзей пользователя по его идентификатору.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <returns>Список друзей пользователя.</returns>
    public virtual List<Friend> GetFriendsByUserId(int userId)
    {
        List<Friend> friend = new List<Friend>();

        friendRepository.FindAllByUserId(userId).ToList().ForEach(x =>
        {
            var friendEntity = userRepository.FindById(x.friend_id);
            friend.Add(new Friend(x.id, friendEntity.firstname, friendEntity.lastname, friendEntity.email));
        }
        );

        return friend;
    }

    /// <summary>
    /// Отправляет запрос на добавление в друзья.
    /// </summary>
    /// <param name="data">Данные отправителя и получателя запроса.</param>
    /// <exception cref="EmailInvalidException">Email получателя указан некорректно.</exception>
    /// <exception cref="UserNotFoundException">Пользователь-получатель не найден.</exception>
    /// <exception cref="DataBaseException">Ошибка при сохранении запроса в базу данных.</exception>
    public virtual void SendRequest(FriendRequestData data)
    {
        if (!(new EmailAddressAttribute().IsValid(data.RecipientEmail)))
            throw new EmailInvalidException("Р’РІРµРґС‘РЅ РЅРµРєРѕСЂСЂРµРєС‚РЅС‹Р№ email");


        var findUser = userRepository.FindByEmail(data.RecipientEmail);
        if (findUser == null)
            throw new UserNotFoundException("РџРѕР»СЊР·РѕРІР°С‚РµР»СЊ РЅРµ РЅР°Р№РґРµРЅ!");

        var friendEntity = new FriendEntity()
        {
            user_id = data.SenderId,
            friend_id = findUser.id

        };

        if (friendRepository.Create(friendEntity) == 0)
            throw new DataBaseException("РќРµ СѓРґР°Р»РѕСЃСЊ РґРѕР±Р°РІРёС‚СЊ РІ РґСЂСѓР·СЊСЏ");
    }

    /// <summary>
    /// Удаляет пользователя из списка друзей отправителя.
    /// </summary>
    /// <param name="data">Данные отправителя и получателя запроса.</param>
    /// <exception cref="EmailInvalidException">Email получателя указан некорректно.</exception>
    /// <exception cref="UserNotFoundException">Пользователь-получатель не найден.</exception>
    /// <exception cref="FriendNotFound">Связь дружбы между пользователями не найдена.</exception>
    /// <exception cref="DataBaseException">Ошибка при удалении записи из базы данных.</exception>
    public virtual void DeleteFriend(FriendRequestData data)
    {
        if (!(new EmailAddressAttribute().IsValid(data.RecipientEmail)))
            throw new EmailInvalidException("Р’РІРµРґС‘РЅ РЅРµРєРѕСЂСЂРµРєС‚РЅС‹Р№ email");


        var findUser = userRepository.FindByEmail(data.RecipientEmail);
        if (findUser == null)
            throw new UserNotFoundException("РџРѕР»СЊР·РѕРІР°С‚РµР»СЊ РЅРµ РЅР°Р№РґРµРЅ!");

        var findFriend = friendRepository.FindAllByUserId(data.SenderId).FirstOrDefault(x=>x.friend_id == findUser.id);
        if (findFriend == null)
            throw new FriendNotFound();

        if (friendRepository.Delete(findFriend.id) == 0)
            throw new DataBaseException("РќРµ СѓРґР°Р»РѕСЃСЊ СѓРґР°Р»РёС‚СЊ РІ РґСЂСѓР·СЊСЏ");
    }
}
