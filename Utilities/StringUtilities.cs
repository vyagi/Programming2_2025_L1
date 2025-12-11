namespace Utilities;

public class StringUtilities
{
    public static int WordsCount(string input) => input.Split(" ").Length;

    public static string ToSentence(string input)
    {
        var lowerCased = input.ToLower();

        return lowerCased[0].ToString().ToUpper() + lowerCased.Substring(1);
    }

    public static string ToPascalCase(string input)
    {
        var split = input.Split(' ');

        var fixedCasing = split.Select(x => ToSentence(x));

        return string.Join("", fixedCasing);
    }

}
