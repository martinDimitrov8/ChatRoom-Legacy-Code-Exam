using System.Collections.Generic;

using ChatRoom.Services.Models.Message;

namespace ChatRoom.Services.Models.ChatRoom
{
    public class ChatRoomDetailsModel
    {
        public int Id { get; init; }

        public string CurrentUser { get; init; } = string.Empty;

        public string OwnerId { get; init; } = string.Empty;

        public IReadOnlyList<MessageModel> Messages { get; init; } = new List<MessageModel>();

        public IReadOnlyList<string> Members { get; init; } = new List<string>();
    }
}
