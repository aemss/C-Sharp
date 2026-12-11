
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


