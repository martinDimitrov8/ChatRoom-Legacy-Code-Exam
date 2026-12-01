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
    public class UserServiceTests : UnitTestsBase
    {
        private IUserService userService;

        [SetUp]
        public void SetUp()
        {
            this.userService = new UserService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUsersToAdd_ReturnsCorrectUsers()
        {
            var users = await this.userService.GetUsersToAddAsync(this.testDb.LondonChatRoom.Id);

            Assert.That(users, Has.Count.EqualTo(1));
            Assert.That(users.Single().Id, Is.EqualTo(this.testDb.UserMaria.Id));
            Assert.That(users.Single().UserName, Is.EqualTo(this.testDb.UserMaria.UserName));
        }

        [Test]
        public async Task Test_GetUsersToAdd_ReturnsEmptyForMissingRoom()
        {
            var users = await this.userService.GetUsersToAddAsync(999);

            Assert.That(users, Is.Empty);
        }
        [Test]
        public async Task Test_AddUserToRoom_AddsCorrectly()
        {
            var result = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.UserMaria.Id,
                this.testDb.GuestUser.Id);

            Assert.That(result, Is.EqualTo(MembershipChangeResult.Success));
            Assert.That(await this.userService.IsRoomMemberAsync(
                this.testDb.LondonChatRoom.Id, this.testDb.UserMaria.Id), Is.True);
        }

        [Test]
        public async Task Test_AddUserToRoom_RejectsDuplicateMembership()
        {
            var result = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUserTwo.Id,
                this.testDb.GuestUser.Id);

            Assert.That(result, Is.EqualTo(MembershipChangeResult.AlreadyMember));
            Assert.That(await this.dbContext.ChatRoomsUsers.CountAsync(member =>
                member.ChatRoomId == this.testDb.LondonChatRoom.Id), Is.EqualTo(2));
        }

        [Test]
        public async Task Test_AddUserToRoom_RejectsMissingRoomOrUser()
        {
            var missingRoom = await this.userService.AddUserToRoomAsync(
                999,
                this.testDb.UserMaria.Id,
                this.testDb.GuestUser.Id);
            var missingUser = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                "missing-user",
                this.testDb.GuestUser.Id);

            Assert.That(missingRoom, Is.EqualTo(MembershipChangeResult.RoomNotFound));
            Assert.That(missingUser, Is.EqualTo(MembershipChangeResult.UserNotFound));
        }

        [Test]
        public async Task Test_AddUserToRoom_RejectsNonOwner()
        {
            var result = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.UserMaria.Id,
                this.testDb.GuestUserTwo.Id);

            Assert.That(result, Is.EqualTo(MembershipChangeResult.Forbidden));
            Assert.That(await this.userService.IsRoomMemberAsync(
                this.testDb.LondonChatRoom.Id, this.testDb.UserMaria.Id), Is.False);
        }

        [Test]
        public async Task Test_GetUsersToRemove_ReturnsRoomMembers()
        {
            var users = await this.userService.GetUsersToRemoveAsync(this.testDb.LondonChatRoom.Id);

            Assert.That(users, Has.Count.EqualTo(2));
            Assert.That(users.Select(user => user.Id), Is.EquivalentTo(new[]
            {
                this.testDb.GuestUser.Id,
                this.testDb.GuestUserTwo.Id
            }));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RemovesCorrectly()
        {
            var result = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUserTwo.Id,
                this.testDb.GuestUser.Id);

            Assert.That(result, Is.EqualTo(MembershipChangeResult.Success));
            Assert.That(await this.userService.IsRoomMemberAsync(
                this.testDb.LondonChatRoom.Id, this.testDb.GuestUserTwo.Id), Is.False);
            Assert.That(await this.dbContext.ChatRoomsUsers.CountAsync(member =>
                member.ChatRoomId == this.testDb.LondonChatRoom.Id), Is.EqualTo(1));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RejectsInvalidRequests()
        {
            var missingRoom = await this.userService.RemoveUserFromRoomAsync(
                999,
                this.testDb.GuestUserTwo.Id,
                this.testDb.GuestUser.Id);
            var missingUser = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                "missing-user",
                this.testDb.GuestUser.Id);
            var nonMember = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.UserMaria.Id,
                this.testDb.GuestUser.Id);

            Assert.That(missingRoom, Is.EqualTo(MembershipChangeResult.RoomNotFound));
            Assert.That(missingUser, Is.EqualTo(MembershipChangeResult.UserNotFound));
            Assert.That(nonMember, Is.EqualTo(MembershipChangeResult.NotMember));
            Assert.That(await this.dbContext.ChatRoomsUsers.CountAsync(member =>
                member.ChatRoomId == this.testDb.LondonChatRoom.Id), Is.EqualTo(2));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RejectsNonOwner()
        {
            var result = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUserTwo.Id,
                this.testDb.GuestUserTwo.Id);

            Assert.That(result, Is.EqualTo(MembershipChangeResult.Forbidden));
            Assert.That(await this.userService.IsRoomMemberAsync(
                this.testDb.LondonChatRoom.Id, this.testDb.GuestUserTwo.Id), Is.True);
        }
    }
}