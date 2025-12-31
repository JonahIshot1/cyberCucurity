using System;
using System;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks; // Needed for Task.Delay
using System.Threading.Tasks;

//(  ) /\   _(     
//    \ | (  \ ( \.(               )                      _____
//  \  \ \  `  `   ) \             (___ / _   \
// (_`    \+   .x( .\            \/   \____---------- -/ (o)   \_
//- .-               \+  ; (O                           \____
//                          )        \_____________  `              \  /
//(__                +- .( -'.- <. - _  VVVVVVV VV V\                 \/
//(_____            ._._: < _ - < -_(--_AAAAAAA__A_ /                  |
//  .    /./.+ -  . .- / +--- .     \______________//_              \_______
//  (__ ' /x  / x _/ (                                  \___'          \     /
// , x / ('  . / .  /                                      |           \   /
//    /  / _ / / +                                      /              \/
//   '  (__/                                             /                  
//--.            .--.
//            ((`\\."--``--".//`) )
//             '-.   __   __    .-'
//              /   / __\ / __\   \
//             |    \ 0 / \ 0 /    |
//             \     `/   \`     /
//              `-.  / -"""-\  .-`           ._-.
//                / '.___.'  \            //';\\
//                \     I /           //  ;//
//                 `; --'`'--;`            \\_;//
//'.___.'               //-`
//                  ___ | | ___."`-.
//               .-`  .---.  `-.       /     )
//              /   .'     '.   \     /      )
//             /  /||       ||\  \   /  /`""`
//            /  / ||       || \  \ /  /
//           /  /  ||       ||  \  /  /
//          / (___ || ___.-= --.   \   /
//         (-; '-'
//          `-----------.___~;
//                 ||       ||
//                 ||       ||
//                 ||       ||
//                 ||       ||
//                 ||       ||
//                 | '.     .' |
//                 ;  `'--`  (
//(`-.            /           \
// '-.`\         /  ,  .-'"`\  \
//    \ \       / / ^|  |     \  \
//     | |     / /  |  |      \  \
//     | |    / /   |  |       \  \
//     | |   | |    |  |       /  /
//      \ \  | |    |  |     /` /`
//       \ \ | |    |  |   /` /`
//       | | \ \    |  | /` /`
//       | |  \ \   |  /` /`
//       | |   | |  |/` /`
//       \ \   / / _ /` /|
//        \ `-` /`    ||
//         '--'`|     ||
//              |     \'--------.
//         jgs |  \ \ \     \ \ \
//               \__\_\_\----'-' - '
//         Pink Panther




namespace RSA_Testings
{
    internal class Program
    {
        static string[] makeKeys(RSA rsa)
        {
            string[] outP = new string[2];
            outP[0] = rsa.ToXmlString(includePrivateParameters: false);
            outP[1] = rsa.ToXmlString(includePrivateParameters: true);
            return outP;
        }
        static async Task Main()
        {
            Console.WriteLine("what do u want to encrypt");
            string inP = Console.ReadLine();
            byte[] inPBytes = Encoding.UTF8.GetBytes(inP);
            RSA rsa = RSA.Create(keySizeInBits:4096);

            string[] keys = makeKeys(rsa);

            rsa.Dispose();
            rsa = RSA.Create(keySizeInBits:4096);
            rsa.FromXmlString(keys[0]);

            byte[] cypherBytes = rsa.Encrypt(inPBytes, RSAEncryptionPadding.OaepSHA256);
            string cyphertext = Encoding.UTF8.GetString(cypherBytes);

            rsa.Dispose();
            rsa = RSA.Create(keySizeInBits: 4096);
            rsa.FromXmlString(keys[1]);

            byte[] backToPlainText = rsa.Decrypt(cypherBytes, RSAEncryptionPadding.OaepSHA256);
            string decrypted = Encoding.UTF8.GetString(backToPlainText);

            Console.ForegroundColor = ConsoleColor.Green;
            Random randy = new Random();

            for (long i = 0; i < 1000000; i++) // reduced for safety
            {
                

            }
        }
    }
}
