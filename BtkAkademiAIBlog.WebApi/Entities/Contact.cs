namespace BtkAkademiAIBlog.WebApi.Entities
{
    public class Contact
    {
        public string ContactId { get; set; }
        public string ContactNumber { get; set; }
        public string ContactNumber2 { get; set; }
        public string ContactEmail { get; set; }

        public string ContactEmail2 { get; set; }
        public string ContactAddress { get; set; }
        public string MapLocation { get; set; } //Google Maps konum bilgisi için

    }
}
