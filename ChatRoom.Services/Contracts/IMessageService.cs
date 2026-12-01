using System.Threading.Tasks;

namespace ChatRoom.Services.Contracts
{
    public interface IMessageService
    {
        Task<bool> CreateMessageAsync(string content, int chatRoomId, string ownerId);
    }
}
