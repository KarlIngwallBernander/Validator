public static class NummerUtils
{
    public static string CleanInput(string input)
    {
        return input.Replace("-", "").Replace("+", "").Trim();
    }
}
