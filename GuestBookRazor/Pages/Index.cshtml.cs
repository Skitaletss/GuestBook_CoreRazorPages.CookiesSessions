using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GuestBookRazor.Repository;
using GuestBookRazor.Models;

namespace GuestBookRazor.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IRepository _repo;

        public IndexModel(IRepository repo)
        {
            _repo = repo;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnGetMessagesAsync()
        {
            var messages = await _repo.GetAllMessages();
            return new JsonResult(messages);
        }

        public IActionResult OnGetUserInfo()
        {
            string? userName = HttpContext.Session.GetString("UserName");
            int? userId = HttpContext.Session.GetInt32("UserId");
            bool isGuest = HttpContext.Session.GetString("IsGuest") == "true";

            return new JsonResult(new
            {
                userName = userName,
                userId = userId,
                isGuest = isGuest,
                isAuthenticated = userId != null && !isGuest
            });
        }

        public async Task<IActionResult> OnPostAddMessageAsync([FromBody] AddMessageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(new { success = false, message = "Введите текст сообщения" });
            }

            int? userId = HttpContext.Session.GetInt32("UserId");
            
            if (userId == null)
            {
                return new JsonResult(new { success = false, message = "Необходимо авторизоваться" });
            }

            var message = new Message
            {
                IdUser = userId.Value,
                MessageText = model.MessageText,
                MessageDate = DateTime.Now
            };

            await _repo.CreateMessage(message);
            await _repo.Save();

            return new JsonResult(new { success = true });
        }

        public IActionResult OnGetLogout()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Index");
        }
    }
}
