using System.Security.Cryptography;
using System.Text;
namespace ConfidentVoteAPI.Hashing
{
    public interface IHMACHasingHangler
    {
        public string MakeHash(string Id, string base64SecretKey);
    }
    public class HMACHasingHangler: IHMACHasingHangler
    {
        public string MakeHash(string Id, string base64SecretKey)
        {
            byte[] keyBytes = Convert.FromBase64String(base64SecretKey);
            // Normalize input
            // maybe for future use in user Raw data in real election where user must enter card ID
            byte[] inputBytes = Encoding.UTF8.GetBytes(Id.Trim().ToUpperInvariant());
            byte[] hashBytes = HMACSHA256.HashData(keyBytes, inputBytes);
            return Convert.ToBase64String(hashBytes);
        }
    }
}
