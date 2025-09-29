using FirstAPI.Atributes;
using FluentValidation;

namespace FirstAPI.Dtos.CategoryDtos
{
    public class CategoryCreateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        [FileType]
        public IFormFile File { get; set; }
    }
    
    public class CategoryCreateDtoValidator : AbstractValidator<CategoryCreateDto>
    {
        public CategoryCreateDtoValidator() 
        {
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");
            
            RuleFor(c => c.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");

            RuleFor(c => c.File)
                .NotEmpty().WithMessage("Image file is required.")
                .Must(file => file != null && (file.ContentType == "image/jpeg" || file.ContentType == "image/png"))
                .WithMessage("Only JPEG and PNG image formats are allowed.")
                .Must(file => file != null && file.Length <= 2 * 1024 * 1024)
                .WithMessage("File size should not exceed 2 MB.");
        }
    }
}
