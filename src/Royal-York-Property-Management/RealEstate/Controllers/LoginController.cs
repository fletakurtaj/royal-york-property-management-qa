using Domain_Models;
using InfraStructure.Implementation;
using InfraStructure.Interfaces;
using InfraStructure.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace RealEstate.Controllers
{
    public class LoginController : Controller
    {
        private readonly ILoginRepository _loginRepository;
        private readonly IOwnerRepository _ownerRepository;
        private readonly ITeamMemberStore _teamMemberStore;

        public LoginController(ILoginRepository loginRepository, IOwnerRepository ownerRepository, ITeamMemberStore teamMemberStore)
        {
            _loginRepository = loginRepository;
			_ownerRepository = ownerRepository;
            _teamMemberStore = teamMemberStore;
        }
        public IActionResult SignUp()
		{
			return View();
		}
        [HttpPost]

		public async Task<IActionResult> SignUp(OwnerCreateVm model)
        {
			
			if (ModelState.IsValid)
			{
				// stores model for storing in db after varification
				HttpContext.Session.SetObject("SignUpModel", model);

				// Generate a random 4-digit OTP
				string otp = _loginRepository.GenerateOTP();

				//stores otp for sending to otp varification action
				TempData["otp"] = otp;


				// Send OTP to the provided email address
				bool isOtpSent = _loginRepository.SendOTP(model.Email, otp);

				if (isOtpSent)
				{
					// Redirect to OTP validation action with email and OTP
					return RedirectToAction("Otp");
				}
				else
				{
					TempData["ErrorMessage"] = "Failed to send OTP. Please try again.";
					return View(TempData["ErrorMessage"]);
					
				}
			}

			return View(model);
		}

		//Action for otp vaification of 4 digits
        public async Task<IActionResult> Otp()
        {
            return View();
        }

		//Action for otp vaification of 4 digits after click resent otp
		public async Task<IActionResult> ResentOtp()
		{

			//retrive signupModel from signUp action
			var model = HttpContext.Session.GetObject<OwnerCreateVm>("SignUpModel");

			// Generate a random 4-digit OTP
			string otp2 = _loginRepository.GenerateOTP();

			//stores otp for sending to otp varification action
			TempData["otp"] = otp2;


			// Send OTP to the provided email address
			bool isOtpSent =_loginRepository.SendOTP(model.Email, otp2);

			if (isOtpSent)
			{
				// Redirect to OTP validation action with email and OTP
				return RedirectToAction("Otp");
			}
			else
			{
                TempData["ErrorMessage"] = "Failed to send OTP. Please try again.";
                return View(TempData["ErrorMessage"]);
            }
			
		}

		// POST: /Login/VerifyOtp
		[HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyOtp(string enteredOtp)
        {
            string Otp = (string)TempData["otp"];

			if (Otp == enteredOtp)
            {
                //first stores signup data in db
                var ownerModel = HttpContext.Session.GetObject<OwnerCreateVm>("SignUpModel");

                if(ownerModel != null) 
                {
					await _ownerRepository.AddOwner(ownerModel);
					// OTP is valid, proceed with account creation or further actions
					return RedirectToAction("SignUpCompleted");
				}
                else
                {
					TempData["ErrorMessage"] = "SignUp model not found in session";
					return View(TempData["ErrorMessage"]);
				}
				

            }
            else
            {
                TempData["ErrorMessage"] = "Incorrect OTP. Please try again.";
                return RedirectToAction("Otp");
               
            }
        }
		public async Task<IActionResult> SignUpCompleted()
		{
			return View();
		}



        //Actions for LogIn process
        public async Task<IActionResult> LogIn()
        {
            return View();
        }

		[HttpPost]
        public async Task<IActionResult> LogIn(LoginVm model)
        {
            if (ModelState.IsValid)
            {
				//Retrive owner model from db throug login model and store in session
                var result = _loginRepository.Login(model);
				if (result!=null)
                {
                    if (!result.IsStaffAccount)
                    {
                        result.Role = model.PortalType == "Tenant" ? "Tenant" : "Owner";
                    }

                    if (!PortalMatches(model.PortalType, result.Role))
                    {
                        ViewBag.errorMessage = $"This account belongs to the {result.Role} portal.";
                        return View(model);
                    }

                    //first name store in session for dashboard
                    HttpContext.Session.SetString("FirstName",result.FirstName);
                    HttpContext.Session.SetString("UserRole", result.Role);
                    HttpContext.Session.SetString("PortalType", model.PortalType);
                    HttpContext.Session.SetString("UserEmail", result.Email);
                    HttpContext.Session.SetString("IsStaffAccount", result.IsStaffAccount.ToString());

                    //model store in session for profile
                    HttpContext.Session.SetObject("LogInModel", result);

                    if (result.IsStaffAccount && result.MustChangePassword)
                    {
                        return RedirectToAction("ChangePassword");
                    }

                    return RedirectToAction("Dashboard", "Owner", new { area = "" });  
                }
                else
                {
                    ViewBag.errorMessage = "Invalid email or password";
                    return View(model);
                }

            }
            return View();
        }

        public IActionResult ChangePassword()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrWhiteSpace(email))
            {
                return RedirectToAction("LogIn");
            }

            return View(new ChangePasswordVm { Email = email });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordVm model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!_teamMemberStore.ChangePassword(model.Email, model.CurrentPassword, model.NewPassword))
            {
                ViewBag.errorMessage = "Current password is incorrect.";
                return View(model);
            }

            TempData["SuccessMessage"] = "Password updated. Please log in again.";
            return RedirectToAction("LogOut");
        }

		//Actions for LogOut process
		public async Task<IActionResult> LogOut()
		{
			HttpContext.Session.Remove("FirstName");
            HttpContext.Session.Remove("UserRole");
            HttpContext.Session.Remove("LogInModel");
            HttpContext.Session.Remove("PortalType");
            HttpContext.Session.Remove("UserEmail");
            HttpContext.Session.Remove("IsStaffAccount");
			return RedirectToAction("LogIn", "Login");
		}

        private static bool PortalMatches(string portalType, string role)
        {
            if (portalType.Equals("Tenant", StringComparison.OrdinalIgnoreCase))
            {
                return role.Equals("Tenant", StringComparison.OrdinalIgnoreCase);
            }

            if (portalType.Equals("Staff", StringComparison.OrdinalIgnoreCase))
            {
                return role.Equals("Admin", StringComparison.OrdinalIgnoreCase) || role.Equals("Manager", StringComparison.OrdinalIgnoreCase) || role.Equals("Staff", StringComparison.OrdinalIgnoreCase);
            }

            return role.Equals("Owner", StringComparison.OrdinalIgnoreCase);
        }

	}
}
