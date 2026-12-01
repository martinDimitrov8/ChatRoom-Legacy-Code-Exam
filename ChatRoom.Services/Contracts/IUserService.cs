using System.Collections.Generic;
using System.Threading.Tasks;

using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts
{
    public interface IUserService
    {
        Task<bool> IsRoomMemberAsync(int chatRoomId, string userId);

        Task<IReadOnlyList<UserModel>> GetUsersToAddAsync(int chatRoomId);

        Task<MembershipChangeResult> AddUserToRoomAsync(int chatRoomId, string userId, string ownerId);

        Task<IReadOnlyList<UserModel>> GetUsersToRemoveAsync(int chatRoomId);

        Task<MembershipChangeResult> RemoveUserFromRoomAsync(int chatRoomId, string userId, string ownerId);
    }
}