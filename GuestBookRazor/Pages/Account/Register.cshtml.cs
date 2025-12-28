using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GuestBookRazor.Models;
using GuestBookRazor.Repository;
using System.Security.Cryptography;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace GuestBookRazor.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly IRepository _repo;

        public RegisterModel(IRepository repo)
        {
            _repo = repo;
        }

        [BindProperty]
        public InputModel Input { get; set; } = default!;

        public class InputModel
        {
            [Required(ErrorMessage = "Введите логин")]
            [Display(Name = "Логин")]
            [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин должен содержать от 3 до 50 символов")]
            [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Логин может содержать только буквы, цифры и символ подчеркивания")]
            public string? Name { get; set; }

            [Required(ErrorMessage = "Введите пароль")]
            [Display(Name = "Пароль")]
            [DataType(DataType.Password)]
            [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
            [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&#])[A-Za-z\d@$!%*?&#]{6,}$",
                ErrorMessage = "Пароль должен содержать минимум одну заглавную букву, одну строчную букву, одну цифру и один спецсимвол (@$!%*?&#)")]
            public string? Password { get; set; }

            [Required(ErrorMessage = "Подтвердите пароль")]
            [Display(Name = "Подтверждение пароля")]
            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessage = "Пароли не совпадают")]
            public string? PasswordConfirm { get; set; }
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

            if (await _repo.UserExists(Input.Name!))
            {
                ModelState.AddModelError("Input.Name", "Пользователь с таким логином уже существует");
                return Page();
            }

            byte[] saltBuf = new byte[16];
            RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create();
            randomNumberGenerator.GetBytes(saltBuf);

            StringBuilder sb = new StringBuilder(16);
            for (int i = 0; i < 16; i++)
                sb.Append(string.Format("{0:X2}", saltBuf[i]));
            string salt = sb.ToString();

            byte[] password = Encoding.Unicode.GetBytes(salt + Input.Password);
            byte[] byteHash = SHA256.HashData(password);

            StringBuilder hash = new StringBuilder(byteHash.Length);
            for (int i = 0; i < byteHash.Length; i++)
                hash.Append(string.Format("{0:X2}", byteHash[i]));

            var user = new User
            {
                Name = Input.Name,
                Pwd = hash.ToString(),
                Salt = salt
            };

            await _repo.CreateUser(user);
            await _repo.Save();

            return RedirectToPage("/Account/Login");
        }
    }
}
