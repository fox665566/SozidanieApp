using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.RegularExpressions;

namespace SozidanieApp.Services
{
    namespace SozidanieApp.Services
    {
        using System.Text.RegularExpressions;

        namespace SozidanieApp.Services
        {
            public static class ValidationService
            {
                public static bool IsNameValid(string name)
                {
                    if (string.IsNullOrWhiteSpace(name)) return false;
                    return name.Length >= 3;
                }

                public static bool IsValidPhone(string phone)
                {
                    if (string.IsNullOrWhiteSpace(phone)) return false;
                    return Regex.IsMatch(phone, @"^[\+]?[78]?[\s\-]?\(?\d{3}\)?[\s\-]?\d{3}[\s\-]?\d{2}[\s\-]?\d{2}$");
                }

                public static bool IsValidEmail(string email)
                {
                    if (string.IsNullOrWhiteSpace(email)) return true; // email необязательный
                    try
                    {
                        var addr = new System.Net.Mail.MailAddress(email);
                        return addr.Address == email;
                    }
                    catch
                    {
                        return false;
                    }
                }
            }
        }
    }
    }

