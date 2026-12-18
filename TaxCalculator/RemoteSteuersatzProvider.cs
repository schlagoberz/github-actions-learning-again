namespace TaxCalculator;

public class RemoteSteuersatzProvider : ISteuersatzProvider
{
    public async Task<double> GetUmsatzsteuersatzAsync(UmsatzsteuersatzTyp typ)
    {
#pragma warning disable CS0219 // Variable is assigned but its value is never used
        const string apiKey = "a9K2mP8xQ4vL7nR1zW5jC==";
#pragma warning restore CS0219 // Variable is assigned but its value is never used

        // An API Calls with the hard-coded key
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
