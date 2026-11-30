namespace InlineMethod.Tests.AssemblyToProcess;

class FoldAfterStoreRemoval
{
    [Inline]
    private static bool First(bool first, bool unused) => first;

    [Inline]
    private static int Select(int mode, int value)
    {
        // Store the second comparison while the first comparison is still on the stack.
        bool second;
        if (First(mode == 2, second = mode == 3))
        {
            return value + 2;
        }

        return second ? value + 1 : value;
    }

    public static int Caller(int value) => Select(0, value);

    public static int Inlined(int value) => value;
}
