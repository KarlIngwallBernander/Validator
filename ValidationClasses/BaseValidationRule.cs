public class BaseValidationRule
{
    protected readonly ILuhnValidator _luhnValidator;

    protected BaseValidationRule(ILuhnValidator luhnValidator)
    {
        _luhnValidator = luhnValidator;
    }

    protected string CleanAndValidateInput(string inputCheck)
    {
        inputCheck = NummerUtils.CleanInput(inputCheck);
        if (!_luhnValidator.ValidateLuhn(inputCheck))
        {
            throw new ArgumentException("Numret matchar inte kontrollsiffran.");
        }
        return inputCheck;
    }
}
