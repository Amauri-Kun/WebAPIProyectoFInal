
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Validations;

public class DecimalMinAttribute : ValidationAttribute
{
    private readonly decimal _minimum;

    public DecimalMinAttribute(double minimum)
    {
        _minimum = (decimal)minimum;
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
            return true;

        if (value is decimal number)
            return number >= _minimum;

        return false;
    }
}
