
// Codewars - 6 kyu - Convert string to camel case
// https://www.codewars.com/kata/517abf86da9663f1d2000003

// Answer 1
static string ToCamelCase(string str)
{
    string[] kelimeler = str.Split('-', '_');

    for (int i = 1; i < kelimeler.Length; i++)
        kelimeler[i] = char.ToUpper(kelimeler[i][0]) + kelimeler[i].Substring(1);

    return string.Join("", kelimeler);
}


// Codewars - 7 kyu - Square Every Digit
// https://www.codewars.com/kata/546e2562b03326a88e000020

// Answer 2
static int SquareDigits(int n)
{
    string sonuc = "";
    string str = n.ToString();
    foreach (char c in str)
    {
        int digit = c - '0';
        int square = digit * digit;
        sonuc += square.ToString();
    }
    return int.Parse(sonuc);
}
