using System.ComponentModel.DataAnnotations;

namespace FirstAPI.Atributes
{
    public class FileTypeAttribute : ValidationAttribute
    {   
        private readonly string[] _allowedFileTypes;
        
        public FileTypeAttribute() : this(new[] { ".jpg", ".jpeg", ".png" })
        {
        }
        
        public FileTypeAttribute(string[] allowedFileTypes)
        {
            _allowedFileTypes = allowedFileTypes;
        }
        
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success; // Allow null values, use [Required] for mandatory files
            }

            var file = value as IFormFile;
            if (file != null && file.Length > 0)
            {
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                
                if (string.IsNullOrEmpty(fileExtension))
                {
                    return new ValidationResult("File must have an extension.");
                }
                
                if (!_allowedFileTypes.Contains(fileExtension))
                {
                    return new ValidationResult($"Invalid file type. Only image files are allowed: {string.Join(", ", _allowedFileTypes)}");
                }
                
                // Additional validation: Check MIME type for extra security
                var allowedMimeTypes = new[] { "image/jpeg", "image/jpg", "image/png" };
                if (!allowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
                {
                    return new ValidationResult("Invalid file content type. Only JPEG and PNG images are allowed.");
                }
            }
            
            return ValidationResult.Success;
        }
    }
}
