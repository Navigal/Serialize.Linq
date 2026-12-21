namespace Serialize.Linq.Interfaces
{
    public interface IMemberAccessibilitySettings
    {
        bool AllowPrivateFieldAccess { get; set; }

        bool AllowPrivatePropertyAccess { get; set; }

        bool AllowPrivateMethodAccess { get; set; }

        bool AllowPrivateConstructorAccess { get; set; }
    }
}
