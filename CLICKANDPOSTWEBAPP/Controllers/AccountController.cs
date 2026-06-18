using CLICKANDPOSTWEBAPP.Models;
using CLICKANDPOSTWEBAPP.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net.Http;

namespace CLICKANDPOSTWEBAPP.Controllers
{
    public class AccountController : Controller
    {
        private readonly ILogger<AccountController> _logger;
        private readonly IMessagingService _messagingService;
        private readonly IDeleteService _deleteService;
        private readonly HttpClient client;

        public AccountController(ILogger<AccountController> logger, IHttpClientFactory httpClientFactory, IMessagingService messagingService,
            IDeleteService deleteService)
        {
            _logger = logger;
            _messagingService = messagingService;
            _deleteService = deleteService;
            client = httpClientFactory.CreateClient("Client1");
        }

        public IActionResult Index()
        {
            return View();
        }


        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            if (ModelState.IsValid)
            {
                var newlogin = new LoginDTO
                {
                    UserName = loginDTO.UserName,
                    Password = loginDTO.Password,
                };

                var response = await client.PostAsJsonAsync("/api/Login", newlogin);
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Login successful for user");
                    await _messagingService.SendMessage("User has succesfully logged in");
                    var content = await response.Content.ReadAsStringAsync();
                    return RedirectToAction("Index", "Feeds");
                }


            }

            return RedirectToAction("Index");
        }
        public IActionResult Register(string UserName, string password, string email)
        {
            if (ModelState.IsValid)
            {
                var newregister = new RegisterDTO
                {
                    UserName = UserName,
                    Password = password,
                    Email = email
                };
                return RedirectToAction("Feeds", "Index");
            }
            return View();
        }


        public async Task<IActionResult> DeleteUser(string UserName) {
            if (ModelState.IsValid)
            {

                await _deleteService.SendUserName(UserName);
                return View();


                //var response = await client.PostAsJsonAsync("/api/DeleteUser", UserName);
                //if (response.IsSuccessStatusCode)
                //{

                //    return View();

                //}
            }
            return View();

            }
        }
    }
