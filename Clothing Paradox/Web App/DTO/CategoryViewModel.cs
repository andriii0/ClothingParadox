namespace Web_App.ViewModels
{
    public class CategoryViewModel
    {
        public string Name { get; set; } 
        public string? ImageUrl { get; set; } 

        public CategoryViewModel(string name, string? imageUrl = null)
        {
            Name = name;
            ImageUrl = imageUrl;
        }

        public CategoryViewModel() { }
    }
}