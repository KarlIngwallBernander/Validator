public class OrganizationValidation : BaseValidationRule, ValidationRule
{
    public OrganizationValidation(ILuhnValidator luhnValidator) : base(luhnValidator) { }

    public string Validate(string orgNumber)
    {
        string cleanedInput = CleanAndValidateInput(orgNumber);

        string organizationType = GetOrganizationType(cleanedInput);

        return $"Organisationsnumret är korrekt. Typ av organisation: {organizationType}.";
    }

    private string GetOrganizationType(string orgNumber)
    {

        if (orgNumber.Length == 12 && orgNumber.StartsWith("16"))
        {
            orgNumber = orgNumber.Substring(2);
        }

        char firstDigit = orgNumber[0];

        return firstDigit switch
        {
            '2' => "Stat, landsting, kommuner, församlingar",
            '5' => "Aktiebolag",
            '6' => "Enkelt bolag",
            '7' => "Ekonomiska föreningar",
            '8' => "Ideella föreningar och stiftelser",
            '9' => "Handelsbolag och kommanditbolag",
            _ => "Okänd typ av organisation"
        };
    }
}
