using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace sqlWPF.ValidationRules
{
    class BirthdayValidation :ValidationRule
    {
        public override ValidationResult Validate (object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString( ).Trim( );
            if (!DateTime.TryParse(input, out DateTime dt))
            {
                return new ValidationResult(false, "Необходимо ввести дату");
            }
            if (Convert.ToDateTime(input) > DateTime.Now)
            {
                return new ValidationResult(false, "Дата не может быть больше текущей");
            }
            if (Convert.ToDateTime(input).Year < 1875)
            {
                return new ValidationResult(false, "Дата не может быть меньше 1875 года");
            }
            return ValidationResult.ValidResult;
        }
    }
}
