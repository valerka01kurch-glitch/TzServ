using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Serilog;

namespace Uranium.Util
{
    public static class Security
    {
        public static string EncodePassword(string psw, string key)
        {
            string p3 = "";
            if (psw == "" || key == "") return p3;

            string p1 = psw.Substring(0, 1) + key.Substring(0, 10) + psw.Substring(1) + key.Substring(10);
            p1 = p1.Replace(" ", "");
            string p2 = GetHash(p1);

            int[] a =
            {
                30, 26, 24, 39, 2, 15, 1, 4, 5, 18, 27, 38, 10, 19, 33, 17, 7, 36, 34, 31, 8, 14, 23, 21, 29, 3, 32,
                25, 37, 20, 28, 11, 22, 16, 35, 0, 6, 9, 13, 12
            };
            p3 = a.Aggregate(p3, (current, t) => current + p2[t]);

            return p3;
        }

        static string GetHash(string plaintext)
        {
            var sha = new SHA1Managed();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(plaintext));
            return BitConverter.ToString(hash).Replace("-", "").ToUpper();
        }

        /*
        public static string EncodePassword(string password, string key)
        {
            using (Process process = new Process
            {
                StartInfo =
                {
                    FileName = "php",
                    UseShellExecute = false,
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                }
            })
            {
                process.Start();

                var reader = process.StandardOutput;
                var writer = process.StandardInput;
                writer.WriteLine(File.ReadAllText(@"encryptor.php") +
                                 "<?php echo Encryptor::encrypt(\"" + password + "\", \"" + key + "\"); ?>");

                return reader.ReadToEnd();
            }
        }*/

        public static string MD5Hash(string input)
        {
            StringBuilder hash = new StringBuilder();
            MD5CryptoServiceProvider md5provider = new MD5CryptoServiceProvider();
            byte[] bytes = md5provider.ComputeHash(new UTF8Encoding().GetBytes(input));

            for (int i = 0; i < bytes.Length; i++)
            {
                hash.Append(bytes[i].ToString("x2"));
            }

            return hash.ToString();
        }
        public static string GenerateKey()
        {
            return "qweqweqweqweqweqweqweqweqweqweqweqwe";
        }
    }
}