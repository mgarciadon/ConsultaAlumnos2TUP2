using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace Infrastructure.SecurityUtils
{

    public static class PasswordHasher
    {
        private const int SaltSize = 16; // 128 bits
        private const int KeySize = 32; // 256 bits
        private const int Iterations = 100_000; // ajustar según hardware


        // Hashea la contraseña y devuelve el string almacenable: "iterations.salt.hash"
        public static string Hash(string password)
        {
            if (password == null) throw new ArgumentNullException(nameof(password));


            // 1) generar salt seguro
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);


            // 2) derivar la clave (PBKDF2)
            using var pbkdf2 = new Rfc2898DeriveBytes(
                password: password,
                salt: salt,
                iterations: Iterations,
                HashAlgorithmName.SHA256
            );


            byte[] key = pbkdf2.GetBytes(KeySize);


            // 3) devolver en formato seguro y legible
            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
        }


        // Verifica la contraseña frente al hash almacenado
        public static bool Verify(string password, string storedHash)
        {
            if (password == null || storedHash == null) throw new ArgumentNullException(nameof(password));

            var parts = storedHash.Split('.', 3);
            if (parts.Length != 3)
                throw new FormatException("Formato de hash inválido");


            int iterations = int.Parse(parts[0]);
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] key = Convert.FromBase64String(parts[2]);


            using var pbkdf2 = new Rfc2898DeriveBytes(
                password: password,
                salt: salt,
                iterations: iterations,
                HashAlgorithmName.SHA256
            );


            byte[] keyToCheck = pbkdf2.GetBytes(key.Length);


            // Comparación en tiempo fijo para evitar ataques por timing
            return CryptographicOperations.FixedTimeEquals(key, keyToCheck);
        }
    }
}
