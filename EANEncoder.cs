namespace GeneratorKodow;
using System.Drawing;
enum EANEncoding
{
    A,
    B,
    C
}
public class EANEncoder
{
    static Dictionary<char, string> encodingL = new Dictionary<char, string>() {
        {'0', "0001101"}, {'1', "0011001"}, {'2', "0010011"}, {'3', "0111101"},
        {'4', "0100011"}, {'5', "0110001"}, {'6', "0101111"}, {'7', "0111011"},
        {'8', "0110111"}, {'9', "0001011"}
    };

    static Dictionary<char, string> encodingG = new Dictionary<char, string>() {
        {'0', "0100111"}, {'1', "0110011"}, {'2', "0011011"}, {'3', "0100001"},
        {'4', "0011101"}, {'5', "0111001"}, {'6', "0000101"}, {'7', "0010001"},
        {'8', "0001001"}, {'9', "0010111"}
    };

    static Dictionary<char, string> encodingC = new Dictionary<char, string>() {
        {'0', "1110010"}, {'1', "1100110"}, {'2', "1101100"}, {'3', "1000010"},
        {'4', "1011100"}, {'5', "1001110"}, {'6', "1010000"}, {'7', "1000100"},
        {'8', "1001000"}, {'9', "1110100"}
    };
    static Dictionary<char, string> firstDigits = new Dictionary<char, string>() {
        {'0', "LLLLLL"}, {'1', "LLGLGG"}, {'2', "LLGGLG"}, {'3', "LLGGGL"},
        {'4', "LGLLGG"}, {'5', "LGGLLG"}, {'6', "LGGGLL"}, {'7', "LGLGLG"},
        {'8', "LGLGGL"}, {'9', "LGGLGL"}
    };


    public static Image encodeEAN(string toEncode)
    {
        string encoded = "";
        string digitFormat = firstDigits[toEncode[0]];
        if(toEncode.Length!=13)
        {
            throw new Exception("Nie poprawny format kodu EAN");
        }

        encoded += "101";
        for (int i = 1; i <= 6; i++)
        {
            if (digitFormat[i - 1] == 'L')
            {
                encoded += encodingL[toEncode[i]];
            }
            else
            {
                encoded += encodingG[toEncode[i]];
            }
        }
        encoded += "01010";
        for (int i = 7; i <= 12; i++)
        {
            encoded += encodingC[toEncode[i]];
        }
        encoded += "101";

        return DrawEAN13(encoded);
    }

    static Image DrawEAN13(string encodedBarcode)
    {
        int widthPerBar = 4;
        int height = 100;

        Bitmap bmp = new Bitmap(encodedBarcode.Length * widthPerBar, height);
        Graphics g = Graphics.FromImage(bmp);
        g.Clear(Color.White);

        for (int i = 0; i < encodedBarcode.Length; i++)
        {
            if (encodedBarcode[i] == '1')
            {
                g.FillRectangle(Brushes.Black, i * widthPerBar, 0, widthPerBar, height);
            }
        }

        return bmp;
    }

}