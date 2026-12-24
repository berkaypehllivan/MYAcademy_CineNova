using CineNova.EntityLayer.Entities;
using FluentValidation;

namespace CineNova.BusinessLayer.ValidationRules;

public class CategoryValidator : AbstractValidator<Category>
{
    public CategoryValidator()
    {
        RuleFor(x => x.CategoryName).NotEmpty().WithMessage("Kategori adı boş bırakılamaz.");
        RuleFor(x => x.Icon).NotEmpty().WithMessage("İkon boş bırakılamaz.");
        RuleFor(x => x.CategoryName).MinimumLength(3).WithMessage("Kategori Adı en az 3 karakter içermelidir.");
        RuleFor(x => x.CategoryName).MaximumLength(20).WithMessage("Kategori Adı en fazla 20 karakter içerebilir.");
    }
}
