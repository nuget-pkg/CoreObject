using System;
using TO = Global.EasyObject;
using CO = Core.CoreObject;
using static Core.CoreObject;
using System.Runtime.CompilerServices;
[TestClass]
public sealed class Test1
{
    private static string GeminiSuperFullName(object obj, [CallerMemberName] string methodName = "")
    {
        // 引数を省略しても、コンパイラが自動的に呼び出し元のメソッド名を入れます
        return $"#⁅✨{methodName}()✨⁆(CLASS:🌐⁅{obj.GetType().FullName}⁆🌐)";
    }
    [TestMethod]
    public void TestMethod1()
    {
        CO co = CO.FromJson("""{"A":0x11,"B":222}""");
        CO.Echo(co);
    }
}
