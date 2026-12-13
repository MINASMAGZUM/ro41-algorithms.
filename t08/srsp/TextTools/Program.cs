using System;
using System.Text;

string[] testInputs =
{
    "",
    "   ",
    " a  b ",
    "А роза упала на лапу Азора",
    "Ахметов Ерлан"
};

Console.WriteLine("=== Проверка CountWords ===");
int[] expectedWords = { 0, 0, 2, 5, 2 };
for (int i = 0; i < testInputs.Length; i++)
{
    string input = testInputs[i];
    int expected = expectedWords[i];
    int actual = TextTools.CountWords(input);
    string status = actual == expected ? "OK" : "FAIL";
    Console.WriteLine($"Вход: \"{input}\" | Ожидаемо: {expected} | Фактически: {actual} | {status}");
}

Console.WriteLine();
Console.WriteLine("=== Проверка IsPalindrome ===");
bool[] expectedPalindromes = { true, true, false, true, false };
for (int i = 0; i < testInputs.Length; i++)
{
    string input = testInputs[i];
    bool expected = expectedPalindromes[i];
    bool actual = TextTools.IsPalindrome(input);
    string status = actual == expected ? "OK" : "FAIL";
    Console.WriteLine($"Вход: \"{input}\" | Ожидаемо: {expected} | Фактически: {actual} | {status}");
}

Console.WriteLine();
Console.WriteLine("=== Проверка Initials ===");
string[] fullNameInputs =
{
    "",
    "   ",
    " a  b ",
    "А роза упала на лапу Азора",
    "Ахметов Ерлан",
    "Ахметов Ерлан Серикұлы"
};
string[] expectedInitials =
{
    "",
    "",
    "А. Б.",
    "А. Р. У. Н. Л. А.",
    "А. Е.",
    "А. Е. С."
};
for (int i = 0; i < fullNameInputs.Length; i++)
{
    string input = fullNameInputs[i];
    string expected = expectedInitials[i];
    string actual = TextTools.Initials(input);
    string status = actual == expected ? "OK" : "FAIL";
    Console.WriteLine($"Вход: \"{input}\" | Ожидаемо: \"{expected}\" | Фактически: \"{actual}\" | {status}");
}

Console.WriteLine();
Console.WriteLine("=== Проверка Repeat (n = 3) ===");
const int repeatCount = 3;
string[] expectedRepeated =
{
    "",
    "         ",
    " a  b  a  b  a  b ",
    "А роза упала на лапу АзораА роза упала на лапу АзораА роза упала на лапу Азора",
    "Ахметов ЕрланАхметов ЕрланАхметов Ерлан"
};
for (int i = 0; i < testInputs.Length; i++)
{
    string input = testInputs[i];
    string expected = expectedRepeated[i];
    string actual = TextTools.Repeat(input, repeatCount);
    string status = actual == expected ? "OK" : "FAIL";
    Console.WriteLine($"Вход: \"{input}\" (n={repeatCount}) | Ожидаемо: \"{expected}\" | Фактически: \"{actual}\" | {status}");
}

static class TextTools
{
    public static int CountWords(string s)
    {
        if (string.IsNullOrEmpty(s))
        {
            return 0;
        }

        int count = 0;
        bool inWord = false;

        for (int i = 0; i < s.Length; i++)
        {
            if (char.IsWhiteSpace(s[i]))
            {
                inWord = false;
            }
            else if (!inWord)
            {
                inWord = true;
                count++;
            }
        }

        return count;
    }

    public static bool IsPalindrome(string s)
    {
        if (string.IsNullOrEmpty(s))
        {
            return true;
        }

        int left = 0;
        int right = s.Length - 1;

        while (left < right)
        {
            while (left < right && char.IsWhiteSpace(s[left]))
            {
                left++;
            }

            while (left < right && char.IsWhiteSpace(s[right]))
            {
                right--;
            }

            if (left < right)
            {
                char cLeft = char.ToLowerInvariant(s[left]);
                char cRight = char.ToLowerInvariant(s[right]);
                if (cLeft != cRight)
                {
                    return false;
                }
            }

            left++;
            right--;
        }

        return true;
    }

    public static string Initials(string fullName)
    {
        if (string.IsNullOrEmpty(fullName))
        {
            return string.Empty;
        }

        var sb = new StringBuilder();
        bool inWord = false;

        for (int i = 0; i < fullName.Length; i++)
        {
            char ch = fullName[i];
            if (char.IsWhiteSpace(ch))
            {
                inWord = false;
            }
            else if (!inWord)
            {
                inWord = true;
                if (sb.Length > 0)
                {
                    sb.Append(' ');
                }
                sb.Append(char.ToUpperInvariant(ch));
                sb.Append('.');
            }
        }

        return sb.ToString();
    }

    public static string Repeat(string s, int n)
    {
        if (string.IsNullOrEmpty(s) || n <= 0)
        {
            return string.Empty;
        }

        var sb = new StringBuilder(s.Length * n);
        for (int i = 0; i < n; i++)
        {
            sb.Append(s);
        }

        return sb.ToString();
    }
}
