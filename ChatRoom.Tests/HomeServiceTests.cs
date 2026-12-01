using System.Threading.Tasks;

using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class HomeServiceTests : UnitTestsBase
    {
        private IHomeService homeService;

        [SetUp]
        public void SetUp()
        {
            this.homeService = new HomeService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUserRooms_ReturnsCorrectChatRooms()
        {
            var result = await this.homeService.GetUserRoomsAsync(this.testDb.GuestUser.Id);

            Assert.That(result.ChatRooms, Has.Count.EqualTo(2));
            var userService = new UserService(this.dbContext);
            var removedOwnerMembership = await userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id,
                this.testDb.GuestUser.Id);
            var ownedRooms = await this.homeService.GetUserRoomsAsync(this.testDb.GuestUser.Id);

            Assert.That(removedOwnerMembership, Is.EqualTo(MembershipChangeResult.Success));
            Assert.That(ownedRooms.ChatRooms, Has.Some.Matches<ChatRoomModel>(
                room => room.Id == this.testDb.LondonChatRoom.Id));
            var mariaRooms = await this.homeService.GetUserRoomsAsync(this.testDb.UserMaria.Id);
            Assert.That(mariaRooms.ChatRooms, Is.Empty);
            Assert.That(result.ChatRooms, Has.All.Matches<ChatRoom.Services.Models.ChatRoom.ChatRoomModel>(
                room => room.OwnerId.Length > 0 && room.Name.Length > 0));
            Assert.That(result.ChatRooms, Has.Some.Matches<ChatRoom.Services.Models.ChatRoom.ChatRoomModel>(
                room => room.Id == this.testDb.LondonChatRoom.Id && room.Owner == this.testDb.GuestUser.UserName));
            Assert.That(result.ChatRooms, Has.Some.Matches<ChatRoom.Services.Models.ChatRoom.ChatRoomModel>(
                room => room.Id == this.testDb.UniChatRoom.Id && room.Owner == this.testDb.GuestUserTwo.UserName));
        }
    }
}