namespace LiveShare.DAL.Entity
{
    public class BaseEntity
    {
        public bool IsActive { get; set; } = true;
        public DateTime CreatedOn { get; set; } = DateTime.Now;

    }
}
