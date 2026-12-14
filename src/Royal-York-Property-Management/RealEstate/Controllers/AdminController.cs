using InfraStructure.Interfaces;
using InfraStructure.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace RealEstate.Controllers
{
    public class AdminController : Controller
    {
        private readonly ITeamMemberStore _teamMemberStore;

        public AdminController(ITeamMemberStore teamMemberStore)
        {
            _teamMemberStore = teamMemberStore;
        }

        public IActionResult Team()
        {
            if (!CanManageTeamMembers())
            {
                return RedirectToAction("Dashboard", "Owner");
            }

            ViewBag.TeamMembers = _teamMemberStore.GetAll();
            return View(new TeamMemberCreateVm { MustChangePassword = true, Active = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Team(TeamMemberCreateVm model)
        {
            if (!CanManageTeamMembers())
            {
                return RedirectToAction("Dashboard", "Owner");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.TeamMembers = _teamMemberStore.GetAll();
                return View(model);
            }

            if (_teamMemberStore.FindByEmail(model.Email) != null)
            {
                ViewBag.ErrorMessage = "A team member with this email already exists.";
                ViewBag.TeamMembers = _teamMemberStore.GetAll();
                return View(model);
            }

            var created = _teamMemberStore.Create(model);
            ViewBag.SuccessMessage = $"Team member created. Initial password set for {created.Email}.";
            ViewBag.TeamMembers = _teamMemberStore.GetAll();
            ModelState.Clear();
            return View(new TeamMemberCreateVm { MustChangePassword = true, Active = true });
        }

        public IActionResult EditTeamMember(int id)
        {
            if (!CanManageTeamMembers())
            {
                return RedirectToAction("Dashboard", "Owner");
            }

            var member = _teamMemberStore.FindById(id);
            if (member == null)
            {
                return RedirectToAction("Team");
            }

            return View(new TeamMemberCreateVm
            {
                Id = member.Id,
                FirstName = member.FirstName,
                LastName = member.LastName,
                Email = member.Email,
                Role = member.Role,
                InitialPassword = member.TemporaryPassword,
                MustChangePassword = member.MustChangePassword,
                Active = member.Active
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditTeamMember(TeamMemberCreateVm model)
        {
            if (!CanManageTeamMembers())
            {
                return RedirectToAction("Dashboard", "Owner");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var duplicate = _teamMemberStore.FindByEmail(model.Email);
            if (duplicate != null && duplicate.Id != model.Id)
            {
                ViewBag.ErrorMessage = "A team member with this email already exists.";
                return View(model);
            }

            _teamMemberStore.Update(model);
            TempData["SuccessMessage"] = "Team member updated successfully.";
            return RedirectToAction("Team");
        }

        public IActionResult ResetTeamMemberPassword(int id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Dashboard", "Owner");
            }

            var member = _teamMemberStore.FindById(id);
            if (member == null)
            {
                return RedirectToAction("Team");
            }

            return View(new TeamMemberResetPasswordVm
            {
                Id = member.Id,
                Email = member.Email,
                MustChangePassword = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResetTeamMemberPassword(TeamMemberResetPasswordVm model)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Dashboard", "Owner");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _teamMemberStore.ResetPassword(model.Id, model.NewPassword, model.MustChangePassword);
            TempData["SuccessMessage"] = $"Password reset for {model.Email}.";
            return RedirectToAction("Team");
        }

        private bool CanManageTeamMembers()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return role == "Admin" || role == "Manager";
        }
    }
}
