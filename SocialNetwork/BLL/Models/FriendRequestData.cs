namespace SocialNetwork.BLL.Models;

public class FriendRequestData
{
    public int Id { get; set; }

    public int SenderId { get; set; }

    public string RecipientEmail { get; set; }
}
