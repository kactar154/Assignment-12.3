using System.Diagnostics.Metrics;
using System.Text;
using System.Xml;

/*1. (#1047) You are given a string s consisting of lowercase English letters. A duplicate removal consists of choosing two adjacent and equal letters and removing them.

We repeatedly make duplicate removals on s until we no longer can.

Return the final string after all such duplicate removals have been made.It can be proven that the answer is unique.*/



string RemoveDuplicates(string s)
{

    StringBuilder result = new StringBuilder();

    for (int i = 0; i < s.Length; i++)
    {
        if (result.Length > 0 && s[i] == result[result.Length - 1])
        {
            result.Length--;
        }
        else
        {
            result.Append(s[i]);
        }
    }

    return result.ToString();
}

Console.WriteLine(RemoveDuplicates("abbaca")); 