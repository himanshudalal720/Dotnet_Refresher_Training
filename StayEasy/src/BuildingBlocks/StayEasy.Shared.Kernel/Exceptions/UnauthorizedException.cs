namespace StayEasy.Shared.Kernel.Exceptions;

public class UnauthorizedException : Exception
{
    public UnauthorizedException() : base("Unauthorized.")
    {
    }

    public UnauthorizedException(string message) : base(message)
    {
    }
}
