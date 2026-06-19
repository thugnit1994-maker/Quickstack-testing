using System;
using System.Collections.Generic;

// Token: 0x02000002 RID: 2
public class ConsoleCmdReloadQuickStack : ConsoleCmdAbstract
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		try
		{
			if (_params.Count > 0)
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("[QuickStack] Ignoring extra parameters");
			}
			QuickStack.LoadConfig();
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x06000002 RID: 2 RVA: 0x00002098 File Offset: 0x00000298
	public override string[] getCommands()
	{
		return new string[]
		{
			"reloadquickstack",
			"reloadqs"
		};
	}

	// Token: 0x06000003 RID: 3 RVA: 0x000020B0 File Offset: 0x000002B0
	public override string getDescription()
	{
		return "Reloads QuickStack config";
	}
}
