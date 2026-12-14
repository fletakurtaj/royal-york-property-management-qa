using InfraStructure.ViewModels;

namespace InfraStructure.Interfaces
{
    public interface IOperationsRepository
    {
        Task<List<ShowingRequestVm>> GetShowingRequests();
        Task<bool> CreateShowingRequest(ShowingRequestVm model);
        Task<bool> UpdateShowingStatus(int id, string status);
        Task<List<MaintenanceTicketVm>> GetMaintenanceTickets();
        Task<List<MaintenanceTicketVm>> GetMaintenanceTicketsForUser(string userRole, string userEmail);
        Task<MaintenanceTicketCreateVm?> GetMaintenanceTicketById(int id);
        Task<bool> CreateMaintenanceTicket(MaintenanceTicketCreateVm model);
        Task<bool> UpdateMaintenanceTicket(MaintenanceTicketCreateVm model);
        Task<List<AgreementVm>> GetLeaseAgreements();
        Task<LeaseAgreementCreateVm?> GetLeaseAgreementById(int id);
        Task<bool> CreateLeaseAgreement(LeaseAgreementCreateVm model);
        Task<bool> UpdateLeaseAgreement(LeaseAgreementCreateVm model);
        Task<List<PaymentRecordVm>> GetPaymentRecords();
        Task<PaymentRecordCreateVm?> GetPaymentRecordById(int id);
        Task<bool> CreatePaymentRecord(PaymentRecordCreateVm model);
        Task<bool> UpdatePaymentRecord(PaymentRecordCreateVm model);
        Task<List<PropertyOptionVm>> GetPropertyOptions();
    }
}
