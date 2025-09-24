using System.Text.RegularExpressions;

public class InputManager
{
private static readonly ILuhnValidator _luhnValidator = new LuhnValidator();

public static ValidationRule GetValidationRule(string input)
{
          
  if (Regex.IsMatch(input, @"^(18\d{2}|19(0[0-9]|1[0-9]|2[0-4]))(0|1)\d[6-9]\d[-]?\d{4}$"))
{
    return new CoordinationOverHundred(_luhnValidator);
}
if (Regex.IsMatch(input, @"^\d{2}(0|1)\d[6-9]\d\+\d{4}$"))
{
    return new CoordinationOverHundred(_luhnValidator);
}

if (Regex.IsMatch(input, @"^\d{4}(0|1)\d[6-9]\d[-]?\d{4}$"))
{
    return new CoordinationUnderHundred(_luhnValidator);
}
if (Regex.IsMatch(input, @"^\d{2}(0|1)\d[6-9]\d[-]?\d{4}$"))
{
    return new CoordinationUnderHundred(_luhnValidator);
}

if (Regex.IsMatch(input, @"^(18\d{2}|19(0[0-9]|1[0-9]|2[0-4]))(0|1)\d[0-3]\d[-]?\d{4}$"))
{
    return new SSNOverHundred(_luhnValidator);
}
if (Regex.IsMatch(input, @"^\d{2}(0|1)\d[0-3]\d\+\d{4}$"))
{
    return new SSNOverHundred(_luhnValidator);
}

if (Regex.IsMatch(input, @"^\d{4}(0|1)\d[0-3]\d[-]?\d{4}$"))
{
    return new SSNUnderHundred(_luhnValidator);
}
if (Regex.IsMatch(input, @"^\d{2}(0|1)\d[0-3]\d[-]?\d{4}$"))
{
    return new SSNUnderHundred(_luhnValidator);
}
if (Regex.IsMatch(input, @"^\d{2}(0|1)\d[0-3]\d\d{4}$"))
{
    return new SSNUnderHundred(_luhnValidator);
}


 if (Regex.IsMatch(input, @"^16\d{3}[2-9]\d{2}-\d{4}$")) 
 {
    return new OrganizationValidation(_luhnValidator);
 }
if (Regex.IsMatch(input, @"^\d{2}[2-9]\d{3}-\d{4}$")) 
{
    return new OrganizationValidation(_luhnValidator);
}
throw new ArgumentException("Ogiltigt format.");
        
}



}
