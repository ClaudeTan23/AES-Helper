using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Serilog;

namespace AES_Helper
{
    public partial class MainWindow : Window
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;       // 256-bit AES
        private const int Iterations = 100000;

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
            string input = txtPlaintext.Text.Trim();
            string secretKey = txtSecretKey.Text.Trim();
            string mode = ((ComboBoxItem)cmbMode.SelectedItem).Content.ToString();

            rtbOutput.Document.Blocks.Clear();

            if (string.IsNullOrWhiteSpace(secretKey))
            {
                MessageBox.Show("Secret Key cannot be empty.");
                return;
            }

            if (mode == "Encrypt")
            {
                var result = Encrypt(input, secretKey);

                if (!result.success)
                {
                    MessageBox.Show(result.EncryptedData);
                    return;
                }

                rtbOutput.AppendText(result.EncryptedData);
            }
            else
            {
                var result = Decrypt(input, secretKey);

                if (!result.success)
                {
                    MessageBox.Show(result.DecryptedData);
                    return;
                }

                rtbOutput.AppendText(result.DecryptedData);
            }
        }

        private (bool success, string EncryptedData) Encrypt(string plainText, string password)
        {
            try
            {
                // Generate random salt
                byte[] salt = new byte[SaltSize];
                byte[] key;
                byte[] iv;
                byte[] cipherText;

                using (var rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(salt);
                }

                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    password,
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256))
                {
                    key = pbkdf2.GetBytes(KeySize);
                }

                using (var aes = Aes.Create())
                {
                    aes.Key = key;
                    aes.GenerateIV();

                    iv = aes.IV;

                    using (var encryptor = aes.CreateEncryptor())
                    {
                        byte[] inputBytes = Encoding.UTF8.GetBytes(plainText);

                        cipherText = encryptor.TransformFinalBlock(
                            inputBytes,
                            0,
                            inputBytes.Length);
                    }
                }

                // Store Salt + IV + CipherText
                byte[] result = salt
                    .Concat(iv)
                    .Concat(cipherText)
                    .ToArray();

                Log.Information("Encryption successful. PlainTextLength={PlainTextLength}", plainText.Length);

                return (true, Convert.ToBase64String(result));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Encryption failed. PlainTextLength={PlainTextLength}", plainText?.Length);

                return (false, $"Failed to encrypt data. Error: {ex.Message}");
            }
        }

        private (bool success, string DecryptedData) Decrypt(string cipherText, string password)
        {
            try
            {
                byte[] fullCipher = Convert.FromBase64String(cipherText);
                byte[] key;
                string decryptedText;

                // Salt(16) + IV(16) minimum
                if (fullCipher.Length < 32)
                {
                    return (false, $"Invalid encrypted data, {cipherText}");
                }

                byte[] salt = fullCipher
                    .Take(SaltSize)
                    .ToArray();

                byte[] iv = fullCipher
                    .Skip(SaltSize)
                    .Take(16)
                    .ToArray();

                byte[] cipher = fullCipher
                    .Skip(SaltSize + 16)
                    .ToArray();

                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    password,
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256))
                {
                    key = pbkdf2.GetBytes(KeySize);
                }

                using (var aes = Aes.Create())
                {
                    aes.Key = key;
                    aes.IV = iv;

                    using (var decryptor = aes.CreateDecryptor())
                    {
                        byte[] decrypted =
                            decryptor.TransformFinalBlock(
                                cipher,
                                0,
                                cipher.Length);

                        decryptedText = Encoding.UTF8.GetString(decrypted);
                    }
                }

                Log.Information("Decryption successful. CipherLength={CipherLength}", cipherText.Length);

                return (true, decryptedText);
            }
            catch (CryptographicException)
            {
                Log.Warning("Decryption failed due to invalid password or corrupted data.");

                return (false, "Invalid password or corrupted encrypted data.");
            }
            catch (FormatException)
            {
                return (false, "Input is not a valid Base64 encrypted string.");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Decryption failed. CipherLength={CipherLength}", cipherText?.Length);

                return (false, $"Failed to decrypt data. Error: {ex.Message}");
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