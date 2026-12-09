using CS2Hub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace CS2Hub.Controllers;
public class AccountController(HubDb db, IPasswordHasher<User> hasher):Controller {
 [HttpGet] public IActionResult Login()=>View(new AccountInput());
 [HttpGet] public IActionResult Register()=>View(new AccountInput());
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Register(AccountInput input){ if(string.IsNullOrWhiteSpace(input.Username)) ModelState.AddModelError("Username","Нэр оруулна уу."); if(!ModelState.IsValid)return View(input); var email=input.Email.ToLowerInvariant(); if(await db.Users.AnyAsync(x=>x.Email==email)){ModelState.AddModelError("Email","Энэ хаяг бүртгэлтэй.");return View(input);} var u=new User{Email=email,Username=input.Username!.Trim()}; u.PasswordHash=hasher.HashPassword(u,input.Password); db.Users.Add(u); try{await db.SaveChangesAsync();}catch(DbUpdateException){ModelState.AddModelError("Email","Бүртгэл хадгалагдсангүй. Хаягаа шалгана уу.");return View(input);} return RedirectToAction(nameof(Login)); }
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Login(AccountInput input){if(!ModelState.IsValid)return View(input); var email=input.Email.ToLowerInvariant(); var u=await db.Users.SingleOrDefaultAsync(x=>x.Email==email); if(u==null || hasher.VerifyHashedPassword(u,u.PasswordHash,input.Password)==PasswordVerificationResult.Failed){ModelState.AddModelError("","Имэйл эсвэл нууц үг буруу.");return View(input);} var identity=new ClaimsIdentity(new[]{new Claim(ClaimTypes.NameIdentifier,u.Id.ToString()),new Claim(ClaimTypes.Name,u.Username)},CookieAuthenticationDefaults.AuthenticationScheme); await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,new ClaimsPrincipal(identity)); return RedirectToAction("Index","Home");}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Logout(){await HttpContext.SignOutAsync();return RedirectToAction(nameof(Login));}
}
