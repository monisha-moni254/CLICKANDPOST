using FeedsApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FeedsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly FeedsDbContext _context;

        public HomeController(FeedsDbContext context)   
        {
            _context = context;
        }


        [HttpPost]
        [Route("api/[action]")]
        public IActionResult CreateFeed(FeedDTO feedDto)
        {
            var newfeed = new Feed
            {
                Content = feedDto.Content,
                UserName = feedDto.UserName,
                DatePosted = DateTime.Now
            };
            _context.Feeds.Add(newfeed);
            _context.SaveChanges();

            return Ok(feedDto);
        }

        [HttpGet]
        [Route("api/[action]")]
        public List<Feed> GetAllFeeds()
        {
           var feedslist= _context.Feeds.ToList();
            feedslist = feedslist.OrderByDescending(f => f.DatePosted).ToList();


            return feedslist;
        }

        [HttpGet]
        [Route("api/[action]")]
        public List<Feed> GetFeedsPostedByUser(string username)
        {
            var feedslist = _context.Feeds.Where(f => f.UserName == username).ToList();

            return feedslist;
        }


        [HttpGet]
        [Route("api/[action]")]
        public List<Feed> GetFeedsSubscribedByUser(string username)
        {
            var subscribedtolist= _context.Subscriptions.Where(s => s.SubscribedBy == username).Select(s => s.SubscribedTo).ToList();
            var feedslist = _context.Feeds.Where(f=> subscribedtolist.Contains(f.UserName)).ToList();

            return feedslist;
        }



        [HttpPost]
        [Route("api/[action]")]
        public IActionResult AddSubscription(string subBy, string subTo)
        {
            var newSubscription = new Subscription
            {
                SubscribedBy = subBy,
                SubscribedTo = subTo
            };
            _context.Subscriptions.Add(newSubscription);
            _context.SaveChanges();
            return Ok(newSubscription);
        }

        [HttpDelete]
        [Route("api/[action]")]
        public IActionResult RemoveSubscription(string subBy, string subTo)
        {
            var subscription = _context.Subscriptions.FirstOrDefault(s => s.SubscribedBy == subBy && s.SubscribedTo == subTo);
            if (subscription == null)
            {
                return NotFound();
            }
            _context.Subscriptions.Remove(subscription);
            _context.SaveChanges();
            return Ok(subscription);
        }
            
            
       

        [HttpGet]
        [Route("api/[action]")]
        public IActionResult GetAllSubscriptions()
        {
            var subscriptions = _context.Subscriptions.ToList();
            return Ok(subscriptions);
        }


        [HttpGet]
        [Route("api/[action]")]
        public IActionResult GetSubscriptions(string username)
        {
            var subscriptions = _context.Subscriptions.Where(s => s.SubscribedBy == username).ToList();
            return Ok(subscriptions);
        }




        }
}
