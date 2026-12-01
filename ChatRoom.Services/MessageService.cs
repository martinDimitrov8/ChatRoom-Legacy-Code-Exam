using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext dbContext;

        public MessageService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<bool> CreateMessageAsync(string content, int chatRoomId, string ownerId)
        {
            var roomExists = await this.dbContext.ChatRooms.AnyAsync(room => room.Id == chatRoomId);
            var ownerIsMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(member => member.ChatRoomId == chatRoomId && member.ChatUserId == ownerId);

            if (!roomExists || !ownerIsMember)
            {
                return false;
            }

            this.dbContext.Messages.Add(new Message
            {
                Content = content,
                ChatRoomId = chatRoomId,
                OwnerId = ownerId
            });

            await this.dbContext.SaveChangesAsync();
            return true;
        }
    }
}