using System.ComponentModel.DataAnnotations;

namespace FeedsApi.Models
{
    public class Feed
    {
        [Key]
        public int FeedId { get; set; }
        public string Content { get; set; }

        public DateTime  DatePosted{get;set;}

        public string UserName { get; set; }
    }
}
