using System.ComponentModel.DataAnnotations;

namespace FeedsApi.Models
{
    public class Subscription
    {
        [Key]
        public int SubscriptionId { get; set; }
        [Required]
        public string SubscribedTo { get; set; }
        [Required]
        public string SubscribedBy { get; set; }
    }
}
