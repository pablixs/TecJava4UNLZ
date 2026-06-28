using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace AlquilerCanchas_01.Controllers
{
    public class LoginController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public LoginController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            var redirectUrl = Url.Action("GoogleResponse", "Login");

            var properties = _signInManager.ConfigureExternalAuthenticationProperties(
                GoogleDefaults.AuthenticationScheme,
                redirectUrl);

            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        public async Task<IActionResult> GoogleResponse()
        {
            var info = await _signInManager.GetExternalLoginInfoAsync();

            if (info == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var email = info.Principal.FindFirstValue(ClaimTypes.Email);

            if (email == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var usuario = await _userManager.FindByEmailAsync(email);

            if (usuario == null)
            {
                usuario = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                await _userManager.CreateAsync(usuario);
            }

            var loginExiste = await _userManager.FindByLoginAsync(
                info.LoginProvider,
                info.ProviderKey);

            if (loginExiste == null)
            {
                await _userManager.AddLoginAsync(usuario, info);
            }

            if (email == "nicobango34@gmail.com")
            {
                if (!await _userManager.IsInRoleAsync(usuario, "Administrador"))
                {
                    await _userManager.AddToRoleAsync(usuario, "Administrador");
                }
            }
            else
            {
                if (!await _userManager.IsInRoleAsync(usuario, "Cliente"))
                {
                    await _userManager.AddToRoleAsync(usuario, "Cliente");
                }
            }

            await _signInManager.SignInAsync(usuario, isPersistent: false);

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Login");
        }
    }
}









/*
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace AlquilerCanchas_01.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public async Task Login() {
            // lógica para iniciar sesión, por ejemplo, utilizando Google Authentication
            await HttpContext.ChallengeAsync(GoogleDefaults.AuthenticationScheme,
                new AuthenticationProperties
                {
                    RedirectUri = Url.Action("GoogleResponse") // Redirige a la página principal después del login
                });
        }

        public async Task<IActionResult> GoogleResponse()
        {
            var result = await HttpContext.AuthenticateAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            var nombre = result.Principal.FindFirst(
                System.Security.Claims.ClaimTypes.Name)?.Value;

            ViewBag.Nombre = nombre;

            return View("Bienvenido");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index");
        }
    }
}
*/