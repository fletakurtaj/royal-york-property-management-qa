using InfraStructure.Interfaces;
using InfraStructure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using RealEstate;

namespace RealEstate.Controllers
{
    public class OperationsController : Controller
    {
        private readonly IOperationsRepository _operationsRepository;

        public OperationsController(IOperationsRepository operationsRepository)
        {
            _operationsRepository = operationsRepository;
        }

        public async Task<IActionResult> Index()
        {
            if (!CanAccessStaffOperations())
            {
                return RedirectToAction("LogIn", "Login");
            }

            return View(await BuildDashboard());
        }

        public async Task<IActionResult> Roles()
        {
            if (!CanAccessManagementOperations())
            {
                return RedirectToAction("LogIn", "Login");
            }

            return View(await BuildDashboard());
        }

        public async Task<IActionResult> Agreements()
        {
            if (!CanAccessManagementOperations())
            {
                return RedirectToAction("LogIn", "Login");
            }

            return View(await BuildDashboard());
        }

        public async Task<IActionResult> CreateAgreement()
        {
            if (!CanAccessManagementOperations())
            {
                return RedirectToAction("LogIn", "Login");
            }

            await PopulateMaintenanceProperties();
            return View(new LeaseAgreementCreateVm
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddYears(1),
                Status = "Draft"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAgreement(LeaseAgreementCreateVm model)
        {
            if (!CanAccessManagementOperations())
            {
                return RedirectToAction("LogIn", "Login");
            }

            if (!ModelState.IsValid)
            {
                await PopulateMaintenanceProperties();
                return View(model);
            }

            await _operationsRepository.CreateLeaseAgreement(model);
            TempData["SuccessMessage"] = "Agreement created successfully.";
            return RedirectToAction("Agreements");
        }

        public async Task<IActionResult> EditAgreement(int id)
        {
            if (!CanAccessManagementOperations())
            {
                return RedirectToAction("LogIn", "Login");
            }

            var agreement = await _operationsRepository.GetLeaseAgreementById(id);
            if (agreement == null)
            {
                return RedirectToAction("Agreements");
            }

            await PopulateMaintenanceProperties();
            return View(agreement);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAgreement(LeaseAgreementCreateVm model)
        {
            if (!CanAccessManagementOperations())
            {
                return RedirectToAction("LogIn", "Login");
            }

            if (!ModelState.IsValid)
            {
                await PopulateMaintenanceProperties();
                return View(model);
            }

            await _operationsRepository.UpdateLeaseAgreement(model);
            TempData["SuccessMessage"] = "Agreement updated successfully.";
            return RedirectToAction("Agreements");
        }

        public async Task<IActionResult> Payments()
        {
            if (!CanAccessManagementOperations())
            {
                return RedirectToAction("LogIn", "Login");
            }

            return View(await _operationsRepository.GetPaymentRecords());
        }

        public async Task<IActionResult> CreatePayment()
        {
            if (!CanAccessManagementOperations())
            {
                return RedirectToAction("LogIn", "Login");
            }

            await PopulateMaintenanceProperties();
            return View(new PaymentRecordCreateVm
            {
                DueDate = DateTime.Today,
                Status = "Pending"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePayment(PaymentRecordCreateVm model)
        {
            if (!CanAccessManagementOperations())
            {
                return RedirectToAction("LogIn", "Login");
            }

            if (!ModelState.IsValid)
            {
                await PopulateMaintenanceProperties();
                return View(model);
            }

            await _operationsRepository.CreatePaymentRecord(model);
            TempData["SuccessMessage"] = "Payment record created successfully.";
            return RedirectToAction("Payments");
        }

        public async Task<IActionResult> EditPayment(int id)
        {
            if (!CanAccessManagementOperations())
            {
                return RedirectToAction("LogIn", "Login");
            }

            var payment = await _operationsRepository.GetPaymentRecordById(id);
            if (payment == null)
            {
                return RedirectToAction("Payments");
            }

            await PopulateMaintenanceProperties();
            return View(payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPayment(PaymentRecordCreateVm model)
        {
            if (!CanAccessManagementOperations())
            {
                return RedirectToAction("LogIn", "Login");
            }

            if (!ModelState.IsValid)
            {
                await PopulateMaintenanceProperties();
                return View(model);
            }

            await _operationsRepository.UpdatePaymentRecord(model);
            TempData["SuccessMessage"] = "Payment record updated successfully.";
            return RedirectToAction("Payments");
        }

        public async Task<IActionResult> Maintenance()
        {
            if (!CanAccessMaintenancePortal())
            {
                return RedirectToAction("LogIn", "Login");
            }

            var role = HttpContext.Session.GetString("UserRole") ?? string.Empty;
            var email = HttpContext.Session.GetString("UserEmail") ?? string.Empty;
            return View(await _operationsRepository.GetMaintenanceTicketsForUser(role, email));
        }

        public async Task<IActionResult> CreateMaintenanceTicket()
        {
            if (!CanAccessMaintenancePortal())
            {
                return RedirectToAction("LogIn", "Login");
            }

            await PopulateMaintenanceProperties();
            return View(BuildMaintenanceDraft());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMaintenanceTicket(MaintenanceTicketCreateVm model)
        {
            if (!CanAccessMaintenancePortal())
            {
                return RedirectToAction("LogIn", "Login");
            }

            if (!ModelState.IsValid)
            {
                await PopulateMaintenanceProperties();
                return View(model);
            }

            await _operationsRepository.CreateMaintenanceTicket(model);
            TempData["SuccessMessage"] = "Maintenance ticket created successfully.";
            return RedirectToAction("Maintenance");
        }

        public async Task<IActionResult> EditMaintenanceTicket(int id)
        {
            if (!CanAccessStaffOperations())
            {
                return RedirectToAction("LogIn", "Login");
            }

            var ticket = await _operationsRepository.GetMaintenanceTicketById(id);
            if (ticket == null)
            {
                return RedirectToAction("Maintenance");
            }

            await PopulateMaintenanceProperties();
            return View(ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMaintenanceTicket(MaintenanceTicketCreateVm model)
        {
            if (!CanAccessStaffOperations())
            {
                return RedirectToAction("LogIn", "Login");
            }

            if (!ModelState.IsValid)
            {
                await PopulateMaintenanceProperties();
                return View(model);
            }

            await _operationsRepository.UpdateMaintenanceTicket(model);
            TempData["SuccessMessage"] = "Maintenance ticket updated successfully.";
            return RedirectToAction("Maintenance");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateShowingStatus(int id, string status)
        {
            if (!CanAccessStaffOperations())
            {
                return RedirectToAction("LogIn", "Login");
            }

            if (status != "Pending" && status != "Approved" && status != "Rejected")
            {
                return RedirectToAction("Index");
            }

            await _operationsRepository.UpdateShowingStatus(id, status);
            return RedirectToAction("Index");
        }

        private async Task<OperationsDashboardVm> BuildDashboard()
        {
            var showings = await _operationsRepository.GetShowingRequests();
            var maintenanceTickets = await _operationsRepository.GetMaintenanceTickets();
            var agreements = await _operationsRepository.GetLeaseAgreements();
            var payments = await _operationsRepository.GetPaymentRecords();

            return new OperationsDashboardVm
            {
                ActiveAssets = 18,
                OccupiedAssets = 13,
                OpenMaintenanceTickets = maintenanceTickets.Count(t => t.Status == "Open" || t.Status == "In Progress"),
                PendingPayments = payments.Count(p => p.Status == "Pending" || p.Status == "Processing"),
                MonthlyRevenue = payments.Where(p => p.Status == "Paid").Sum(p => p.Amount),
                Roles = new List<RoleCardVm>
                {
                    new() { RoleName = "Admin", Responsibility = "Platform governance, approvals, and reporting", AccessLevel = "Full access" },
                    new() { RoleName = "Manager", Responsibility = "Lease workflow, documents, maintenance delegation", AccessLevel = "Management access" },
                    new() { RoleName = "Staff", Responsibility = "Day-to-day operational coordination, showing follow-up, and ticket handling", AccessLevel = "Basic operational access" },
                    new() { RoleName = "Owner", Responsibility = "Asset oversight, revenue view, property profile updates", AccessLevel = "Portfolio access" },
                    new() { RoleName = "Tenant", Responsibility = "Applications, payments, maintenance requests", AccessLevel = "Self-service access" }
                },
                Documents = new List<DocumentAssetVm>
                {
                    new() { PropertyName = "Royal York Downtown Apartment", Category = "Lease Contract", FileName = "lease-downtown-2026.pdf", Status = "Verified" },
                    new() { PropertyName = "Royal York Family Home", Category = "Inspection Photos", FileName = "north-york-inspection.zip", Status = "Uploaded" },
                    new() { PropertyName = "Royal York Office Suite", Category = "Invoice", FileName = "office-suite-june-invoice.pdf", Status = "Pending Review" }
                },
                LeaseWorkflows = new List<LeaseWorkflowVm>
                {
                    new() { ApplicantName = "Mia Thompson", PropertyName = "Royal York Family Home", CurrentStep = "Verification", NextAction = "Manager review documents" },
                    new() { ApplicantName = "Daniel Brooks", PropertyName = "Royal York Office Suite", CurrentStep = "Contract Signature", NextAction = "Send digital agreement" },
                    new() { ApplicantName = "Nora Patel", PropertyName = "Royal York Downtown Apartment", CurrentStep = "Application Submitted", NextAction = "Start background screening" }
                },
                MaintenanceTickets = maintenanceTickets,
                Payments = payments,
                Analytics = new List<AnalyticsMetricVm>
                {
                    new() { Label = "Occupancy Rate", Value = "72%", Detail = "13 of 18 managed assets are occupied" },
                    new() { Label = "Collection Health", Value = "91%", Detail = "Most June rent payments are on track" },
                    new() { Label = "Average Resolution Time", Value = "2.4 days", Detail = "Maintenance tickets are being closed quickly" },
                    new() { Label = "Portfolio Mix", Value = "Residential 61%", Detail = "Residential leads the asset distribution" }
                },
                Showings = showings.OrderByDescending(s => s.RequestedOn).ToList(),
                Agreements = agreements
            };
        }

        private bool CanAccessStaffOperations()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return role == "Admin" || role == "Manager" || role == "Staff";
        }

        private bool CanAccessManagementOperations()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return role == "Admin" || role == "Manager";
        }

        private bool CanAccessMaintenancePortal()
        {
            return !string.IsNullOrWhiteSpace(HttpContext.Session.GetString("FirstName"));
        }

        private MaintenanceTicketCreateVm BuildMaintenanceDraft()
        {
            var loginModel = HttpContext.Session.GetObject<OwnerVm>("LogInModel");

            return new MaintenanceTicketCreateVm
            {
                RequesterName = loginModel != null ? $"{loginModel.FirstName} {loginModel.LastName}".Trim() : string.Empty,
                RequesterEmail = loginModel?.Email ?? string.Empty,
                Priority = "Medium",
                Status = "Open"
            };
        }

        private async Task PopulateMaintenanceProperties()
        {
            ViewBag.PropertyOptions = await _operationsRepository.GetPropertyOptions();
        }
    }
}
