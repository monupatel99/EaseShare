namespace LiveShare.Hub
{
    using LiveShare.Models;
    using LiveShare.Services.IService;
    using Microsoft.AspNetCore.SignalR;

    public class CodeHub : Hub
    {
        private readonly IRoomCodeService _roomCodeService;

        public CodeHub(IRoomCodeService roomCodeService)
        {
            _roomCodeService = roomCodeService;
        }
        public async Task JoinRoom(Guid roomId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomId.ToString());

            await _roomCodeService.CreateOrGetRoomAsync(roomId);

            var code = await _roomCodeService.GetCodeAsync(roomId);
            await Clients.Caller.SendAsync("ReceiveCode", code);
        }


        public async Task UpdateCode(Guid roomId, string code)
        {
            await _roomCodeService.SaveCodeAsync(roomId, code);

            await Clients
                .OthersInGroup(roomId.ToString())
                .SendAsync("ReceiveCode", code);
        }

        //public async Task SendFile(string roomId, string fileName, string fileContent)
        //{
        //    await Clients.Group(roomId).SendAsync(
        //        "ReceiveFile",
        //        fileName,
        //        fileContent
        //    );
        //}

    }
}
