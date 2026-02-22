using LiveShare.DAL.Entity;
using LiveShare.DAL.UnitOfWork;
using LiveShare.Services.IService;
using StackExchange.Redis;

namespace LiveShare.Services.Service
{
    public class RoomCodeService : IRoomCodeService
    {
        //private readonly IDatabase _redis;
        private readonly IUnitOfWork _unitOfWork;

        public RoomCodeService(/*IConnectionMultiplexer redis,*/ IUnitOfWork unitOfWork)
        {
            //_redis = redis.GetDatabase();
            _unitOfWork = unitOfWork;
        }

        public async Task SaveCodeAsync(Guid roomId, string code)
        {
            var room = await _unitOfWork.RoomRepo.GetByIdAsync(roomId);
            if (room == null) return;

            room.Code = code;

            _unitOfWork.RoomRepo.Update(room);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<Guid> CreateOrGetRoomAsync(Guid roomId)
        {
            var room = await _unitOfWork.RoomRepo.GetByIdAsync(roomId);

            if (room == null)
            {
                room = new RoomRepo
                {
                    Id = roomId,
                    Code = "",
                };

                await _unitOfWork.RoomRepo.AddAsync(room);
                await _unitOfWork.SaveChangesAsync();
            }

            return room.Id;
        }


        public async Task<string> GetCodeAsync(Guid roomId)
        {
            var room = await _unitOfWork.RoomRepo.GetByIdAsync(roomId);
            return room?.Code ?? "";
        }

        public async Task<RoomRepo> JoinRoomAsync(Guid roomId)
        {
            return await _unitOfWork.RoomRepo.GetByIdAsync(roomId);
             
        }
        //public async Task<string?> GetCodeAsync(string roomId)
        //{
        //    return await _redis.StringGetAsync($"room:{roomId}");
        //}

        //public async Task SetCodeAsync(string roomId, string code)
        //{
        //    await _redis.StringSetAsync($"room:{roomId}", code);
        //}
    }
}
