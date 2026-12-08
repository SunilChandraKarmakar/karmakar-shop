namespace KarmakarShopBackend.Shared.Mappings
{
    public interface IDelatableEntity
    {
        public int IsDeleted { get; set; }
        public DateTime? DeletedDateTime { get; set; }
    }
}