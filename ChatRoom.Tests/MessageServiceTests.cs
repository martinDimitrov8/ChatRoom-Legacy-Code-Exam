using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Services;
using ChatRoom.Services.Contracts;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class MessageServiceTests : UnitTestsBase
    {
        private IMessageService messageService;

        [SetUp]
        public void SetUp()
        {
            this.messageService = new MessageService(this.dbContext);
        }

        [Test]
        public async Task Test_SaveComment_AddsCorrectly()
        {
            var saved = await this.messageService.CreateMessageAsync(
                "A test message",
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id);

            Assert.That(saved, Is.True);
            var message = await this.dbContext.Messages.SingleAsync(entry => entry.Content == "A test message");
            Assert.That(message.ChatRoomId, Is.EqualTo(this.testDb.LondonChatRoom.Id));
            Assert.That(message.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
        }

        [Test]
        public async Task Test_NonMemberCannotSendMessage()
        {
            var saved = await this.messageService.CreateMessageAsync(
                "Should not be saved",
                this.testDb.LondonChatRoom.Id,
                this.testDb.UserMaria.Id);

            Assert.That(saved, Is.False);
            Assert.That(await this.dbContext.Messages.AnyAsync(message => message.Content == "Should not be saved"), Is.False);
        }
    }
}