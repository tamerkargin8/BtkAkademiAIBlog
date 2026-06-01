namespace BtkAkademiAIBlog.WebApi.Entities
{
    public class TradingVideo
    {
        public int TradingVideoId { get; set; }
        public string TradingVideoTitle { get; set; }
        public string TradingVideoDescription { get; set; }
        public string TradingVideoUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public string EmbedUrl { get; set; }
    }
}
