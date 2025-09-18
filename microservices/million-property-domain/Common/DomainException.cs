// Common/DomainException.cs
namespace million_property_domain.Common;

public sealed class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
