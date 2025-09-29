using FluentValidation;

namespace FirstAPI.Dtos.CategoryDtos
{
    public class CategoryUpdateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public IFormFile? File { get; set; }
    }
    public class CategoryUpdateDtoValidator : AbstractValidator<CategoryUpdateDto>
    {
        public CategoryUpdateDtoValidator()
        {
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");

            RuleFor(c => c.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
                RuleFor(c => c)
                .Custom((c, context) =>
                {
                    if (c.File != null)
                    {
                        if (!(c.File.ContentType == "image/jpeg" || c.File.ContentType == "image/png"))
                        {
                            context.AddFailure("File", "Only JPEG and PNG image formats are allowed.");
                        }
                        if (c.File.Length > 2 * 1024 * 1024)
                        {
                            context.AddFailure("File", "File size should not exceed 2 MB.");
                        }
                    }
                });


        }
    }
}
