public class SSNUnderHundred : BaseValidationRule, ValidationRule
{
    public SSNUnderHundred(ILuhnValidator luhnValidator) : base(luhnValidator) { }

    public string Validate(string socialSecurityNumber)
    {
        socialSecurityNumber = CleanAndValidateInput(socialSecurityNumber);

        string year;
        if (socialSecurityNumber.Length == 12)
        {
            year = socialSecurityNumber.Substring(0, 4);
        }
        else
        {
            int yearPrefix = int.Parse(socialSecurityNumber.Substring(0, 2));
            year = yearPrefix <= 24 ? $"20{yearPrefix:D2}" : $"19{yearPrefix:D2}";
        }

        string month = socialSecurityNumber.Substring(socialSecurityNumber.Length == 12 ? 4 : 2, 2);
        string day = socialSecurityNumber.Substring(socialSecurityNumber.Length == 12 ? 6 : 4, 2);


        if (DateTime.TryParseExact($"{year}-{month}-{day}", "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out _))
        {
            return "Personnumret är korrekt. Under 100 år gammal.";
        }

        return "Personnumret har ogiltiga datumuppgifter.";
    }
}
