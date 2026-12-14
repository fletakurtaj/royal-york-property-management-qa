using Domain_Models;
using InfraStructure.Interfaces;
using InfraStructure.ViewModels;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;


namespace InfraStructure.Implementation
{
    public class LoginRepository: ILoginRepository
    {
        private readonly IGenericRepository _genericRepository;
        private readonly RealEstateContext db;
        private readonly IConfiguration _configuration;
        private readonly ITeamMemberStore _teamMemberStore;

        public LoginRepository(IGenericRepository genericRepository, RealEstateContext db, IConfiguration configuration, ITeamMemberStore teamMemberStore)
        {
            _genericRepository = genericRepository;
            this.db = db;
            _configuration = configuration;
            _teamMemberStore = teamMemberStore;
        }

        public string GenerateOTP()
        {
            Random rnd = new Random();
            return rnd.Next(1000, 10000).ToString();
        }

        public bool SendOTP(string email, string otp)
        {
            var smtpEmail = _configuration["Smtp:Email"] ?? Environment.GetEnvironmentVariable("ROYALYORK_SMTP_EMAIL");
            var smtpPassword = _configuration["Smtp:AppPassword"] ?? Environment.GetEnvironmentVariable("ROYALYORK_SMTP_APP_PASSWORD");

            if (string.IsNullOrWhiteSpace(smtpEmail) || string.IsNullOrWhiteSpace(smtpPassword))
            {
                Console.WriteLine("Failed to send email: SMTP environment variables are missing.");
                return false;
            }

            try
            {
                using MailMessage message = new MailMessage();
                message.From = new MailAddress(smtpEmail);
                message.To.Add(email);
                message.Subject = "OTP for Sign Up";
                message.Body = $"Your OTP for sign up is: {otp}";

                using SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(smtpEmail, smtpPassword);
                smtp.EnableSsl = true;

                smtp.Send(message);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send email: {ex.Message}");
                return false;
            }
        }

        public OwnerVm Login(LoginVm model)
        {
            var staffMember = _teamMemberStore.FindByEmail(model.Email);
            if (staffMember != null && staffMember.TemporaryPassword == model.Password)
            {
                return new OwnerVm
                {
                    Id = staffMember.Id,
                    FirstName = staffMember.FirstName,
                    LastName = staffMember.LastName,
                    Email = staffMember.Email,
                    Contact = "Royal York Team",
                    Password = staffMember.TemporaryPassword,
                    Role = staffMember.Role,
                    IsStaffAccount = true,
                    MustChangePassword = staffMember.MustChangePassword
                };
            }

            var result = db.Owners.Where(p => p.Email == model.Email && p.Password == model.Password).FirstOrDefault();
            if (result != null)
            {
                var ownerModel= new OwnerVm() { 
                    Id = result.Id,
                    FirstName = result.FirstName,
                    LastName = result.LastName,
                    Email = result.Email,
                    Contact= result.Contact,
                    Password= result.Password,
                    Role = "WebsiteUser",
                    IsStaffAccount = false,
                    MustChangePassword = false
                };
                return ownerModel;
            }
            else
            {
                return null;
            }
        }

    }
}
