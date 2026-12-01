using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Services.Contracts;
using MembershipChangeResult = ChatRoom.Services.Models.ChatRoom.MembershipChangeResult;
using ChatRoom.WebApp.Claims;
using ChatRoom.WebApp.Models.ChatRoom;
using ChatRoom.WebApp.Models.Message;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    public class ChatRoomController : Controller
    {
        private readonly IChatService chatService;
        private readonly IUserService userService;

        public ChatRoomController(IChatService chatService, IUserService userService)
        {
            this.chatService = chatService;
            this.userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var room = await this.chatService.GetChatRoomAsync(id);
            if (room == null)
            {
                return this.NotFound();
            }

            var currentUserId = this.User.Id();
            if (room.OwnerId != currentUserId && !await this.userService.IsRoomMemberAsync(id, currentUserId))
            {
                return this.Unauthorized();
            }

            var details = await this.chatService.GetChatDetailsAsync(id, currentUserId);
            var model = new ChatRoomViewModel
            {
                Id = details.Id,
                CurrentUser = details.CurrentUser,
                OwnerId = details.OwnerId,
                Messages = details.Messages.Select(message => new MessageViewModel
                {
                    Content = message.Content,
                    Owner = message.Owner
                }).ToList(),
                Members = details.Members.ToList()
            };

            return this.View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return this.View(new ChatRoomFormModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ChatRoomFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            var roomId = await this.chatService.CreateChatRoomAsync(model.Name, this.User.Id());
            if (roomId == null)
            {
                return this.BadRequest();
            }

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var room = await this.chatService.GetChatRoomAsync(id);
            if (room == null)
            {
                return this.NotFound();
            }

            if (room.OwnerId != this.User.Id())
            {
                return this.Unauthorized();
            }

            return this.View(new ChatRoomModel
            {
                Id = room.Id,
                Name = room.Name,
                Owner = room.OwnerId
            });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(ChatRoomModel model)
        {
            var room = await this.chatService.GetChatRoomAsync(model.Id);
            if (room == null)
            {
                return this.NotFound();
            }

            var currentUserId = this.User.Id();
            if (room.OwnerId != currentUserId)
            {
                return this.Unauthorized();
            }

            if (!await this.chatService.DeleteChatRoomAsync(model.Id, currentUserId))
            {
                return this.NotFound();
            }

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var room = await this.chatService.GetChatRoomAsync(id);
            if (room == null)
            {
                return this.NotFound();
            }

            if (room.OwnerId != this.User.Id())
            {
                return this.Unauthorized();
            }

            return this.View(new ChatRoomFormModel { Name = room.Name });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ChatRoomFormModel model)
        {
            var room = await this.chatService.GetChatRoomAsync(id);
            if (room == null)
            {
                return this.NotFound();
            }

            var currentUserId = this.User.Id();
            if (room.OwnerId != currentUserId)
            {
                return this.Unauthorized();
            }

            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            if (!await this.chatService.EditChatRoomAsync(id, currentUserId, model.Name))
            {
                return this.NotFound();
            }

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> AddUser(int chatRoomId)
        {
            var room = await this.chatService.GetChatRoomAsync(chatRoomId);
            if (room == null)
            {
                return this.NotFound();
            }

            if (room.OwnerId != this.User.Id())
            {
                return this.Unauthorized();
            }

            return this.View(new UserFormModel
            {
                Id = room.Id,
                RoomName = room.Name,
                Users = await this.userService.GetUsersToAddAsync(room.Id)
            });
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(string userId, UserFormModel model)
        {
            var room = await this.chatService.GetChatRoomAsync(model.Id);
            if (room == null)
            {
                return this.NotFound();
            }

            if (room.OwnerId != this.User.Id())
            {
                return this.Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(userId))
            {
                return this.BadRequest();
            }

            var result = await this.userService.AddUserToRoomAsync(model.Id, userId, this.User.Id());
            return this.MembershipActionResult(result, model.Id);
        }

        [HttpGet]
        public async Task<IActionResult> RemoveUser(int chatRoomId)
        {
            var room = await this.chatService.GetChatRoomAsync(chatRoomId);
            if (room == null)
            {
                return this.NotFound();
            }

            if (room.OwnerId != this.User.Id())
            {
                return this.Unauthorized();
            }

            return this.View(new UserFormModel
            {
                Id = room.Id,
                RoomName = room.Name,
                Users = await this.userService.GetUsersToRemoveAsync(room.Id)
            });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveUser(string userId, UserFormModel model)
        {
            var room = await this.chatService.GetChatRoomAsync(model.Id);
            if (room == null)
            {
                return this.NotFound();
            }

            if (room.OwnerId != this.User.Id())
            {
                return this.Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(userId))
            {
                return this.BadRequest();
            }

            var result = await this.userService.RemoveUserFromRoomAsync(model.Id, userId, this.User.Id());
            return this.MembershipActionResult(result, model.Id);
        }

        private IActionResult MembershipActionResult(MembershipChangeResult result, int chatRoomId)
        {
            return result switch
            {
                MembershipChangeResult.Success => this.RedirectToAction(nameof(this.Details), new { id = chatRoomId }),
                MembershipChangeResult.AlreadyMember => this.RedirectToAction(nameof(this.Details), new { id = chatRoomId }),
                MembershipChangeResult.NotMember => this.RedirectToAction(nameof(this.Details), new { id = chatRoomId }),
                MembershipChangeResult.RoomNotFound => this.NotFound(),
                MembershipChangeResult.UserNotFound => this.NotFound(),
                MembershipChangeResult.Forbidden => this.Unauthorized(),
                _ => this.BadRequest()
            };
        }
    }
}