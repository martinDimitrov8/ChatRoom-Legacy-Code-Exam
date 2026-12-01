using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Services.Contracts;
using ChatRoom.WebApp.Claims;
using ChatRoom.WebApp.Models.ChatRoom;

using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHomeService homeService;

        public HomeController(IHomeService homeService)
        {
            this.homeService = homeService;
        }

        public async Task<IActionResult> Index()
        {
            if (this.User.Identity == null || !this.User.Identity.IsAuthenticated)
            {
                return this.View();
            }

            var serviceModel = await this.homeService.GetUserRoomsAsync(this.User.Id());
            var model = new Models.Home.HomeViewModel
            {
                ChatRooms = serviceModel.ChatRooms
                    .Select(room => new ChatRoomModel
                    {
                        Id = room.Id,
                        Name = room.Name,
                        Owner = room.Owner
                    })
                    .ToList()
            };

            return this.View(model);
        }

        public IActionResult Error401()
            => this.View();

        public IActionResult Error404()
            => this.View();
    }
}