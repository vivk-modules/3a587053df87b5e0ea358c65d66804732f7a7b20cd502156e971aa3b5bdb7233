namespace Shared.DI
{
    public interface IRegistrationBuilder
    {
        IRegistrationBuilder WithArguments(params object[] args);
    }
}
