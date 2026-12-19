namespace KarmakarShopBackend.Application.ApplicationLogic.AccessControl.Action.Validator
{
    public class ActionUpdateModelValidator : AbstractValidator<KarmakarShopBackend.Model.AccessControl.Action>
    {
        public ActionUpdateModelValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .Length(2, 50).WithMessage("Name must be between 2 and 20 characters.");
        }
    }
}