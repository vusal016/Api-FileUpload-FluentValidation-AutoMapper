namespace FirstAPI.Dtos.CategoryDtos
{
    public class CategoryReturnDto
    {
     
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<ProductInCategoryReturnDto> Products { get; set; }



    }
    public class ProductInCategoryReturnDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

}
