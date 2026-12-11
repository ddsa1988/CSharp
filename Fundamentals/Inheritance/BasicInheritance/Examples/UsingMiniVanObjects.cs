using BasicInheritance.Examples.Models;

namespace BasicInheritance.Examples;

internal static class UsingMiniVanObjects {
    public static void Run() {
        var miniVan1 = new MiniVan() { Speed = 20 };
        Console.WriteLine(miniVan1);

        // var minVan2 = new MiniVan(120) { Speed = 80 };
        // Console.WriteLine(minVan2);
    }
}