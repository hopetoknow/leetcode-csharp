using System.Text;

namespace _2710_RemoveTrailingZerosFromAString;

public class Solution
{
    public string RemoveTrailingZeros(string num)
    {
        int lastNonZero = num.Length - 1;

        for (int i = lastNonZero; i >= 0; i--)
        {
            if (num[i] != '0')
            {
                lastNonZero = i;
                break;
            }
        }

        var sb = new StringBuilder(lastNonZero + 1);

        for (int i = 0; i <= lastNonZero; i++)
        {
            sb.Append(num[i]);
        }

        return sb.ToString();
    }

    public string RemoveTrailingZeros2(string num)
    {
        int lastNonZero = num.Length - 1;

        for (int i = lastNonZero; i >= 0; i--)
        {
            if (num[i] != '0')
            {
                lastNonZero = i;
                break;
            }
        }

        return num.Substring(0, lastNonZero + 1);
    }

    public string RemoveTrailingZeros3(string num)
    {
        int lastNonZero = num.Length - 1;

        while (num[lastNonZero] == '0')
        {
            lastNonZero--;
        }

        return num[..(lastNonZero + 1)];
    }

    public string RemoveTrailingZeros4(string num)
    {
        return num.TrimEnd('0');
    }
}
