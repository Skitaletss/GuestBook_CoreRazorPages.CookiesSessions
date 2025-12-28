using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GuestBookRazor.Models;
using GuestBookRazor.Repository;
using System.Security.Cryptography;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace GuestBookRazor.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly IRepository _repo;

        public LoginModel(IRepository repo)
        {
            _repo = repo;
        }

        [BindProperty]
        public InputModel Input { get; set; } = default!;

        public class InputModel
        {
            [Required(ErrorMessage = "Введите логин")]
            [Display(Name = "Логин")]
            public string? Name { get; set; }

            [Required(ErrorMessage = "Введите пароль")]
            [Display(Name = "Пароль")]
            [DataType(DataType.Password)]
            public string? Password { get; set; }
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _repo.GetUserByName(Input.Name!);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Неверный логин или пароль");
                return Page();
            }

            string? salt = user.Salt;
            byte[] password = Encoding.Unicode.GetBytes(salt + Input.Password);
            byte[] byteHash = SHA256.HashData(password);

            StringBuilder hash = new StringBuilder(byteHash.Length);
            for (int i = 0; i < byteHash.Length; i++)
                hash.Append(string.Format("{0:X2}", byteHash[i]));

            if (user.Pwd != hash.ToString())
            {
                ModelState.AddModelError(string.Empty, "Неверный логин или пароль");
                return Page();
            }

            HttpContext.Session.SetString("UserName", user.Name!);
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("IsGuest", "false");

            return RedirectToPage("/Index");
        }

        public IActionResult OnGetLoginAsGuest()
        {
            HttpContext.Session.SetString("IsGuest", "true");
            return RedirectToPage("/Index");
        }
    }
}
