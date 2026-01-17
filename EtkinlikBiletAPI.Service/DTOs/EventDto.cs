namespace EtkinlikBiletAPI.Service.DTOs
{
    public class EventDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public DateTime Date { get; set; }
        public int CategoryId { get; set; }
        public string Location { get; set; }
    }
}