using Domain_Models;
using InfraStructure.Interfaces;
using InfraStructure.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace InfraStructure.Implementation
{
    public class OperationsRepository : IOperationsRepository
    {
        private readonly RealEstateContext _db;
        private readonly IGenericRepository _genericRepository;

        public OperationsRepository(RealEstateContext db, IGenericRepository genericRepository)
        {
            _db = db;
            _genericRepository = genericRepository;
        }

        public async Task<List<ShowingRequestVm>> GetShowingRequests()
        {
            return await _db.ShowingRequests
                .Include(s => s.Property)
                .OrderByDescending(s => s.RequestedOn)
                .Select(s => new ShowingRequestVm
                {
                    Id = s.Id,
                    PropertyId = s.PropertyId,
                    PropertyTitle = s.Property.Title,
                    VisitorName = s.VisitorName,
                    VisitorEmail = s.VisitorEmail,
                    VisitorPhone = s.VisitorPhone,
                    PreferredDate = s.PreferredDate,
                    PreferredTime = s.PreferredTime,
                    Notes = s.Notes,
                    Status = s.Status,
                    RequestedOn = s.RequestedOn
                })
                .ToListAsync();
        }

        public async Task<bool> CreateShowingRequest(ShowingRequestVm model)
        {
            var request = new ShowingRequest
            {
                PropertyId = model.PropertyId,
                VisitorName = model.VisitorName,
                VisitorEmail = model.VisitorEmail,
                VisitorPhone = model.VisitorPhone,
                PreferredDate = model.PreferredDate,
                PreferredTime = model.PreferredTime,
                Notes = model.Notes ?? string.Empty,
                Status = "Pending",
                RequestedOn = DateTime.UtcNow
            };

            return await _genericRepository.Create(request);
        }

        public async Task<bool> UpdateShowingStatus(int id, string status)
        {
            var request = await _db.ShowingRequests.FirstOrDefaultAsync(s => s.Id == id);
            if (request == null)
            {
                return false;
            }

            request.Status = status;
            return await _genericRepository.Update(request);
        }

        public async Task<List<MaintenanceTicketVm>> GetMaintenanceTickets()
        {
            return await _db.MaintenanceTickets
                .Include(t => t.Property)
                .OrderByDescending(t => t.CreatedOn)
                .Select(t => new MaintenanceTicketVm
                {
                    Id = t.Id,
                    PropertyId = t.PropertyId,
                    TicketCode = t.TicketCode,
                    PropertyName = t.Property.Title,
                    RequesterName = t.RequesterName,
                    RequesterEmail = t.RequesterEmail,
                    IssueType = t.IssueType,
                    Description = t.Description,
                    AssignedTo = t.AssignedTo,
                    Priority = t.Priority,
                    Status = t.Status,
                    CreatedOn = t.CreatedOn,
                    UpdatedOn = t.UpdatedOn
                })
                .ToListAsync();
        }

        public async Task<List<MaintenanceTicketVm>> GetMaintenanceTicketsForUser(string userRole, string userEmail)
        {
            if (userRole == "Admin" || userRole == "Manager")
            {
                return await GetMaintenanceTickets();
            }

            return await _db.MaintenanceTickets
                .Include(t => t.Property)
                .Where(t => t.RequesterEmail == userEmail || t.Property.Owner.Email == userEmail)
                .OrderByDescending(t => t.CreatedOn)
                .Select(t => new MaintenanceTicketVm
                {
                    Id = t.Id,
                    PropertyId = t.PropertyId,
                    TicketCode = t.TicketCode,
                    PropertyName = t.Property.Title,
                    RequesterName = t.RequesterName,
                    RequesterEmail = t.RequesterEmail,
                    IssueType = t.IssueType,
                    Description = t.Description,
                    AssignedTo = t.AssignedTo,
                    Priority = t.Priority,
                    Status = t.Status,
                    CreatedOn = t.CreatedOn,
                    UpdatedOn = t.UpdatedOn
                })
                .ToListAsync();
        }

        public async Task<MaintenanceTicketCreateVm?> GetMaintenanceTicketById(int id)
        {
            return await _db.MaintenanceTickets
                .Select(t => new MaintenanceTicketCreateVm
                {
                    Id = t.Id,
                    TicketCode = t.TicketCode,
                    PropertyId = t.PropertyId,
                    RequesterName = t.RequesterName,
                    RequesterEmail = t.RequesterEmail,
                    IssueType = t.IssueType,
                    Description = t.Description,
                    Priority = t.Priority,
                    Status = t.Status,
                    AssignedTo = t.AssignedTo
                })
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<bool> CreateMaintenanceTicket(MaintenanceTicketCreateVm model)
        {
            var nextId = await _db.MaintenanceTickets.Select(t => (int?)t.Id).MaxAsync() ?? 0;
            var ticket = new MaintenanceTicket
            {
                TicketCode = $"RY-MT-{nextId + 1001}",
                PropertyId = model.PropertyId,
                RequesterName = model.RequesterName,
                RequesterEmail = model.RequesterEmail,
                IssueType = model.IssueType,
                Description = model.Description ?? string.Empty,
                Priority = model.Priority,
                Status = string.IsNullOrWhiteSpace(model.Status) ? "Open" : model.Status,
                AssignedTo = string.IsNullOrWhiteSpace(model.AssignedTo) ? "Unassigned" : model.AssignedTo,
                CreatedOn = DateTime.UtcNow
            };

            return await _genericRepository.Create(ticket);
        }

        public async Task<bool> UpdateMaintenanceTicket(MaintenanceTicketCreateVm model)
        {
            var ticket = await _db.MaintenanceTickets.FirstOrDefaultAsync(t => t.Id == model.Id);
            if (ticket == null)
            {
                return false;
            }

            ticket.PropertyId = model.PropertyId;
            ticket.RequesterName = model.RequesterName;
            ticket.RequesterEmail = model.RequesterEmail;
            ticket.IssueType = model.IssueType;
            ticket.Description = model.Description ?? string.Empty;
            ticket.Priority = model.Priority;
            ticket.Status = model.Status;
            ticket.AssignedTo = string.IsNullOrWhiteSpace(model.AssignedTo) ? "Unassigned" : model.AssignedTo;
            ticket.UpdatedOn = DateTime.UtcNow;

            return await _genericRepository.Update(ticket);
        }

        public async Task<List<PropertyOptionVm>> GetPropertyOptions()
        {
            return await _db.Properties
                .OrderBy(p => p.Title)
                .Select(p => new PropertyOptionVm
                {
                    Id = p.Id,
                    Title = p.Title
                })
                .ToListAsync();
        }

        public async Task<List<AgreementVm>> GetLeaseAgreements()
        {
            return await _db.LeaseAgreements
                .Include(a => a.Property)
                .OrderByDescending(a => a.CreatedOn)
                .Select(a => new AgreementVm
                {
                    Id = a.Id,
                    PropertyId = a.PropertyId,
                    AgreementCode = a.AgreementCode,
                    PropertyTitle = a.Property.Title,
                    TenantName = a.TenantName,
                    StartDate = a.StartDate,
                    EndDate = a.EndDate,
                    MonthlyRent = a.MonthlyRent,
                    Status = a.Status
                })
                .ToListAsync();
        }

        public async Task<LeaseAgreementCreateVm?> GetLeaseAgreementById(int id)
        {
            return await _db.LeaseAgreements
                .Select(a => new LeaseAgreementCreateVm
                {
                    Id = a.Id,
                    AgreementCode = a.AgreementCode,
                    PropertyId = a.PropertyId,
                    TenantName = a.TenantName,
                    StartDate = a.StartDate,
                    EndDate = a.EndDate,
                    MonthlyRent = a.MonthlyRent,
                    Status = a.Status
                })
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<bool> CreateLeaseAgreement(LeaseAgreementCreateVm model)
        {
            var nextId = await _db.LeaseAgreements.Select(a => (int?)a.Id).MaxAsync() ?? 0;
            var agreement = new LeaseAgreement
            {
                AgreementCode = string.IsNullOrWhiteSpace(model.AgreementCode) ? $"RY-AGR-{nextId + 201}" : model.AgreementCode,
                PropertyId = model.PropertyId,
                TenantName = model.TenantName,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                MonthlyRent = model.MonthlyRent,
                Status = model.Status,
                CreatedOn = DateTime.UtcNow
            };

            return await _genericRepository.Create(agreement);
        }

        public async Task<bool> UpdateLeaseAgreement(LeaseAgreementCreateVm model)
        {
            var agreement = await _db.LeaseAgreements.FirstOrDefaultAsync(a => a.Id == model.Id);
            if (agreement == null)
            {
                return false;
            }

            agreement.PropertyId = model.PropertyId;
            agreement.TenantName = model.TenantName;
            agreement.StartDate = model.StartDate;
            agreement.EndDate = model.EndDate;
            agreement.MonthlyRent = model.MonthlyRent;
            agreement.Status = model.Status;

            return await _genericRepository.Update(agreement);
        }

        public async Task<List<PaymentRecordVm>> GetPaymentRecords()
        {
            return await _db.PaymentRecords
                .Include(p => p.Property)
                .OrderBy(p => p.DueDate)
                .Select(p => new PaymentRecordVm
                {
                    Id = p.Id,
                    PropertyId = p.PropertyId,
                    TenantName = p.TenantName,
                    PropertyName = p.Property.Title,
                    Amount = p.Amount,
                    Method = p.Method,
                    Status = p.Status,
                    DueDate = p.DueDate,
                    PaidOn = p.PaidOn
                })
                .ToListAsync();
        }

        public async Task<PaymentRecordCreateVm?> GetPaymentRecordById(int id)
        {
            return await _db.PaymentRecords
                .Select(p => new PaymentRecordCreateVm
                {
                    Id = p.Id,
                    PropertyId = p.PropertyId,
                    TenantName = p.TenantName,
                    Amount = p.Amount,
                    Method = p.Method,
                    Status = p.Status,
                    DueDate = p.DueDate,
                    PaidOn = p.PaidOn
                })
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> CreatePaymentRecord(PaymentRecordCreateVm model)
        {
            var payment = new PaymentRecord
            {
                PropertyId = model.PropertyId,
                TenantName = model.TenantName,
                Amount = model.Amount,
                Method = model.Method,
                Status = model.Status,
                DueDate = model.DueDate,
                PaidOn = model.PaidOn
            };

            return await _genericRepository.Create(payment);
        }

        public async Task<bool> UpdatePaymentRecord(PaymentRecordCreateVm model)
        {
            var payment = await _db.PaymentRecords.FirstOrDefaultAsync(p => p.Id == model.Id);
            if (payment == null)
            {
                return false;
            }

            payment.PropertyId = model.PropertyId;
            payment.TenantName = model.TenantName;
            payment.Amount = model.Amount;
            payment.Method = model.Method;
            payment.Status = model.Status;
            payment.DueDate = model.DueDate;
            payment.PaidOn = model.PaidOn;

            return await _genericRepository.Update(payment);
        }
    }
}
