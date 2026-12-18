namespace TaxCalculator;

public class RemoteSteuersatzProvider : ISteuersatzProvider
{
    public async Task<double> GetUmsatzsteuersatzAsync(UmsatzsteuersatzTyp typ)
    {
        // An API call, key is provided somewhere else and not hard-coded
        // ...
        await Task.Delay(1000);
        var steuersatz = typ switch
        {
            UmsatzsteuersatzTyp.Null => 0,
            UmsatzsteuersatzTyp.Ermaessigt => 0.07,
            UmsatzsteuersatzTyp.Regel => 0.19,
            _ => throw new InvalidOperationException("Unbekannter Steuersatz"),
        };

        return steuersatz;
    }
}
