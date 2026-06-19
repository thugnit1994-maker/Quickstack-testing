using System;
using Audio;
using HarmonyLib;

// Token: 0x02000007 RID: 7
internal class Patches
{
	// Token: 0x0200000B RID: 11
	[HarmonyPatch(typeof(XUiC_BackpackWindow), "Init")]
	private class QS_1
	{
		// Token: 0x06000037 RID: 55 RVA: 0x00003854 File Offset: 0x00001A54
		public static void Postfix(XUiC_BackpackWindow __instance)
		{
			try
			{
				QuickStack.backpackWindow = __instance;
				QuickStack.playerControls = __instance.GetChildByType<XUiC_ContainerStandardControls>();
				QuickStack.playerBackpack = __instance.backpackGrid;
				Utils.Fill<float>(QuickStack.lastClickTimes, 0f);
				XUiController[] itemStackControllers = QuickStack.playerBackpack.GetItemStackControllers();
				XUiController[] array = itemStackControllers;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].OnPress += delegate(XUiController _sender, int _mouseButton)
					{
						for (int j = 0; j < QuickStack.quickLockHotkeys.Length; j++)
						{
							if (!UICamera.GetKey.Invoke(QuickStack.quickLockHotkeys[j]))
							{
								return;
							}
						}
						XUiC_ItemStack xuiC_ItemStack = _sender as XUiC_ItemStack;
						xuiC_ItemStack.UserLockedSlot = !xuiC_ItemStack.UserLockedSlot;
						QuickStack.backpackWindow.UpdateLockedSlots(QuickStack.playerControls);
						xuiC_ItemStack.xui.PlayMenuClickSound();
					};
				}
				XUiController childById = QuickStack.playerControls.GetChildById("btnMoveQuickStack");
				if (childById != null)
				{
					childById.OnPress += delegate(XUiController _sender, int _args)
					{
						QuickStack.QuickStackOnClick();
					};
				}
				childById = QuickStack.playerControls.GetChildById("btnMoveQuickRestock");
				if (childById != null)
				{
					childById.OnPress += delegate(XUiController _sender, int _args)
					{
						QuickStack.QuickRestockOnClick();
					};
				}
			}
			catch (Exception e)
			{
				QuickStack.printExceptionInfo(e);
			}
		}
	}

	// Token: 0x0200000C RID: 12
	[HarmonyPatch(typeof(XUiC_BackpackWindow), "OnOpen")]
	private class QS_2
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00003964 File Offset: 0x00001B64
		public static void Postfix(XUiC_BackpackWindow __instance)
		{
			QuickStack.UpdateUI();
		}
	}

	// Token: 0x0200000D RID: 13
	[HarmonyPatch(typeof(XUiC_BackpackWindow), "GetBindingValueInternal")]
	private class QS_3
	{
		// Token: 0x0600003B RID: 59 RVA: 0x00003974 File Offset: 0x00001B74
		public static void Postfix(ref bool __result, XUiC_BackpackWindow __instance, ref string value, string bindingName)
		{
			try
			{
				if (!__result && bindingName != null && bindingName == "notlootingorvehiclestorage")
				{
					bool flag = __instance.xui.vehicle != null && __instance.xui.vehicle.GetVehicle().HasStorage();
					bool flag2 = __instance.xui.lootContainer != null && __instance.xui.lootContainer.EntityId == -1;
					bool flag3 = __instance.xui.lootContainer != null && GameManager.Instance.World.GetEntity(__instance.xui.lootContainer.EntityId) is EntityDrone;
					value = (!flag && !flag2 && !flag3).ToString();
					__result = true;
				}
			}
			catch (Exception e)
			{
				QuickStack.printExceptionInfo(e);
			}
		}
	}

	// Token: 0x0200000E RID: 14
	[HarmonyPatch(typeof(GameManager), "UpdateTick")]
	private class QS_4
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00003A68 File Offset: 0x00001C68
		public static void Postfix(EntityPlayerLocal __instance)
		{
			try
			{
				if (UICamera.GetKeyDown.Invoke(QuickStack.quickStackHotkeys[QuickStack.quickStackHotkeys.Length - 1]))
				{
					for (int i = 0; i < QuickStack.quickStackHotkeys.Length - 1; i++)
					{
						if (!UICamera.GetKey.Invoke(QuickStack.quickStackHotkeys[i]))
						{
							return;
						}
					}
					QuickStack.QuickStackOnClick();
					Manager.PlayButtonClick();
				}
				else if (UICamera.GetKeyDown.Invoke(QuickStack.quickRestockHotkeys[QuickStack.quickRestockHotkeys.Length - 1]))
				{
					for (int j = 0; j < QuickStack.quickRestockHotkeys.Length - 1; j++)
					{
						if (!UICamera.GetKey.Invoke(QuickStack.quickRestockHotkeys[j]))
						{
							return;
						}
					}
					QuickStack.QuickRestockOnClick();
					Manager.PlayButtonClick();
				}
			}
			catch (Exception e)
			{
				QuickStack.printExceptionInfo(e);
			}
		}
	}

	// Token: 0x0200000F RID: 15
	[HarmonyPatch(typeof(XUiC_ItemStack), "updateBorderColor")]
	private class QS_5
	{
		// Token: 0x0600003F RID: 63 RVA: 0x00003B38 File Offset: 0x00001D38
		[HarmonyPostfix]
		public static void Postfix(XUiC_ItemStack __instance)
		{
			try
			{
				if (__instance.UserLockedSlot && QuickStack.lockBorderColor.a > 0)
				{
					__instance.selectionBorderColor = QuickStack.lockBorderColor;
				}
			}
			catch (Exception e)
			{
				QuickStack.printExceptionInfo(e);
			}
		}
	}
}
