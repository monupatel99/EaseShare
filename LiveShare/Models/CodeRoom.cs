namespace LiveShare.Models
{
    public class CodeRoom
    {
        public Guid RoomId { get; set; } = Guid.NewGuid();
        public string Code { get; set; } = "";
        public DateTime LastUpdated { get; set; }
    }

}
