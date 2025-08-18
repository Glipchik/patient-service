namespace PatientService.API.Parsers;

public static class DateParameterParser
{
    public static (string Comparator, DateOnly Date) Parse(string param)
    {
        string comparator = "eq";
        string dateString = param;

        if (param.Length > 2 && new[] { "gt", "ge", "lt", "le", "eq" }.Contains(param[..2]))
        {
            comparator = param[..2];
            dateString = param[2..];
        }

        if (DateOnly.TryParse(dateString, out DateOnly date))
        {
            return (comparator, date);
        }

        throw new ArgumentException("Invalid date format.");
    }
}
