using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class ChatServiceTests : UnitTestsBase
    {
        private IChatService chatService;

        [SetUp]
        public void SetUp()
        {
            this.chatService = new ChatService(this.dbContext);
        }

        [Test]
        public async Task Test_GetChatDetails_ReturnsCorrectInfo()
        {
            var details = await this.chatService.GetChatDetailsAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id);

            Assert.That(details, Is.Not.Null);
            Assert.That(details.Id, Is.EqualTo(this.testDb.LondonChatRoom.Id));
            Assert.That(details.CurrentUser, Is.EqualTo(this.testDb.GuestUser.UserName));
            Assert.That(details.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
            Assert.That(details.Members, Is.EquivalentTo(new[]
            {
                this.testDb.GuestUser.UserName,
                this.testDb.GuestUserTwo.UserName
            }));
            Assert.That(details.Messages.Select(message => message.Content), Is.EqualTo(new[]
            {
                "Hello Guest Two",
                "Hello Guest!"
            }));
            Assert.That(details.Messages[0].Owner, Is.EqualTo(this.testDb.GuestUser.UserName));
        }

        [Test]
        public async Task Test_GetChatRoom_ReturnsTheRequestedRoom()
        {
            var room = await this.chatService.GetChatRoomAsync(this.testDb.LondonChatRoom.Id);

            Assert.That(room, Is.Not.Null);
            Assert.That(room.Name, Is.EqualTo(this.testDb.LondonChatRoom.Name));
            Assert.That(room.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
            Assert.That(room.Owner, Is.EqualTo(this.testDb.GuestUser.UserName));
        }
        [Test]
        public async Task Test_SaveChatRoom_AddsRoomAndOwnerMembership()
        {
            var roomId = await this.chatService.CreateChatRoomAsync("A New Room", this.testDb.UserMaria.Id);

            Assert.That(roomId, Is.Not.Null);
            var room = await this.dbContext.ChatRooms.SingleAsync(chatRoom => chatRoom.Id == roomId.Value);
            Assert.That(room.Name, Is.EqualTo("A New Room"));
            Assert.That(room.OwnerId, Is.EqualTo(this.testDb.UserMaria.Id));
            Assert.That(await this.dbContext.ChatRoomsUsers.AnyAsync(member =>
                member.ChatRoomId == roomId.Value && member.ChatUserId == this.testDb.UserMaria.Id), Is.True);
        }

        [Test]
        public async Task Test_DeleteChatRoom_RemovesRoomAndMemberships()
        {
            var deleted = await this.chatService.DeleteChatRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id);

            Assert.That(deleted, Is.True);
            Assert.That(await this.dbContext.ChatRooms.AnyAsync(room => room.Id == this.testDb.LondonChatRoom.Id), Is.False);
            Assert.That(await this.dbContext.ChatRoomsUsers.AnyAsync(member =>
                member.ChatRoomId == this.testDb.LondonChatRoom.Id), Is.False);
            Assert.That(await this.dbContext.Messages.AnyAsync(message =>
                message.ChatRoomId == this.testDb.LondonChatRoom.Id), Is.False);
        }

        [Test]
        public async Task Test_NonOwnerCannotDeleteChatRoom()
        {
            var deleted = await this.chatService.DeleteChatRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUserTwo.Id);

            Assert.That(deleted, Is.False);
            Assert.That(await this.dbContext.ChatRooms.AnyAsync(room => room.Id == this.testDb.LondonChatRoom.Id), Is.True);
        }
        [Test]
        public async Task Test_EditChatRoom_ChangesName()
        {
            var edited = await this.chatService.EditChatRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id,
                "Updated Room Name");

            Assert.That(edited, Is.True);
            var room = await this.dbContext.ChatRooms.SingleAsync(chatRoom => chatRoom.Id == this.testDb.LondonChatRoom.Id);
            Assert.That(room.Name, Is.EqualTo("Updated Room Name"));
        }

        [Test]
        public async Task Test_NonOwnerCannotEditChatRoom()
        {
            var edited = await this.chatService.EditChatRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUserTwo.Id,
                "Unauthorized Change");

            Assert.That(edited, Is.False);
            var room = await this.dbContext.ChatRooms.SingleAsync(chatRoom => chatRoom.Id == this.testDb.LondonChatRoom.Id);
            Assert.That(room.Name, Is.EqualTo(this.testDb.LondonChatRoom.Name));
        }
    }
}