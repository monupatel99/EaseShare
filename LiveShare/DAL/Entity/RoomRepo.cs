namespace LiveShare.DAL.Entity
{
    public class RoomRepo : BaseEntity
    {
        public Guid Id { get; set; }

        public string?  Code { get; set; }
    }
}
