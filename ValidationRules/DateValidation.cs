using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace sqlWPF.ValidationRules
{

    class DateValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();
            if (!DateTime.TryParse(input, out DateTime dt))
            {
                return new ValidationResult(false, "Необходимо ввести дату");
            }
            if (Convert.ToDateTime(input) < DateTime.Today)
            {
                return new ValidationResult(false, "Дата не может быть меньше текущей");
            }

            return ValidationResult.ValidResult;
        }
    }
}
