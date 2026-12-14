using InfraStructure.Interfaces;
using InfraStructure.ViewModels;
using System.Text.Json;

namespace InfraStructure.Implementation
{
    public class TeamMemberStore : ITeamMemberStore
    {
        private readonly string _filePath;
        private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true };

        public TeamMemberStore()
        {
            var dataDirectory = Path.Combine(Directory.GetCurrentDirectory(), "App_Data");
            Directory.CreateDirectory(dataDirectory);
            _filePath = Path.Combine(dataDirectory, "team-members.json");
            EnsureSeeded();
        }

        public List<TeamMemberVm> GetAll()
        {
            return ReadAll();
        }

        public TeamMemberVm? FindByEmail(string email)
        {
            return ReadAll().FirstOrDefault(m =>
                m.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                m.Email.EndsWith("@royalyork.com", StringComparison.OrdinalIgnoreCase) &&
                m.Active);
        }

        public TeamMemberVm? FindById(int id)
        {
            return ReadAll().FirstOrDefault(m => m.Id == id);
        }

        public TeamMemberVm Create(TeamMemberCreateVm model)
        {
            var members = ReadAll();
            if (!model.Email.EndsWith("@royalyork.com", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Staff accounts must use a @royalyork.com email.");
            }

            var nextId = members.Count == 0 ? 1 : members.Max(m => m.Id) + 1;
            var member = new TeamMemberVm
            {
                Id = nextId,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Role = model.Role,
                TemporaryPassword = model.InitialPassword,
                MustChangePassword = model.MustChangePassword,
                Active = model.Active
            };

            members.Add(member);
            WriteAll(members);
            return member;
        }

        public bool Update(TeamMemberCreateVm model)
        {
            var members = ReadAll();
            var member = members.FirstOrDefault(m => m.Id == model.Id);
            if (member == null)
            {
                return false;
            }

            if (!model.Email.EndsWith("@royalyork.com", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Staff accounts must use a @royalyork.com email.");
            }

            member.FirstName = model.FirstName;
            member.LastName = model.LastName;
            member.Email = model.Email;
            member.Role = model.Role;
            member.MustChangePassword = model.MustChangePassword;
            member.Active = model.Active;
            WriteAll(members);
            return true;
        }

        public bool ResetPassword(int id, string newPassword, bool mustChangePassword)
        {
            var members = ReadAll();
            var member = members.FirstOrDefault(m => m.Id == id);
            if (member == null)
            {
                return false;
            }

            member.TemporaryPassword = newPassword;
            member.MustChangePassword = mustChangePassword;
            WriteAll(members);
            return true;
        }

        public bool ChangePassword(string email, string currentPassword, string newPassword)
        {
            var members = ReadAll();
            var member = members.FirstOrDefault(m => m.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && m.Active);
            if (member == null || member.TemporaryPassword != currentPassword)
            {
                return false;
            }

            member.TemporaryPassword = newPassword;
            member.MustChangePassword = false;
            WriteAll(members);
            return true;
        }

        private void EnsureSeeded()
        {
            if (File.Exists(_filePath))
            {
                UpgradeLegacyStaffEmails();
                return;
            }

            var seed = new List<TeamMemberVm>
            {
                new() { Id = 1, FirstName = "Ariana", LastName = "Stone", Email = "admin@royalyork.com", Role = "Admin", TemporaryPassword = "Password123", MustChangePassword = false, Active = true },
                new() { Id = 2, FirstName = "Mason", LastName = "Reed", Email = "manager@royalyork.com", Role = "Manager", TemporaryPassword = "Password123", MustChangePassword = false, Active = true }
            };

            WriteAll(seed);
        }

        private void UpgradeLegacyStaffEmails()
        {
            var members = ReadAll();
            var updated = false;

            foreach (var member in members)
            {
                if (member.Email.Equals("admin@royalyork.test", StringComparison.OrdinalIgnoreCase))
                {
                    member.Email = "admin@royalyork.com";
                    updated = true;
                }

                if (member.Email.Equals("manager@royalyork.test", StringComparison.OrdinalIgnoreCase))
                {
                    member.Email = "manager@royalyork.com";
                    updated = true;
                }
            }

            if (updated)
            {
                WriteAll(members);
            }
        }

        private List<TeamMemberVm> ReadAll()
        {
            if (!File.Exists(_filePath))
            {
                return new List<TeamMemberVm>();
            }

            var json = File.ReadAllText(_filePath);
            return string.IsNullOrWhiteSpace(json)
                ? new List<TeamMemberVm>()
                : JsonSerializer.Deserialize<List<TeamMemberVm>>(json, SerializerOptions) ?? new List<TeamMemberVm>();
        }

        private void WriteAll(List<TeamMemberVm> members)
        {
            var json = JsonSerializer.Serialize(members, SerializerOptions);
            File.WriteAllText(_filePath, json);
        }
    }
}
