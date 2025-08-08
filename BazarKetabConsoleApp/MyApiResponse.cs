namespace BazarKetabConsoleApp
{
    public class MyApiResponse
    {
        public int totalCount { get; set; }
        public List<Item> items { get; set; }
    }
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Author
    {
        public int publicationId { get; set; }
        public int authorId { get; set; }
        public string authorFirstName { get; set; }
        public string authorLastName { get; set; }
        public string authorTitle { get; set; }
        public int viewOrder { get; set; }
        public object authorType { get; set; }
    }

    public class Item
    {
        public int id { get; set; }
        public int catalogId { get; set; }
        public string title { get; set; }
        public string publisherName { get; set; }
        public double price { get; set; }
        public double bookPrice { get; set; }
        public List<Author> authors { get; set; }
        public List<string> subjects { get; set; }
        public int quantity { get; set; }
        public int printVersion { get; set; }
        public object pageCount { get; set; }
        public int discount { get; set; }
        public string description { get; set; }
        public object bookType { get; set; }
        public object sizeType { get; set; }
        public object coverType { get; set; }
        public string isbn { get; set; }
        public ShowCaseCategory showCaseCategory { get; set; }
        public string imageAddress { get; set; }
        public bool isActive { get; set; }
        public object vendorTitle { get; set; }
    }

    public class Root
    {
        public int totalCount { get; set; }
        public List<Item> items { get; set; }
    }

    public class ShowCaseCategory
    {
        public string name { get; set; }
        public int id { get; set; }
    }


}