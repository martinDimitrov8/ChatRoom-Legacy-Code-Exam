using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Message;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext dbContext;

        public ChatService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<ChatRoomDetailsModel> GetChatDetailsAsync(int chatRoomId, string currentUserId)
        {
            var room = await this.dbContext.ChatRooms
                .AsNoTracking()
                .Include(chatRoom => chatRoom.Messages)
                    .ThenInclude(message => message.Owner)
                .Include(chatRoom => chatRoom.Members)
                    .ThenInclude(member => member.ChatUser)
                .SingleOrDefaultAsync(chatRoom => chatRoom.Id == chatRoomId);

            if (room == null)
            {
                return null;
            }

            var currentUserName = await this.dbContext.Users
                .Where(user => user.Id == currentUserId)
                .Select(user => user.UserName)
                .SingleOrDefaultAsync();

            return new ChatRoomDetailsModel
            {
                Id = room.Id,
                CurrentUser = currentUserName,
                OwnerId = room.OwnerId,
                Messages = room.Messages
                    .OrderBy(message => message.Id)
                    .Select(message => new MessageModel
                    {
                        Content = message.Content,
                        Owner = message.Owner.UserName
                    })
                    .ToList(),
                Members = room.Members
                    .Select(member => member.ChatUser.UserName)
                    .OrderBy(userName => userName)
                    .ToList()
            };
        }

        public async Task<ChatRoomModel> GetChatRoomAsync(int chatRoomId)
        {
            return await this.dbContext.ChatRooms
                .AsNoTracking()
                .Where(chatRoom => chatRoom.Id == chatRoomId)
                .Select(chatRoom => new ChatRoomModel
                {
                    Id = chatRoom.Id,
                    Name = chatRoom.Name,
                    OwnerId = chatRoom.OwnerId,
                    Owner = chatRoom.Owner.UserName
                })
                .SingleOrDefaultAsync();
        }

        public async Task<int?> CreateChatRoomAsync(string name, string ownerId)
        {
            var ownerExists = await this.dbContext.Users.AnyAsync(user => user.Id == ownerId);
            if (!ownerExists)
            {
                return null;
            }

            var room = new Data.ChatRoom
            {
                Name = name,
                OwnerId = ownerId
            };
            room.Members.Add(new ChatRoomUser { ChatUserId = ownerId });

            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            return room.Id;
        }

        public async Task<bool> DeleteChatRoomAsync(int chatRoomId, string ownerId)
        {
            var room = await this.dbContext.ChatRooms
                .SingleOrDefaultAsync(chatRoom => chatRoom.Id == chatRoomId);

            if (room == null || room.OwnerId != ownerId)
            {
                return false;
            }

            var memberships = await this.dbContext.ChatRoomsUsers
                .Where(member => member.ChatRoomId == chatRoomId)
                .ToListAsync();
            var messages = await this.dbContext.Messages
                .Where(message => message.ChatRoomId == chatRoomId)
                .ToListAsync();

            this.dbContext.ChatRoomsUsers.RemoveRange(memberships);
            this.dbContext.Messages.RemoveRange(messages);
            this.dbContext.ChatRooms.Remove(room);
            await this.dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> EditChatRoomAsync(int chatRoomId, string ownerId, string name)
        {
            var room = await this.dbContext.ChatRooms
                .SingleOrDefaultAsync(chatRoom => chatRoom.Id == chatRoomId);

            if (room == null || room.OwnerId != ownerId)
            {
                return false;
            }

            room.Name = name;
            await this.dbContext.SaveChangesAsync();

            return true;
        }
    }
}