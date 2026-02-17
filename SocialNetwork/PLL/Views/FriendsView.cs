using SocialNetwork.BLL.Models;
using SocialNetwork.BLL.Services;
using SocialNetwork.PLL.Heplers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialNetwork.PLL.Views;

public class FriendsView
{
    UserService userService;
    FriendService friendService;
    public FriendsView(UserService userService, FriendService friendService)
    {
        this.userService = userService;
        this.friendService = friendService;
    }

    public void Show(IEnumerable<Friend> friends, User user)
    {
        Console.WriteLine("");
        Console.WriteLine("Друзья");
        Console.WriteLine("");

        if (friends.Count() == 0)
        {
            Console.WriteLine("друзей нет");
            return;
        }
        List<User> users = new List<User>();

        friends.ToList().ForEach(f =>
        {
            users.Add(userService.FindByEmail(f.Email));  
            Console.WriteLine("Id: {0}. Имя: {1} Фамилия: {2} почта: {3}", f.Id, f.FirstName, f.LastName, f.Email);
        });
        Console.WriteLine();
        Console.WriteLine("Введите 0 чтобы выйти назад или id друга чтобы перейти к нему в профиль");
        var id = Convert.ToInt32(Console.ReadLine());
        if (id == 0)
            return;
        var friend = users.First(q => q.Email == friends.FirstOrDefault(x => x.Id == id).Email);
        if (friend == null) { 
            ErrorMessage.Show("Произошла ошибка!");
            return;        
        }
        Console.WriteLine("");
        Program.oneFriendView.Show(friend, user);


    }
}
