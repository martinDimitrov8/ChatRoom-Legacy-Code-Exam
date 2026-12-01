
using System.Threading.Tasks;

using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts
{
    public interface IChatService
    {
        Task<ChatRoomDetailsModel> GetChatDetailsAsync(int chatRoomId, string currentUserId);

        Task<ChatRoomModel> GetChatRoomAsync(int chatRoomId);

        Task<int?> CreateChatRoomAsync(string name, string ownerId);

        Task<bool> DeleteChatRoomAsync(int chatRoomId, string ownerId);

        Task<bool> EditChatRoomAsync(int chatRoomId, string ownerId, string name);
    }
}
