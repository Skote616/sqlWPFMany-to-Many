using sqlWPF.Pages;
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
    public class GroupNameValidation:ValidationRule
    {
        public InterestGroupService service { get; set; } = new();
        public GroupsPage page;
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            
            var input = (value ?? "").ToString().Trim();
            if (input == string.Empty)
            {
                return new ValidationResult(false, "Ввод обязателен");
            }

            foreach (var t in service.Groups)
            {


                if ((t.Title).ToLower() == input.ToLower())
                {
                    
                    return new ValidationResult(false, "Данное название уже используется");
                }

            }
            return ValidationResult.ValidResult;
        }
    }
}
