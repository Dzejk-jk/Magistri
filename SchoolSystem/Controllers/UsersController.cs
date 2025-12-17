using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolSystem.Models;

namespace SchoolSystem.Controllers {
    [Authorize(Roles = "Admin, Superadmin")]
    public class UsersController : Controller {
        private UserManager<AppUser> _userManager;
        private IPasswordHasher<AppUser> _passwordHasher;
        private IPasswordValidator<AppUser> _passwordValidator;
        public UsersController(UserManager<AppUser> userManager, IPasswordHasher<AppUser> passwordHasher, IPasswordValidator<AppUser> passwordValidator) {
            _userManager = userManager;
            _passwordHasher = passwordHasher;
            _passwordValidator = passwordValidator;
        }
        [HttpGet]
        public IActionResult Index() {
            return View(_userManager.Users);
        }

        [HttpGet]
        public IActionResult Create() {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync(UserViewModel newUser) {
            if (ModelState.IsValid) {
                AppUser user = new AppUser() {
                    UserName = newUser.Name,
                    Email = newUser.Email
                };
                IdentityResult result = await _userManager.CreateAsync(user, newUser.Password);
                if (result.Succeeded) {
                    return RedirectToAction("Index");
                } else {
                    AddErrors(result);
                }
            }
            return View();
        }

        private void AddErrors(IdentityResult result) {
            foreach (IdentityError error in result.Errors) {
                ModelState.AddModelError("", error.Description);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditAsync(string id) {
            AppUser userToEdit = await _userManager.FindByIdAsync(id);
            if (userToEdit == null) {
                return View("NotFound");
            }
            return View(userToEdit);
        }
        [HttpPost]
        public async Task<IActionResult> EditAsync(string id, string email, string password) {
            AppUser user = await _userManager.FindByIdAsync(id);
            if (user != null) {
                IdentityResult validPass = null;
                if (!string.IsNullOrEmpty(email)) {
                    user.Email = email;
                }else {
                    ModelState.AddModelError("", "Email cannot be empty");
                }
                if (!string.IsNullOrEmpty(password)) {
                    validPass = await _passwordValidator.ValidateAsync(_userManager, user, password);
                    if (validPass.Succeeded) {
                        user.PasswordHash = _passwordHasher.HashPassword(user, password);
                    }else {
                        AddErrors(validPass);
                    }
                } else {
                    ModelState.AddModelError("", "Password cannot be empty");
                }
                if (!string.IsNullOrEmpty(email) && validPass != null && validPass.Succeeded ) {
                    IdentityResult result = await _userManager.UpdateAsync(user);
                    if (result.Succeeded) {
                        return RedirectToAction("Index");
                    } else {
                        AddErrors(result);
                    }
                }
            } else {
                ModelState.AddModelError("", "User not found");
            }
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAsync (string id) {
            AppUser userToDelete = await _userManager.FindByIdAsync(id);
            if (userToDelete != null) {
                //IdentityResult result = await _userManager.DeleteAsync(userToDelete);
                IdentityResult result = await _userManager.SetLockoutEndDateAsync(userToDelete, new DateTimeOffset(DateTime.Now.AddMinutes(10))); // locknutý user na 10 min
                if (result.Succeeded) {
                    return RedirectToAction("Index");
                } else {
                    AddErrors(result);
                }
            }
            else {
                ModelState.AddModelError("", "User not found");
            }
            return RedirectToAction("Index");
        }
    }
}
