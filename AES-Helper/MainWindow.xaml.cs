using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Serilog;

namespace AES_Helper
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.File(
                    "logs/app-.log",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 14)
                .CreateLogger();

            Log.Information("Application started.");
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            string plainText = txtPlaintext.Text.Trim();
            string secretKey = txtSecretKey.Text.Trim();
            string mode = ((ComboBoxItem)cmbMode.SelectedItem).Content.ToString();

            if (mode == "Encrypt")
            {
                var result = Encrypt(plainText, secretKey);

                rtbOutput.Document.Blocks.Clear();

                if (!result.success)
                {
                    MessageBox.Show(result.EncryptedData);
                    return;
                }

                rtbOutput.AppendText(result.EncryptedData);
            }
            else if (mode == "Decrypt")
            {
                var result = Decrypt(plainText, secretKey);

                rtbOutput.Document.Blocks.Clear();

                if (!result.success)
                {
                    MessageBox.Show(result.DecryptedData);
                    return;
                }

                rtbOutput.AppendText(result.DecryptedData);
            }
        }

        private (bool success, string EncryptedData) Encrypt(string plainText, string key)
        {
            try
            {
                var aes = Aes.Create();
                aes.Key = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(key));
                aes.GenerateIV();

                var encryptor = aes.CreateEncryptor();

                byte[] inputBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] cipherText = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);

                byte[] result = aes.IV.Concat(cipherText).ToArray();

                Log.Information("Encryption successful. PlainTextLength={PlainTextLength}", plainText.Length);

                return (true, Convert.ToBase64String(result));
            }
            catch (Exception ex)
            {
                string msg = $"Failed to encrypt data. Error: {ex.Message}";

                Log.Error(ex, "Encryption failed. PlainTextLength={PlainTextLength}", plainText?.Length);

                return (false, msg);
            }
        }

        private (bool success, string DecryptedData) Decrypt(string cipherText, string key)
        {
            try
            {
                byte[] fullCipher = Convert.FromBase64String(cipherText);

                var aes = Aes.Create();
                aes.Key = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(key));

                byte[] iv = fullCipher.Take(16).ToArray();
                byte[] cipher = fullCipher.Skip(16).ToArray();

                aes.IV = iv;

                var decryptor = aes.CreateDecryptor();

                byte[] decrypted = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);

                string decryptedText = Encoding.UTF8.GetString(decrypted);

                Log.Information("Decryption successful. CipherLength={CipherLength}", cipherText.Length);

                return (true, decryptedText);
            }
            catch (Exception ex)
            {
                string msg = $"Failed to decrypt data. Error: {ex.Message}";

                Log.Error(ex, "Decryption failed. CipherLength={CipherLength}", cipherText?.Length);

                return (false, msg);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            Log.Information("Application closed.");

            Log.CloseAndFlush();

            base.OnClosed(e);
        }
    }
}