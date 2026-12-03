using System;
using Core;
using static Core.CoreObject;

//SetupConsoleEncoding();

DebugOutput = true;

Log("Hello! ハロー© ⁅EMOJI⁆◉▶▸⸝↪️ ↩️ ℴ𝓬➺➢ᰔヾ➠✅🈂️❓❗＼／：＊“≪≫￤；‘｀＃％＄＆＾～￤﴾﴿⁅⁆【】≪≫＋ー＊＝⚽ 𝑪𝒉𝒆𝒄𝒌 🌐🪩");

Debug(new { args });
//var answer = CoreObject.Add2(11, 22);
var answer = 33;
Debug(new { answer });

var eo = CoreObject.FromJson("""{"A":0x11,"B":222}""");
Debug(new { eo });
