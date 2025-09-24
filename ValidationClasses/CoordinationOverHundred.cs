public class CoordinationOverHundred : BaseValidationRule, ValidationRule
{
    public CoordinationOverHundred(ILuhnValidator luhnValidator) : base(luhnValidator) { }

    public string Validate(string socialSecurityNumber)
    {
    
        socialSecurityNumber = CleanAndValidateInput(socialSecurityNumber);

        string year;
        if (socialSecurityNumber.Length == 12)
        {
            
            year = socialSecurityNumber.Substring(0, 4);
        }
        else if (socialSecurityNumber.Length == 10)
        {
           
            int yearPrefix = int.Parse(socialSecurityNumber.Substring(0, 2));
            year = yearPrefix <= 24 ? $"19{yearPrefix:D2}" : $"18{yearPrefix:D2}";
        }
        else
        {
            return "Ogiltigt format på samordningsnumret.";
        }

       
        string month = socialSecurityNumber.Substring(socialSecurityNumber.Length == 12 ? 4 : 2, 2);
        int day = int.Parse(socialSecurityNumber.Substring(socialSecurityNumber.Length == 12 ? 6 : 4, 2)) - 60;

       
        if (DateTime.TryParseExact($"{year}-{month}-{day}", "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out _))
        {
            return "Samordningsnumret är korrekt. Över 100 år gammal.";
        }

        return "Samordningsnumret har ogiltiga datumuppgifter.";
    }
    
}
