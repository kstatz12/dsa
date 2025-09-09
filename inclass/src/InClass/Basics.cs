using System.Text;

public static class Basics
{
    public static string Echo(string value)
    {
        return value;
    }

    public static string Truncate(string val, int max)
    {
        if (val.Length <= max)
        {
            return val;
        }
        int idx = 0;
        StringBuilder sb = new StringBuilder();
        while (idx < max)
        {
            try
            {
                var x = val[idx];
                sb.Append(val[idx].ToString());
                idx += 1;
            }
            catch (ArgumentOutOfRangeException) {
                break;
            }
        }
        return sb.ToString();
    }
}
