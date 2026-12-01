using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Services.Contracts;
using ChatRoom.WebApp.Claims;
using ChatRoom.WebApp.Models.Message;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    public class MessagesController : Controller
    {
        private readonly IChatService chatService;
        private readonly IUserService userService;
        private readonly IMessageService messageService;

        public MessagesController(IChatService chatService, IUserService userService, IMessageService messageService)
        {
            this.chatService = chatService;
            this.userService = userService;
            this.messageService = messageService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(int chatRoomId, MessageFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                foreach (ModelError error in this.ModelState.Values.SelectMany(entry => entry.Errors))
                {
                    this.TempData["Error"] = error.ErrorMessage;
                }

                return this.RedirectToAction("Details", "ChatRoom", new { id = chatRoomId });
            }

            var room = await this.chatService.GetChatRoomAsync(chatRoomId);
            if (room == null)
            {
                return this.NotFound();
            }

            var userId = this.User.Id();
            if (!await this.userService.IsRoomMemberAsync(chatRoomId, userId))
            {
                return this.Unauthorized();
            }

            if (!await this.messageService.CreateMessageAsync(model.NewMessage, chatRoomId, userId))
            {
                return this.BadRequest();
            }

            return this.RedirectToAction("Details", "ChatRoom", new { id = chatRoomId });
        }
    }
}