using BLLClassLibrary.Enums;

namespace Web_App.DTO
{
    public class SearchModel
    {
        public string? Name { get; set; }
        public string? Brand { get; set; }
        public string? CollectionName { get; set; }
        public bool IncludeVintage { get; set; } 
        public Condition? Condition { get; set; }
        public List<string>? Tags { get; set; } = new List<string>();

        public SearchModel() { }
    }
}