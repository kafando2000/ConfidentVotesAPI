using System.Security.Cryptography;
using System.Text;
namespace ConfidentVoteAPI.CommonServices
{
    public interface IHMACHasingHandler
    {
        public string MakeHash(string userInput, string base64SecretKey);
    }
    public class HMACHasingHandler: IHMACHasingHandler
    {
        public string MakeHash(string userInput, string base64SecretKey)
        {
            byte[] keyBytes = Convert.FromBase64String(base64SecretKey);
            // Normalize input
            // maybe for future use in user Raw data in real election where user must enter card ID
            byte[] inputBytes = Encoding.UTF8.GetBytes(userInput.Trim().ToUpperInvariant());
            byte[] hashBytes = HMACSHA256.HashData(keyBytes, inputBytes);
            return Convert.ToBase64String(hashBytes);
        }
    }
}
