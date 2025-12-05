using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Threading.Tasks;
using sqlWPF.Service;
using sqlWPF.Lists;

namespace sqlWPF.ValidationRules
{
    class EmailValidation:ValidationRule
    {
        public UserService service { get; set; } = new();
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();
            if (input == string.Empty)
            {
                return new ValidationResult(false, "Ввод обязателен");
            }
            if (!input.Contains("@"))
            {
                return new ValidationResult(false, "Ввод неверен. Необходимо использовать '@'");
            }
            foreach(var t in service.Users)
            {
                 
               
                    if ((t.Email).ToLower() == input.ToLower())
                    {
                        return new ValidationResult(false, "Данный Email занят");
                    }
                
            }
            return ValidationResult.ValidResult;
        }
    }
}

