using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Threading.Tasks;

namespace sqlWPF.ValidationRules
{
    class PasswordValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            {
                bool symbols = false, letters = false, numbers = false, lower = false, upper = false;
                var input = (value ?? "").ToString().Trim();
                if (input == string.Empty)
                {
                    return new ValidationResult(false, "Ввод обязателен");
                }

                if (input.Length < 8)
                {
                    return new ValidationResult(false, "Длина пароля не меньше 8 символов");
                }


                    foreach (var t in input)
                    {
                        if (char.IsLower(t))
                        {
                            lower = true;
                        }
                        if (char.IsLetter(t))
                        {
                            letters = true;
                        }
                        if (char.IsUpper(t))
                        {
                            upper = true;
                        }
                        if (char.IsSymbol(t))
                        {
                            symbols = true;
                        }
                        if (char.IsNumber(t))
                        {
                            numbers = true;
                        }
                    }
                    if(lower==false)
                    {
                        return new ValidationResult(false, "Нет нижнего регистра");
                    }
                    if (upper == false)
                    {
                        return new ValidationResult(false, "Нет верхнего регистра");
                    }
                    if (letters == false)
                    {
                        return new ValidationResult(false, "Нет букв");
                    }
                    if (numbers == false)
                    {
                        return new ValidationResult(false, "Нет цифр");
                    }
                    if (symbols == false)
                    {
                        return new ValidationResult(false, "Нет символов");
                    }
                

                return ValidationResult.ValidResult;
            }
        }
    }
}
