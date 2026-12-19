namespace KarmakarShopBackend.Application.ApplicationLogic.AccessControl.Action.Model
{
    public class ActionViewModel
    {
        public ActionCreateModel CreateModel { get; set; }
        public ActionGridModel GridModel { get; set; }
        public ActionUpdateModel UpdateModel { get; set; }
    }

    public class ActionCreateModel : IMapFrom<KarmakarShopBackend.Model.AccessControl.Action>
    {
        public string Name { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<ActionCreateModel, KarmakarShopBackend.Model.AccessControl.Action>();
        }
    }

    public class ActionGridModel : IMapFrom<KarmakarShopBackend.Model.AccessControl.Action>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<KarmakarShopBackend.Model.AccessControl.Action, ActionGridModel>();
        }
    }

    public class ActionUpdateModel : IMapFrom<KarmakarShopBackend.Model.AccessControl.Action>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<ActionUpdateModel, KarmakarShopBackend.Model.AccessControl.Action>();
        }
    }
}