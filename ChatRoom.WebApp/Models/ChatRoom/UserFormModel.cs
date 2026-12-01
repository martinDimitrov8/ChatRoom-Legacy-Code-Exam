using System.Collections.Generic;

using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.WebApp.Models.ChatRoom
{
    public class UserFormModel
    {
        public int Id { get; set; }

        public string RoomName { get; set; }

        public IReadOnlyList<UserModel> Users { get; set; } = new List<UserModel>();
    }
}