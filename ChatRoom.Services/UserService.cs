using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext dbContext;

        public UserService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public Task<bool> IsRoomMemberAsync(int chatRoomId, string userId)
        {
            return this.dbContext.ChatRoomsUsers
                .AnyAsync(member => member.ChatRoomId == chatRoomId && member.ChatUserId == userId);
        }

        public async Task<IReadOnlyList<UserModel>> GetUsersToAddAsync(int chatRoomId)
        {
            var roomExists = await this.dbContext.ChatRooms.AnyAsync(chatRoom => chatRoom.Id == chatRoomId);
            if (!roomExists)
            {
                return new List<UserModel>();
            }

            return await this.dbContext.Users
                .AsNoTracking()
                .Where(user => !this.dbContext.ChatRoomsUsers
                    .Any(member => member.ChatRoomId == chatRoomId && member.ChatUserId == user.Id))
                .OrderBy(user => user.UserName)
                .Select(user => new UserModel
                {
                    Id = user.Id,
                    UserName = user.UserName
                })
                .ToListAsync();
        }

        public async Task<MembershipChangeResult> AddUserToRoomAsync(int chatRoomId, string userId, string ownerId)
        {
            var room = await this.dbContext.ChatRooms
                .SingleOrDefaultAsync(chatRoom => chatRoom.Id == chatRoomId);

            if (room == null)
            {
                return MembershipChangeResult.RoomNotFound;
            }

            if (room.OwnerId != ownerId)
            {
                return MembershipChangeResult.Forbidden;
            }

            var userExists = await this.dbContext.Users.AnyAsync(user => user.Id == userId);
            if (!userExists)
            {
                return MembershipChangeResult.UserNotFound;
            }

            var alreadyMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(member => member.ChatRoomId == chatRoomId && member.ChatUserId == userId);

            if (alreadyMember)
            {
                return MembershipChangeResult.AlreadyMember;
            }

            this.dbContext.ChatRoomsUsers.Add(new ChatRoomUser
            {
                ChatRoomId = chatRoomId,
                ChatUserId = userId
            });

            await this.dbContext.SaveChangesAsync();
            return MembershipChangeResult.Success;
        }

        public async Task<IReadOnlyList<UserModel>> GetUsersToRemoveAsync(int chatRoomId)
        {
            return await this.dbContext.ChatRoomsUsers
                .AsNoTracking()
                .Where(member => member.ChatRoomId == chatRoomId)
                .OrderBy(member => member.ChatUser.UserName)
                .Select(member => new UserModel
                {
                    Id = member.ChatUserId,
                    UserName = member.ChatUser.UserName
                })
                .ToListAsync();
        }

        public async Task<MembershipChangeResult> RemoveUserFromRoomAsync(int chatRoomId, string userId, string ownerId)
        {
            var room = await this.dbContext.ChatRooms
                .SingleOrDefaultAsync(chatRoom => chatRoom.Id == chatRoomId);

            if (room == null)
            {
                return MembershipChangeResult.RoomNotFound;
            }

            if (room.OwnerId != ownerId)
            {
                return MembershipChangeResult.Forbidden;
            }

            var userExists = await this.dbContext.Users.AnyAsync(user => user.Id == userId);
            if (!userExists)
            {
                return MembershipChangeResult.UserNotFound;
            }

            var membership = await this.dbContext.ChatRoomsUsers
                .SingleOrDefaultAsync(member => member.ChatRoomId == chatRoomId && member.ChatUserId == userId);

            if (membership == null)
            {
                return MembershipChangeResult.NotMember;
            }

            this.dbContext.ChatRoomsUsers.Remove(membership);
            await this.dbContext.SaveChangesAsync();
            return MembershipChangeResult.Success;
        }
    }
}