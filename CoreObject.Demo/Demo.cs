using System;
using Core;
using static Core.CoreObject;

try
{
    //SetupConsoleEncoding();

    DebugOutput = true;

    Log("Hello! ハロー© ⁅EMOJI⁆◉▶▸⸝↪️ ↩️ ℴ𝓬➺➢ᰔヾ➠✅🈂️❓❗＼／：＊“≪≫￤；‘｀＃％＄＆＾～￤﴾﴿⁅⁆【】≪≫＋ー＊＝⚽ 𝑪𝒉𝒆𝒄𝒌 🌐🪩");

    Debug(new { args });
    //var answer = CoreObject.Add2(11, 22);
    var answer = 33;
    Debug(new { answer });

    var eo = CoreObject.FromJson("""{"A":111,"B":222}""");
    Debug(new { eo });

    var list = CoreObject.FromJsonList("""{"A":111,"B":222}{"A":333,"B":444}""");
    Debug(new { list });

    //Core.CoreObject.JsonParser = new Core.JsoncHandler(numberAsDecimal: true);

    var ph = FromUrl("https://jp.pornhub.com/webmasters/search");
    Debug(ph, "PornHub Search");
}
catch (Exception ex)
{
    Log(ex);
}
