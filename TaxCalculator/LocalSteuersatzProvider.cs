namespace TaxCalculator;

public class LocalSteuersatzProvider : ISteuersatzProvider
{
    public Task<double> GetUmsatzsteuersatzAsync(UmsatzsteuersatzTyp typ)
    {
        var steuersatz = typ switch
        {
            UmsatzsteuersatzTyp.Null => 0,
            UmsatzsteuersatzTyp.Ermaessigt => 0.07,
            UmsatzsteuersatzTyp.Regel => 0.19,
            _ => throw new InvalidOperationException("Unbekannter Steuersatz"),
        };

        return Task.FromResult(steuersatz);
    }
}
