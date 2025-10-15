using System.Security.Cryptography;
using System.Text;
using System.Web;
using Microsoft.AspNetCore.WebUtilities;

namespace SecurityHelper;
public class SecurityHelper
{
    public string encript(string plaintext, string saltvalue)
    {
        string encrypteddata = Encrypt(plaintext, saltvalue);
        return encrypteddata;
    }
    public string deccript(string encryptedText, string saltvalue)
    {
        string decryptedData = Decrypt(encryptedText, saltvalue);
        return decryptedData;
    }
    static string Encrypt(string plaintext, string password)
    {
        byte[] salt = GenerateRandomBytes(16); // Random salt
        byte[] key = DeriveKeyFromPassword(password, salt); // Derive AES-256 key
        byte[] iv = GenerateRandomBytes(16); // Random IV

        using (Aes aes = Aes.Create())
        {
            aes.Key = key;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using (var encryptor = aes.CreateEncryptor())
            {
                byte[] plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
                byte[] encryptedBytes = encryptor.TransformFinalBlock(plaintextBytes, 0, plaintextBytes.Length);

                // Combine Salt + IV + Encrypted Data
                byte[] result = new byte[salt.Length + iv.Length + encryptedBytes.Length];
                Buffer.BlockCopy(salt, 0, result, 0, salt.Length);
                Buffer.BlockCopy(iv, 0, result, salt.Length, iv.Length);
                Buffer.BlockCopy(encryptedBytes, 0, result, salt.Length + iv.Length, encryptedBytes.Length);

                return Convert.ToBase64String(result); // Return as Base64 for storage
            }
        }
    }

    static string Decrypt(string encryptedText, string password)
    {
        byte[] fullCipher = Convert.FromBase64String(encryptedText);

        byte[] salt = new byte[16];
        byte[] iv = new byte[16];
        byte[] cipherBytes = new byte[fullCipher.Length - salt.Length - iv.Length];

        // Extract Salt, IV, and CipherText
        Buffer.BlockCopy(fullCipher, 0, salt, 0, salt.Length);
        Buffer.BlockCopy(fullCipher, salt.Length, iv, 0, iv.Length);
        Buffer.BlockCopy(fullCipher, salt.Length + iv.Length, cipherBytes, 0, cipherBytes.Length);

        byte[] key = DeriveKeyFromPassword(password, salt);

        using (Aes aes = Aes.Create())
        {
            aes.Key = key;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using (var decryptor = aes.CreateDecryptor())
            {
                byte[] decryptedBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }
    }

    static byte[] GenerateRandomBytes(int size)
    {
        byte[] data = new byte[size];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(data);
        }
        return data;
    }

    static byte[] DeriveKeyFromPassword(string password, byte[] salt)
    {
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
        {
            return pbkdf2.GetBytes(32); // 256-bit key
        }
    }


    public string GenerateSignedUrl(string baseUrl, string resetHelper, int validitySeconds, string saltvalue)
    {
        long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + validitySeconds;

        // 🔹 Step 1: Build the query string with additional parameters
        string dataToSign = $"{baseUrl}?resethelper={resetHelper}&expires={timestamp}";

        // 🔹 Step 2: Generate the HMAC signature
        string signature = ComputeHMACSHA256(dataToSign, saltvalue);

        // 🔹 Step 3: Return the full signed URL
        return $"{dataToSign}&signature={signature}";
    }


    public bool ValidateSignedUrl(string url, string saltvalue)
    {
        Uri uri = new Uri(url);
        var queryParams = QueryHelpers.ParseQuery(uri.Query);

        // 🔹 Step 1: Check if all required parameters exist
        if (!queryParams.ContainsKey("expires") || !queryParams.ContainsKey("signature") || !queryParams.ContainsKey("resethelper"))
            return false;

        // 🔹 Step 2: Parse the expiration time
        if (!long.TryParse(queryParams["expires"], out long expires))
            return false;

        string providedSignature = queryParams["signature"];
        string resetHelper = queryParams["resethelper"];

        // 🔹 Step 3: Check if the URL has expired
        long currentTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (currentTime > expires)
        {
            Console.WriteLine($"URL Expired! Current Time: {currentTime}, Expiry: {expires}");
            return false;
        }

        // 🔹 Step 4: Reconstruct the original data to sign
        string baseUrl = uri.GetLeftPart(UriPartial.Path); // Only scheme, host, and path
        string dataToSign = $"{baseUrl}?resethelper={resetHelper}&expires={expires}";

        // 🔹 Step 5: Recalculate the expected signature
        string expectedSignature = ComputeHMACSHA256(dataToSign, saltvalue);

        // 🔹 Step 6: Compare expected vs provided signature
        if (providedSignature != expectedSignature)
        {
            Console.WriteLine($"Signature Mismatch! Expected: {expectedSignature}, Provided: {providedSignature}");
            return false;
        }

        return true;
    }
    private static string ComputeHMACSHA256(string data, string secretKey)
    {
        using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey)))
        {
            byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return WebEncoders.Base64UrlEncode(hash);
        }
    }
}
