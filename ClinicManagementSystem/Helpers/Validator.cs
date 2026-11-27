using System.Net.Mail;
using System.Text.RegularExpressions;

namespace ClinicManagementSystem.Helpers
{
    public static class Validator
    {
        public static bool IsValidEmail(string email)
        {
            try
            {
                MailAddress address = new MailAddress(email);
                return address.Address == email;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static bool IsValidPhone(string phone)
        {
            phone = phone.Trim();
            return phone == "" || Regex.IsMatch(phone, @"^[0-9+\-() ]{5,20}$");
        }
    }
}
