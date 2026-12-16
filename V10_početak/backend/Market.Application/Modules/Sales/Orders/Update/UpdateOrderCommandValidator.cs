using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Sales.Orders.Update
{
    public class UpdateOrderCommandValidator : AbstractValidator<UpdateOrderCommand>
    {
        public UpdateOrderCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Note).MaximumLength(1000);

            RuleFor(x => x.Items).NotEmpty();

            RuleForEach(x => x.Items).NotNull().ChildRules(item =>
            {
                item.RuleFor(x => x.ProductId).GreaterThan(0);
                item.RuleFor(x => x.Quantity).GreaterThan(0);
            });
            RuleFor(x => x.Items).Must(items => items == null || items.Any(x => x == null)
            || (items.Select(i => i.ProductId).Distinct().Count() == items.Count)).WithMessage("Proizvod se ne smije ponavljati");
        }
    }
}