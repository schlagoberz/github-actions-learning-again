namespace TaxCalculator;

public static class UmsatzsteuerRechner
{
    public static double BerechneBrutto(double netto, Umsatzsteuersatz steuersatz)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(netto);

        return (1 + GetSteuersatz(steuersatz)) * netto;
    }

    private static double GetSteuersatz(Umsatzsteuersatz steuersatz)
    {
        return steuersatz switch
        {
            Umsatzsteuersatz.Null => 0,
            Umsatzsteuersatz.Ermaessigt => 0.07,
            Umsatzsteuersatz.Regel => 0.19,
            _ => throw new InvalidOperationException("Unbekannter Steuersatz"),
        };
    }
}
