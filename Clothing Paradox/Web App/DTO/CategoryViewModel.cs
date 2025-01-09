namespace Web_App.ViewModels
{
    public class CategoryViewModel
    {
        public string Name { get; set; } 
        public string? ImageUrl { get; set; } 
        public string Url { get; set; }

        public CategoryViewModel(string name, string? imageUrl = null, string url = null)
        {
            Name = name;
            ImageUrl = imageUrl;
            Url = url;
        }

        public CategoryViewModel() { }
    }
}