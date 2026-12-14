using InfraStructure.ViewModels;

namespace InfraStructure.Interfaces
{
    public interface ITeamMemberStore
    {
        List<TeamMemberVm> GetAll();
        TeamMemberVm? FindByEmail(string email);
        TeamMemberVm? FindById(int id);
        TeamMemberVm Create(TeamMemberCreateVm model);
        bool Update(TeamMemberCreateVm model);
        bool ResetPassword(int id, string newPassword, bool mustChangePassword);
        bool ChangePassword(string email, string currentPassword, string newPassword);
    }
}
