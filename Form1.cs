using BarcodeStandard;
using QRCoder;
using SkiaSharp;

namespace GeneratorKodow;
using BarcodeStandard;
using System.Drawing;
public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void btnGenEan_Click(object sender, EventArgs e)
    {
        string input = txtInput.Text;
        if (input.Length == 12 && input.All(char.IsDigit))
        {
            input = verify(input);
            MessageBox.Show("Obliczona Cyfra Kontrolna: " + input[12] + ". Generuje EAN...");
        }
        else if (input.Length == 13 && input.All(char.IsDigit))
        {
            Console.WriteLine(input[12]);

            Console.WriteLine(verify(input)[12]);
            if(verify(input)[12] == input[12])
            {
                MessageBox.Show("Poprawna cyfra kontrolna, generuje EAN...");
            }
            else
            {
                MessageBox.Show("Niepoprawna cyfra kontrolna");
                return;
            }
            
        }
        else
        {
            MessageBox.Show("Nie poprawny format!");
        }
        
        
        Image doneEAN = EANEncoder.encodeEAN(input);
        setImage(doneEAN);
    }
    
    private string verify(string input)
    {
        input = input.Substring(0, 12);
        int suma =0;
        for (int i = 0; i < 6;i++)
        {
            
            
            suma += input[2*i] - '0';
            suma += (input[2 * i + 1]-'0') * 3;
        }
        int checksumInt =(10 - (suma%10))%10;
        string checksum = checksumInt.ToString();
        
        return input+checksum;
    }

    public void setImage(Image eanCode)
    {
        pictureBoxBarcode.Image = eanCode;
    }
    private void btnGenQr_Click(object sender, EventArgs e)
    {
        string textToEncode = txtInput.Text;

        if (!string.IsNullOrEmpty(textToEncode))
        {
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(textToEncode, QRCodeGenerator.ECCLevel.Q))
            using (QRCode qrCode = new QRCode(qrCodeData))
            {
            
                Bitmap qrCodeImage = qrCode.GetGraphic(20);
                pictureBoxBarcode.Image = qrCodeImage;
            }
        }
    }
}
