#if SPT50
using Il2CppInterop.Runtime.InteropTypes;

#endif
namespace LowAmmoCue;

internal static class GameObjects
{
    internal static bool Same(object a, object b)
#if SPT50
        => a as Il2CppObjectBase == b as Il2CppObjectBase;
#else
        => ReferenceEquals(a, b);
#endif
}
