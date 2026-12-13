namespace KarmakarShopBackend.Model.AccessControl
{
    [Table("Actions", Schema = "AccessControl")]
    public class Action : IDelatableEntity
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(20, MinimumLength = 2)]
        public string Name { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedDateTime { get; set; }
    }
}