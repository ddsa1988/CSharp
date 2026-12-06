using StaticDataAndMembers.Examples.Models;

namespace StaticDataAndMembers.Examples;

internal static class FunWithStaticData {
    public static void Run() {
        var s1 = new SavingAccount(50);
        Console.WriteLine(s1.ToString());

        var s2 = new SavingAccount(100);
        Console.WriteLine(s2.ToString());
    }
}