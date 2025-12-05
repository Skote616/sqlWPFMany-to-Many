using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace sqlWPF.ValidationRules
{
    internal class NumberValidation :ValidationRule
    {
        public override ValidationResult Validate (object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString( ).Trim( );
            int count = input.Count( );
            if (count != 11)
            {
                return new ValidationResult(false, "Количество символов неверно");
            }
            return ValidationResult.ValidResult;
        }
    }
}
