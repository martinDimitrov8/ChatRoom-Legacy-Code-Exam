using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.Home;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class HomeService : IHomeService
    {
        private readonly ApplicationDbContext dbContext;

        public HomeService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<HomeViewModel> GetUserRoomsAsync(string userId)
        {
            var rooms = await this.dbContext.ChatRooms
                .AsNoTracking()
                .Where(chatRoom => chatRoom.OwnerId == userId || chatRoom.Members.Any(member => member.ChatUserId == userId))
                .OrderBy(chatRoom => chatRoom.Name)
                .Select(chatRoom => new ChatRoom.Services.Models.ChatRoom.ChatRoomModel
                {
                    Id = chatRoom.Id,
                    Name = chatRoom.Name,
                    OwnerId = chatRoom.OwnerId,
                    Owner = chatRoom.Owner.UserName
                })
                .ToListAsync();

            return new HomeViewModel { ChatRooms = rooms };
        }
    }
}