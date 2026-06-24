namespace ElRehabPrinting.API.DTOs.Products
{
    public class UpdateProductOptionDto
    {
        public int Id { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public string OptionName { get; set; } = string.Empty;
        public decimal Price_Modifier { get; set; }
        public int SortOrder { get; set; }
    }
}
