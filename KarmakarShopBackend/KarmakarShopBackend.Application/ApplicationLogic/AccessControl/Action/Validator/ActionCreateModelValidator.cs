namespace KarmakarShopBackend.Application.ApplicationLogic.AccessControl.Action.Validator
{
    public class ActionCreateModelValidator : AbstractValidator<KarmakarShopBackend.Model.AccessControl.Action>
    {
        public ActionCreateModelValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .Length(2, 50).WithMessage("Name must be between 2 and 20 characters.");
        }
    }
}