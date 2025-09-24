public class Run
{
public void RunValidator()
{
Console.WriteLine("Ange ett nummer att validera (q för att avsluta):");

string input;
while ((input = Console.ReadLine())?.ToLower() != "q")
{

try

{
    var rule = InputManager.GetValidationRule(input);
    string resultMessage = rule.Validate(input);
    Console.WriteLine(resultMessage);
}
    catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}

    Console.WriteLine("Ange ett nytt nummer (q för att avsluta):");
}
}
}
