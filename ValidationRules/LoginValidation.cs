using sqlWPF.Service;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace sqlWPF.ValidationRules
{
    class LoginValidation:ValidationRule
    {
        public UserService service { get; set; } = new();
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();
            if (input == string.Empty)
            {
                return new ValidationResult(false, "Ввод обязателен");
            }
            if (input.Length < 5 )
            {
                return new ValidationResult(false, "Длина логина должна быть больше 5");
            }
            foreach (var t in service.Users)
            {
                if ((t.Login).ToLower() == input.ToLower())
                {
                    return new ValidationResult(false, "Данный логин занят");
                }
            }
            return ValidationResult.ValidResult;
        }
    
    }

}
