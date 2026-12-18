namespace TaxCalculator;

public class UmsatzsteuerRechner(ISteuersatzProvider steuersatzProvider)
{
    public async Task<double> BerechneBruttoAsync(double netto, UmsatzsteuersatzTyp typ)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(netto);

        return (1 + (await steuersatzProvider.GetUmsatzsteuersatzAsync(typ))) * netto;
    }
}
