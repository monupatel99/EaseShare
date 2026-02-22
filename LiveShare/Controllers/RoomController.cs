using LiveShare.Models;
using LiveShare.Services.IService;
using Microsoft.AspNetCore.Mvc;

namespace LiveShare.Controllers
{
    public class RoomController : Controller
    {

        private readonly IRoomCodeService _roomCodeService;
        public RoomController( IRoomCodeService roomCodeService)
        {
            _roomCodeService = roomCodeService;
        }
        public IActionResult CreateRoom()
        {
            var roomId = Guid.NewGuid();
            //RoomStore.Rooms[roomId] = new CodeRoom { RoomId = roomId };

            //_roomCodeService.CreateOrGetRoomAsync(roomId);


            return RedirectToAction("Editor", new { roomId });
        }

        public IActionResult Editor(string roomId)
        {
            ViewBag.RoomId = roomId;
            return View();
        }

        public async Task<IActionResult> JoinRoom(Guid roomId)
        {
            var room = await _roomCodeService.JoinRoomAsync(roomId);

            if (room == null)
            {
                return BadRequest("Invalid room");
            }

            return RedirectToAction("Editor", new { roomId });
        }

    }
}
