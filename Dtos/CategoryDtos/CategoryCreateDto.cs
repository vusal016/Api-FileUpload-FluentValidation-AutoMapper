using FirstAPI.Atributes;

namespace FirstAPI.Dtos.CategoryDtos
{
    public class CategoryCreateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }

        [FileLength(2)]
        [FileType(new string[] { ".jpg", ".png" })]
        public IFormFile File { get; set; }
    }
}
