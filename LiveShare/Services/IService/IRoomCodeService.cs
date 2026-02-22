using LiveShare.DAL.Entity;

namespace LiveShare.Services.IService
{
    public interface IRoomCodeService
    {
        //Task<string?> GetCodeAsync(string roomId);
        //Task SetCodeAsync(string roomId, string code);
        Task SaveCodeAsync(Guid roomId, string code);

        Task<Guid> CreateOrGetRoomAsync(Guid roomId);
        Task<string> GetCodeAsync(Guid roomId);

        Task<RoomRepo> JoinRoomAsync(Guid roomId);
    }
}
