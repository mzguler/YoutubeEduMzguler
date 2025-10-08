using EduMzguler.WebUI.DTOs.BlogCategoryDtos;
using FluentValidation;


namespace EduMzguler.WebUI.Validators
{
    public class BlogCategoryValidator:AbstractValidator<CreateBlogCategoryDto>

    {
        public BlogCategoryValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Blog Kat3gori adı Boş Bırakılamaz");
            RuleFor(x => x.Name).MaximumLength(30).WithMessage("Blog Kat3gori adı 30 karakter olmlıdır");
        }
    }
}
