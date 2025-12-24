using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Mvc;

namespace MauiBlazorHybrid.Web.Controllers
{
    [Route("[controller]/[action]")]
    [IgnoreAntiforgeryToken]
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult SignIn(string redirectUri = "/")
        {
            var props = new AuthenticationProperties { RedirectUri = redirectUri };
            // Triggers the OpenID Connect challenge (redirects to B2C sign-in page)
            return Challenge(props, OpenIdConnectDefaults.AuthenticationScheme);
        }

        [HttpGet]
        public IActionResult SignOut(string redirectUri = "/")
        {
            var props = new AuthenticationProperties { RedirectUri = redirectUri };
            // Sign out locally (cookie) and tell the ID provider to sign out as well
            return SignOut(props, OpenIdConnectDefaults.AuthenticationScheme, CookieAuthenticationDefaults.AuthenticationScheme);
        }

        [HttpGet]
        public IActionResult SignedOut()
        {
            // Optional endpoint if you need post-signout logic
            return Redirect("/");
        }
    }
}
