using Serialize.Linq.Interfaces;

namespace Serialize.Linq.Factories
{
    public class FactorySettings : IMemberAccessibilitySettings
    {
        public bool UseRelaxedTypeNames { get; set; } = true;

        public bool AllowPrivateFieldAccess { get; set; }

        public bool AllowPrivatePropertyAccess { get; set; }

        public bool AllowPrivateMethodAccess { get; set; }

        public bool AllowPrivateConstructorAccess { get; set; }
    }
}
