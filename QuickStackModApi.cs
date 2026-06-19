using System;
using System.Reflection;
using HarmonyLib;

// Token: 0x0200000A RID: 10
public class QuickStackModApi : IModApi
{
	// Token: 0x06000035 RID: 53 RVA: 0x00003808 File Offset: 0x00001A08
	public void InitMod(Mod modInstance)
	{
		QuickStack.configFilePath = modInstance.Path + "/QuickStackConfig.xml";
		QuickStack.LoadConfig();
		Harmony harmony = new Harmony(base.GetType().ToString());
		harmony.PatchAll(Assembly.GetExecutingAssembly());
	}
}
