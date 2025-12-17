using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolSystem.Models;

namespace SchoolSystem.Controllers {
    [Authorize(Roles = "Admin, Superadmin")]
    public class RolesController : Controller {
        private RoleManager<IdentityRole> _roleManager;
        private UserManager<AppUser> _userManager;
        public RolesController(RoleManager<IdentityRole> roleManager, UserManager<AppUser> userManager) {
            _roleManager = roleManager;
            _userManager = userManager;
        }
        public IActionResult Index() {
            return View(_roleManager.Roles);
        }

        public IActionResult Create() {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync(string name) {
            if (ModelState.IsValid) {
                IdentityResult result = await _roleManager.CreateAsync(new IdentityRole(name));
                if (result.Succeeded) {
                    return RedirectToAction("Index");
                } else {
                    AddErrors(result);
                }
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Delete(string id) {
            IdentityRole role = await _roleManager.FindByIdAsync(id);
            if (role != null) {
                return View(role);
            } else {
                ModelState.AddModelError("", "Role not found");
            }
            return View("NotFound");
        }
        [HttpPost]
        public async Task<IActionResult> DeleteAsync(string id) {
            IdentityRole roleToDelete = await _roleManager.FindByIdAsync(id);
            if (roleToDelete != null) {
                IdentityResult result = await _roleManager.DeleteAsync(roleToDelete);
                if (result.Succeeded) {
                    return RedirectToAction("Index");
                } else {
                    AddErrors(result);
                }
            } else {
                ModelState.AddModelError("", "Role not found");
            }
            return View("NotFound");
        }

        private void AddErrors(IdentityResult result) {
            foreach (var error in result.Errors) {
                ModelState.AddModelError("", error.Description);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id) {
            IdentityRole roleToEdit = await _roleManager.FindByIdAsync(id);
            List<AppUser> members = new List<AppUser>();
            List<AppUser> nonMembers = new List<AppUser>();
            foreach (AppUser user in _userManager.Users) {
                var list = await _userManager.IsInRoleAsync(user, roleToEdit.Name) ? members : nonMembers;
                list.Add(user);
            }
            RoleState roleState = new RoleState {
                Role = roleToEdit,
                Members = members,
                NonMembers = nonMembers
            };
            return View(roleState);
        }
        [HttpPost]
        public async Task<IActionResult> EditAsync(RoleModification roleModification) {
            if (ModelState.IsValid) {
                foreach (string addedUserId in roleModification.AddIds) {
                    AppUser addedUser = await _userManager.FindByIdAsync(addedUserId);
                    if (addedUser != null) {
                        IdentityResult result = await _userManager.AddToRoleAsync(addedUser, roleModification.RoleName);
                        if (!result.Succeeded) {
                            AddErrors(result);
                        }
                    }
                }
                foreach (string deletedUserId in roleModification.DeleteIds) {
                    AppUser userToDeleteFromRole = await _userManager.FindByIdAsync(deletedUserId);
                    if (userToDeleteFromRole != null) {
                        IdentityResult result = await _userManager.RemoveFromRoleAsync(userToDeleteFromRole, roleModification.RoleName);
                        if (!result.Succeeded) {
                            AddErrors(result);
                        }
                    }
                }
                return RedirectToAction("Index");
            }
            return await Edit(roleModification.RoleId);
        }
    }
}
