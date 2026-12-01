using System;

using ChatRoom.Data;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Tests.Common
{
    public class TestDb
    {
        private readonly string uniqueDbName;

        public TestDb()
        {
            this.uniqueDbName = $"ChatRoom-TestDb-{Guid.NewGuid():N}";
            this.SeedDatabase();
        }

        public ChatUser GuestUser { get; private set; } = null!;

        public ChatUser GuestUserTwo { get; private set; } = null!;

        public ChatUser UserMaria { get; private set; } = null!;

        public Data.ChatRoom LondonChatRoom { get; private set; } = null!;

        public Data.ChatRoom UniChatRoom { get; private set; } = null!;

        public ApplicationDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(this.uniqueDbName)
                .Options;

            return new ApplicationDbContext(options, false);
        }

        private void SeedDatabase()
        {
            using var dbContext = this.CreateDbContext();

            this.GuestUser = CreateUser("guest", "guest@mail.com");
            this.GuestUserTwo = CreateUser("guest2", "guest2@mail.com");
            this.UserMaria = CreateUser("maria", "maria@mail.com");

            this.LondonChatRoom = new Data.ChatRoom
            {
                Id = 1,
                Name = "Our Journey to London",
                OwnerId = this.GuestUser.Id
            };
            this.UniChatRoom = new Data.ChatRoom
            {
                Id = 2,
                Name = "Informatics University Group",
                OwnerId = this.GuestUserTwo.Id
            };

            dbContext.Users.AddRange(this.GuestUser, this.GuestUserTwo, this.UserMaria);
            dbContext.ChatRooms.AddRange(this.LondonChatRoom, this.UniChatRoom);
            dbContext.ChatRoomsUsers.AddRange(
                new ChatRoomUser { ChatRoomId = this.LondonChatRoom.Id, ChatUserId = this.GuestUser.Id },
                new ChatRoomUser { ChatRoomId = this.LondonChatRoom.Id, ChatUserId = this.GuestUserTwo.Id },
                new ChatRoomUser { ChatRoomId = this.UniChatRoom.Id, ChatUserId = this.GuestUser.Id },
                new ChatRoomUser { ChatRoomId = this.UniChatRoom.Id, ChatUserId = this.GuestUserTwo.Id });
            dbContext.Messages.AddRange(
                new Message
                {
                    Id = 1,
                    Content = "Hello Guest Two",
                    OwnerId = this.GuestUser.Id,
                    ChatRoomId = this.LondonChatRoom.Id
                },
                new Message
                {
                    Id = 2,
                    Content = "Hello Guest!",
                    OwnerId = this.GuestUserTwo.Id,
                    ChatRoomId = this.LondonChatRoom.Id
                });

            dbContext.SaveChanges();
        }

        private static ChatUser CreateUser(string userName, string email)
        {
            var user = new ChatUser
            {
                Id = Guid.NewGuid().ToString("N"),
                UserName = userName,
                NormalizedUserName = userName.ToUpperInvariant(),
                Email = email,
                NormalizedEmail = email.ToUpperInvariant()
            };
            user.PasswordHash = new PasswordHasher<ChatUser>().HashPassword(user, userName);
            return user;
        }
    }
}