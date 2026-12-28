using CineNova.EntityLayer.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineNova.BusinessLayer.ValidationRules;

public class SeriesValidator:AbstractValidator<Series>
{
    public SeriesValidator()
        {
        RuleFor(x => x.SeriesName).NotEmpty().WithMessage("Dizi adı boş bırakılamaz.").MinimumLength(3).WithMessage("En az 3 karakter girilmelidir.").MaximumLength(50).WithMessage("En çok 50 karakter girilebilir.");
        }
}
