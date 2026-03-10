using System;
using System.Security.Cryptography;
using System.Text;

namespace Siticone_hrms.Security
{
    public static class TOTPHelper
    {
        private const int TOTP_SIZE = 6;
        private const int TIME_STEP = 30; // seconds

        /// <summary>
        /// Generates a new secret key for TOTP
        /// </summary>
        public static string GenerateSecret()
        {
            byte[] buffer = new byte[20];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(buffer);
            }
            return Base32Encode(buffer);
        }

        /// <summary>
        /// Generates current TOTP code from secret
        /// </summary>
        public static string GenerateCode(string secret)
        {
            long timeStep = GetCurrentTimeStep();
            return GenerateCodeAtTimeStep(secret, timeStep);
        }

        /// <summary>
        /// Verifies TOTP code (allows 1 step before/after for clock skew)
        /// </summary>
        public static bool VerifyCode(string secret, string code)
        {
            if (string.IsNullOrEmpty(secret) || string.IsNullOrEmpty(code))
                return false;

            long currentStep = GetCurrentTimeStep();

            // Check current, previous, and next time step (90 second window)
            for (int i = -1; i <= 1; i++)
            {
                string validCode = GenerateCodeAtTimeStep(secret, currentStep + i);
                if (code == validCode)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Generates QR code URI for authenticator apps
        /// </summary>
        public static string GenerateQRCodeUri(string secret, string email, string issuer = "HRMS")
        {
            return $"otpauth://totp/{issuer}:{email}?secret={secret}&issuer={issuer}&digits={TOTP_SIZE}&period={TIME_STEP}";
        }

        private static long GetCurrentTimeStep()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeSeconds() / TIME_STEP;
        }

        private static string GenerateCodeAtTimeStep(string secret, long timeStep)
        {
            byte[] key = Base32Decode(secret);
            byte[] timeBytes = BitConverter.GetBytes(timeStep);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(timeBytes);

            using (var hmac = new HMACSHA1(key))
            {
                byte[] hash = hmac.ComputeHash(timeBytes);
                int offset = hash[hash.Length - 1] & 0x0F;
                int binary = ((hash[offset] & 0x7F) << 24) |
                            ((hash[offset + 1] & 0xFF) << 16) |
                            ((hash[offset + 2] & 0xFF) << 8) |
                            (hash[offset + 3] & 0xFF);

                int otp = binary % (int)Math.Pow(10, TOTP_SIZE);
                return otp.ToString().PadLeft(TOTP_SIZE, '0');
            }
        }

        private static string Base32Encode(byte[] data)
        {
            const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
            StringBuilder result = new StringBuilder();
            int buffer = 0;
            int bitsLeft = 0;

            foreach (byte b in data)
            {
                buffer = (buffer << 8) | b;
                bitsLeft += 8;
                while (bitsLeft >= 5)
                {
                    result.Append(alphabet[(buffer >> (bitsLeft - 5)) & 0x1F]);
                    bitsLeft -= 5;
                }
            }

            if (bitsLeft > 0)
            {
                result.Append(alphabet[(buffer << (5 - bitsLeft)) & 0x1F]);
            }

            return result.ToString();
        }

        private static byte[] Base32Decode(string input)
        {
            const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
            input = input.TrimEnd('=').ToUpper();

            byte[] output = new byte[input.Length * 5 / 8];
            int buffer = 0;
            int bitsLeft = 0;
            int index = 0;

            foreach (char c in input)
            {
                int value = alphabet.IndexOf(c);
                if (value < 0) continue;

                buffer = (buffer << 5) | value;
                bitsLeft += 5;

                if (bitsLeft >= 8)
                {
                    output[index++] = (byte)(buffer >> (bitsLeft - 8));
                    bitsLeft -= 8;
                }
            }

            return output;
        }
    }
}
