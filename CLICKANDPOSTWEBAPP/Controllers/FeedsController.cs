

using Azure;
using CLICKANDPOSTWEBAPP.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace CLICKANDPOSTWEBAPP.Controllers
{
    public class FeedsController : Controller
    {
        private readonly HttpClient client;

        public FeedsController(IHttpClientFactory httpClientFactory)
        {
            client = httpClientFactory.CreateClient("Client1");
        }

        public async Task<IActionResult> Index()
        {
            
            var feedslist = new List<FeedDTO>();

            feedslist = await client.GetFromJsonAsync<List<FeedDTO>>("/api/feeds");
            if (feedslist is not null) { 
                return View(feedslist);
            }
            return View();
        }


        
        public IActionResult Post()
        {    
                    return View(); 
        }

        public IActionResult AddFeeds(FeedDTO feedDto)
        {
            var newfeed = new FeedDTO
            {
                Content = feedDto.Content,
            };

            //send to feeds api
            return RedirectToAction("Index");
        }





        public IActionResult Subscribe()
        {
            //logic

            return View();

        }
        public IActionResult UnSubscribe()
        {
            //logic

            return View();

        }
    }
}

