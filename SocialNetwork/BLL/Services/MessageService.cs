using ConsoleSocialNetwork.DAL.Entities;
using SocialNetwork.BLL.Models;
using SocialNetwork.DAL.Repositories;

namespace SocialNetwork.BLL.Services;

public class MessageService
{
    IMessageRepository MessageRepository;
    IUserRepository UserRepository;

    public MessageService()
    {
        MessageRepository = new MessageRepository();
        UserRepository = new UserRepository();
    }

    public MessageService(IMessageRepository messageRepository, IUserRepository userRepository)
    {
        MessageRepository = messageRepository;
        UserRepository = userRepository;
    }

    public virtual List<Message> GetIncomingMessagesByUserId(int userId)
    {
        List<Message> messages = new List<Message>();

        MessageRepository.FindByRecipientId(userId).ToList().ForEach(x => {
            var recipientEntity = UserRepository.FindById(x.recipient_id);
            var senderEntity = UserRepository.FindById(x.sender_id);
            messages.Add(new Message(x.id, x.content, senderEntity.email, recipientEntity.email));
        }
        );

        return messages;
    }

    public virtual List<Message> GetOutcomingMessagesByUserId(int userId)
    {
        List<Message> messages = new List<Message>();

        MessageRepository.FindBySenderId(userId).ToList().ForEach(x => {
            var recipientEntity = UserRepository.FindById(x.recipient_id);
            var senderEntity = UserRepository.FindById(x.sender_id);
            messages.Add(new Message(x.id, x.content, senderEntity.email, recipientEntity.email));
        }
        );

        return messages;
    }

    public virtual void SendMessage(MessageSendingData data)
    {
        if (String.IsNullOrEmpty(data.Content))
            throw new ArgumentNullException();
        if (data.Content.Length > 5000)
            throw new MessageIsTooLongException();

        var findUser = UserRepository.FindByEmail(data.RecipientEmail);
        if (findUser == null)
            throw new UserNotFoundException("Пользователь не найден!");

        var messageEntity = new MessageEntity()
        {
            content = data.Content,
            sender_id = data.SenderId,
            recipient_id = findUser.id
        };

        if (MessageRepository.Create(messageEntity) == 0)
            throw new DataBaseException("Не удалось отправить сообщение");
    }
}

