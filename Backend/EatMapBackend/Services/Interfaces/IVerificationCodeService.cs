namespace EatMapBackend.Services.Interfaces
{
    public interface IVerificationCodeService
    {
        Task<string> GenerateAndSaveVerificationCode(string target, string type);
        Task<bool> ValidateVerificationCode(string target, string code, string type);
    }
}