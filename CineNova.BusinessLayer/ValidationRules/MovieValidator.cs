using CineNova.EntityLayer.Entities;
using FluentValidation;

namespace CineNova.BusinessLayer.ValidationRules;

public class MovieValidator : AbstractValidator<Movie>
{
    public MovieValidator()
    {
        RuleFor(x => x.MovieTitle).NotEmpty().WithMessage("Film adı boş bırakılamaz.").MinimumLength(3).WithMessage("Film adı en az 3 karakterden oluşmalıdır.").MaximumLength(50).WithMessage("Film adı maksimum 50 karakterden oluşabilir.");
        RuleFor(x => x.MovieImdbRating).LessThan(1).WithMessage("Imdb puanı 1'den küçük olamaz.").GreaterThan(10).WithMessage("Imdb puanı 10'dan büyük olamaz.");
    }
}
