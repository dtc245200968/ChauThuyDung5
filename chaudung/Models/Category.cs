namespace chaudung.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        //Navigation property - thuoc tinh dieu huong
        public ICollection<Product>? Products { get; set; } // hoac co the su dung List<Product> thay vi ICollection<Product>
    }

}
