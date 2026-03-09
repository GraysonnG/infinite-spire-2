using MegaCrit.Sts2.Core.ValueProps;

namespace InfiniteSpire.utils;

internal static class ValuePropExtensions
{
    public static bool IsPoweredAttack(this ValueProp props)
    {
        if (props.HasFlag(ValueProp.Move))
        {
            return !props.HasFlag(ValueProp.Unpowered);
        }
        return false;
    }
}