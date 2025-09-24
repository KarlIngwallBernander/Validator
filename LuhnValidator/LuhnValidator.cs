public class LuhnValidator : ILuhnValidator
{
    public bool ValidateLuhn(string input)
    {
        string cleanedInput = NummerUtils.CleanInput(input);

         if (cleanedInput.Length == 12)
        {
            cleanedInput = cleanedInput.Substring(2);
        }
        if (cleanedInput.Length != 10)
        {
            return false;
        }
        int controlNumber = int.Parse(input[^1].ToString());
        string inputToValidate = cleanedInput.Substring(0, cleanedInput.Length - 1);

        int sum = 0;
        for (int i = 0; i < inputToValidate.Length; i++)
        {
            int digit = int.Parse(inputToValidate[i].ToString());
            if (i % 2 == 0)
            {
                digit *= 2;
                digit = SplitAndSumDigits(digit);
            }
            sum += digit;
        }

        int calculatedDigit = (10 - (sum % 10)) % 10;
        return calculatedDigit == controlNumber;
    }

    private static int SplitAndSumDigits(int number)
    {
        int sum = 0;
        while (number > 0)
        {
            sum += number % 10;
            number /= 10;
        }
        return sum;
    }
}
