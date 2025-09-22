using System.ComponentModel.DataAnnotations;

namespace FirstAPI.Atributes
{
    public class FileLengthAttribute:ValidationAttribute
    {
        private readonly int _maxFileLength;
        public FileLengthAttribute(int maxFileLength)
        {
            _maxFileLength = maxFileLength * 1022 * 1024;

        }
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var file = value as IFormFile;
            if (file != null)
            {
                if (file.Length > _maxFileLength)
                {
                    return new ValidationResult($"File size should not exceed {_maxFileLength / 1024 / 1024} MB.");
                }
            }
            return ValidationResult.Success;
        }
    }
}


