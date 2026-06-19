using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Xml;
using UnityEngine;

// Token: 0x02000009 RID: 9
internal class QuickStack
{
	// Token: 0x06000025 RID: 37 RVA: 0x0000287C File Offset: 0x00000A7C
	public static void printExceptionInfo(Exception e)
	{
		Log.Warning("[QuickStack] " + e.Message);
		Log.Warning("[QuickStack] " + e.StackTrace);
	}

	// Token: 0x06000026 RID: 38 RVA: 0x000028A8 File Offset: 0x00000AA8
	public static bool IsContainerUnlocked(int _entityIdThatOpenedIt, TileEntity _tileEntity)
	{
		bool result;
		try
		{
			if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				result = false;
			}
			else if (_tileEntity == null)
			{
				result = false;
			}
			else
			{
				TileEntitySecureLootContainer tileEntitySecureLootContainer = _tileEntity as TileEntitySecureLootContainer;
				if (tileEntitySecureLootContainer != null && tileEntitySecureLootContainer.IsLocked())
				{
					if (!GameManager.IsDedicatedServer && _entityIdThatOpenedIt == GameManager.Instance.World.GetPrimaryPlayerId())
					{
						if (!tileEntitySecureLootContainer.IsUserAllowed(GameManager.Instance.persistentLocalPlayer.PrimaryId))
						{
							return false;
						}
					}
					else
					{
						ClientInfo clientInfo = SingletonMonoBehaviour<ConnectionManager>.Instance.Clients.ForEntityId(_entityIdThatOpenedIt);
						if (clientInfo == null || !tileEntitySecureLootContainer.IsUserAllowed(clientInfo.CrossplatformId))
						{
							return false;
						}
					}
				}
				else
				{
					TileEntityComposite tileEntityComposite = _tileEntity as TileEntityComposite;
					if (tileEntityComposite != null && tileEntityComposite.teData.GetFeatureIndex<TEFeatureLockable>() > 0)
					{
						TEFeatureLockable feature = tileEntityComposite.GetFeature<TEFeatureLockable>();
						TEFeatureStorage feature2 = tileEntityComposite.GetFeature<TEFeatureStorage>();
						if (!GameManager.IsDedicatedServer && _entityIdThatOpenedIt == GameManager.Instance.World.GetPrimaryPlayerId())
						{
							if (!feature.IsUserAllowed(GameManager.Instance.persistentLocalPlayer.PrimaryId))
							{
								return false;
							}
						}
						else
						{
							ClientInfo clientInfo2 = SingletonMonoBehaviour<ConnectionManager>.Instance.Clients.ForEntityId(_entityIdThatOpenedIt);
							if (clientInfo2 == null || !feature.IsUserAllowed(clientInfo2.CrossplatformId))
							{
								return false;
							}
						}
					}
				}
				if (GameManager.Instance.lockedTileEntities.ContainsKey(_tileEntity))
				{
					EntityAlive entityAlive = GameManager.Instance.World.GetEntity(GameManager.Instance.lockedTileEntities[_tileEntity]) as EntityAlive;
					if (entityAlive != null && !entityAlive.IsDead())
					{
						return false;
					}
				}
				result = true;
			}
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
			result = false;
		}
		return result;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x00002A50 File Offset: 0x00000C50
	public static bool IsValidLoot(TileEntityLootContainer _tileEntity)
	{
		bool result;
		try
		{
			result = (_tileEntity.GetTileEntityType() == 5 || _tileEntity.GetTileEntityType() == 10 || _tileEntity.GetTileEntityType() == 22);
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
			result = false;
		}
		return result;
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00002A9C File Offset: 0x00000C9C
	public static ValueTuple<ITileEntityLootable, TileEntity> GetInventoryFromBlockPosition(Vector3i position)
	{
		ValueTuple<ITileEntityLootable, TileEntity> result;
		try
		{
			TileEntityLootContainer tileEntityLootContainer = GameManager.Instance.World.GetTileEntity(0, position) as TileEntityLootContainer;
			if (tileEntityLootContainer != null)
			{
				if (QuickStack.IsValidLoot(tileEntityLootContainer) && !tileEntityLootContainer.IsUserAccessing())
				{
					result = new ValueTuple<ITileEntityLootable, TileEntity>(tileEntityLootContainer, tileEntityLootContainer);
				}
				else
				{
					result = new ValueTuple<ITileEntityLootable, TileEntity>(null, tileEntityLootContainer);
				}
			}
			else
			{
				TileEntityComposite tileEntityComposite = GameManager.Instance.World.GetTileEntity(0, position) as TileEntityComposite;
				if (tileEntityComposite == null)
				{
					result = new ValueTuple<ITileEntityLootable, TileEntity>(null, null);
				}
				else if (tileEntityComposite.teData.GetFeatureIndex<TEFeatureStorage>() == 0)
				{
					result = new ValueTuple<ITileEntityLootable, TileEntity>(null, tileEntityComposite);
				}
				else if (tileEntityComposite.IsUserAccessing())
				{
					result = new ValueTuple<ITileEntityLootable, TileEntity>(null, tileEntityComposite);
				}
				else
				{
					result = new ValueTuple<ITileEntityLootable, TileEntity>(tileEntityComposite.GetFeature<TEFeatureStorage>(), tileEntityComposite);
				}
			}
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
			result = new ValueTuple<ITileEntityLootable, TileEntity>(null, null);
		}
		return result;
	}

	// Token: 0x06000029 RID: 41 RVA: 0x00002B68 File Offset: 0x00000D68
	public static IEnumerable<ValueTuple<Vector3i, TileEntity>> FindNearbyLootContainers(Vector3i _center, int _playerEntityId)
	{
		int num;
		for (int i = -QuickStack.stashDistance.x; i <= QuickStack.stashDistance.x; i = num + 1)
		{
			for (int j = -QuickStack.stashDistance.y; j <= QuickStack.stashDistance.y; j = num + 1)
			{
				for (int k = -QuickStack.stashDistance.z; k <= QuickStack.stashDistance.z; k = num + 1)
				{
					Vector3i vector3i;
					vector3i..ctor(i, j, k);
					ValueTuple<ITileEntityLootable, TileEntity> inventoryFromBlockPosition = QuickStack.GetInventoryFromBlockPosition(_center + vector3i);
					if (inventoryFromBlockPosition.Item1 != null && QuickStack.IsContainerUnlocked(_playerEntityId, inventoryFromBlockPosition.Item2))
					{
						yield return new ValueTuple<Vector3i, TileEntity>(vector3i, inventoryFromBlockPosition.Item2);
					}
					num = k;
				}
				num = j;
			}
			num = i;
		}
		yield break;
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00002B80 File Offset: 0x00000D80
	internal static XUiM_LootContainer.EItemMoveKind GetMoveKind(QuickStackType _type = QuickStackType.Stack)
	{
		XUiM_LootContainer.EItemMoveKind result;
		try
		{
			float unscaledTime = Time.unscaledTime;
			float num = QuickStack.lastClickTimes[(int)_type];
			QuickStack.lastClickTimes[(int)_type] = unscaledTime;
			if (unscaledTime - num < 2f)
			{
				result = 2;
			}
			else
			{
				result = 1;
			}
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
			result = 1;
		}
		return result;
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00002BD4 File Offset: 0x00000DD4
	public static void MoveQuickStack()
	{
		try
		{
			if (QuickStack.backpackWindow.xui.lootContainer == null || QuickStack.backpackWindow.xui.lootContainer.EntityId != -1)
			{
				XUiM_LootContainer.EItemMoveKind moveKind = QuickStack.GetMoveKind(QuickStackType.Stack);
				EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
				for (int i = -QuickStack.stashDistance.x; i <= QuickStack.stashDistance.x; i++)
				{
					for (int j = -QuickStack.stashDistance.y; j <= QuickStack.stashDistance.y; j++)
					{
						for (int k = -QuickStack.stashDistance.z; k <= QuickStack.stashDistance.z; k++)
						{
							Vector3i position;
							position..ctor((int)primaryPlayer.position.x + i, (int)primaryPlayer.position.y + j, (int)primaryPlayer.position.z + k);
							ValueTuple<ITileEntityLootable, TileEntity> inventoryFromBlockPosition = QuickStack.GetInventoryFromBlockPosition(position);
							if (inventoryFromBlockPosition.Item1 != null)
							{
								XUiM_LootContainer.StashItems(QuickStack.backpackWindow, QuickStack.playerBackpack, inventoryFromBlockPosition.Item1, 0, QuickStack.playerControls.LockedSlots, moveKind, QuickStack.playerControls.MoveStartBottomRight);
								inventoryFromBlockPosition.Item2.SetModified();
							}
						}
					}
				}
			}
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x0600002C RID: 44 RVA: 0x00002D40 File Offset: 0x00000F40
	public static void ClientMoveQuickStack(Vector3i center, IEnumerable<Vector3i> _entityContainers)
	{
		try
		{
			if (QuickStack.backpackWindow.xui.lootContainer == null || QuickStack.backpackWindow.xui.lootContainer.EntityId != -1)
			{
				XUiM_LootContainer.EItemMoveKind moveKind = QuickStack.GetMoveKind(QuickStackType.Stack);
				if (_entityContainers != null)
				{
					foreach (Vector3i vector3i in _entityContainers)
					{
						ValueTuple<ITileEntityLootable, TileEntity> inventoryFromBlockPosition = QuickStack.GetInventoryFromBlockPosition(center + vector3i);
						if (inventoryFromBlockPosition.Item1 != null)
						{
							XUiM_LootContainer.StashItems(QuickStack.backpackWindow, QuickStack.playerBackpack, inventoryFromBlockPosition.Item1, 0, QuickStack.playerControls.LockedSlots, moveKind, QuickStack.playerControls.MoveStartBottomRight);
							inventoryFromBlockPosition.Item2.SetModified();
						}
					}
				}
			}
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00002E20 File Offset: 0x00001020
	public static void MoveQuickRestock()
	{
		try
		{
			if (QuickStack.backpackWindow.xui.lootContainer == null || QuickStack.backpackWindow.xui.lootContainer.EntityId != -1)
			{
				XUiM_LootContainer.EItemMoveKind moveKind = QuickStack.GetMoveKind(QuickStackType.Restock);
				EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
				LocalPlayerUI uiforPlayer = LocalPlayerUI.GetUIForPlayer(primaryPlayer);
				XUiC_LootWindowGroup xuiC_LootWindowGroup = (XUiC_LootWindowGroup)((XUiWindowGroup)uiforPlayer.windowManager.GetWindow("looting")).Controller;
				for (int i = -QuickStack.stashDistance.x; i <= QuickStack.stashDistance.x; i++)
				{
					for (int j = -QuickStack.stashDistance.y; j <= QuickStack.stashDistance.y; j++)
					{
						for (int k = -QuickStack.stashDistance.z; k <= QuickStack.stashDistance.z; k++)
						{
							Vector3i position;
							position..ctor((int)primaryPlayer.position.x + i, (int)primaryPlayer.position.y + j, (int)primaryPlayer.position.z + k);
							ValueTuple<ITileEntityLootable, TileEntity> inventoryFromBlockPosition = QuickStack.GetInventoryFromBlockPosition(position);
							if (inventoryFromBlockPosition.Item1 != null)
							{
								xuiC_LootWindowGroup.SetTileEntityChest("QUICKSTACK", inventoryFromBlockPosition.Item1);
								PackedBoolArray packedBoolArray = new PackedBoolArray(xuiC_LootWindowGroup.lootWindow.lootContainer.items.Length);
								XUiM_LootContainer.StashItems(QuickStack.backpackWindow, xuiC_LootWindowGroup.lootWindow.lootContainer, uiforPlayer.mXUi.PlayerInventory, 0, packedBoolArray, moveKind, QuickStack.playerControls.MoveStartBottomRight);
								inventoryFromBlockPosition.Item2.SetModified();
							}
						}
					}
				}
			}
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x0600002E RID: 46 RVA: 0x00002FE8 File Offset: 0x000011E8
	public static void ClientMoveQuickRestock(Vector3i center, IEnumerable<Vector3i> _entityContainers)
	{
		try
		{
			if (QuickStack.backpackWindow.xui.lootContainer == null || QuickStack.backpackWindow.xui.lootContainer.EntityId != -1)
			{
				XUiM_LootContainer.EItemMoveKind moveKind = QuickStack.GetMoveKind(QuickStackType.Restock);
				if (_entityContainers != null)
				{
					EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
					LocalPlayerUI uiforPlayer = LocalPlayerUI.GetUIForPlayer(primaryPlayer);
					XUiC_LootWindowGroup xuiC_LootWindowGroup = (XUiC_LootWindowGroup)((XUiWindowGroup)uiforPlayer.windowManager.GetWindow("looting")).Controller;
					foreach (Vector3i vector3i in _entityContainers)
					{
						ValueTuple<ITileEntityLootable, TileEntity> inventoryFromBlockPosition = QuickStack.GetInventoryFromBlockPosition(center + vector3i);
						if (inventoryFromBlockPosition.Item1 != null)
						{
							xuiC_LootWindowGroup.SetTileEntityChest("QUICKSTACK", inventoryFromBlockPosition.Item1);
							PackedBoolArray packedBoolArray = new PackedBoolArray(xuiC_LootWindowGroup.lootWindow.lootContainer.items.Length);
							XUiM_LootContainer.StashItems(QuickStack.backpackWindow, xuiC_LootWindowGroup.lootWindow.lootContainer, uiforPlayer.mXUi.PlayerInventory, 0, packedBoolArray, moveKind, QuickStack.playerControls.MoveStartBottomRight);
							inventoryFromBlockPosition.Item2.SetModified();
						}
					}
				}
			}
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00003158 File Offset: 0x00001358
	public static void QuickStackOnClick()
	{
		try
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsSinglePlayer)
			{
				QuickStack.MoveQuickStack();
			}
			else if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageFindOpenableContainers>().Setup(GameManager.Instance.World.GetPrimaryPlayerId(), QuickStackType.Stack), false);
			}
			else if (!GameManager.IsDedicatedServer)
			{
				EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
				Vector3i center;
				center..ctor(primaryPlayer.position);
				List<Vector3i> list = new List<Vector3i>(1024);
				foreach (ValueTuple<Vector3i, TileEntity> valueTuple in QuickStack.FindNearbyLootContainers(center, primaryPlayer.entityId))
				{
					list.Add(valueTuple.Item1);
				}
				QuickStack.ClientMoveQuickStack(center, list);
			}
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x06000030 RID: 48 RVA: 0x0000324C File Offset: 0x0000144C
	public static void QuickRestockOnClick()
	{
		try
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsSinglePlayer)
			{
				QuickStack.MoveQuickRestock();
			}
			else if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageFindOpenableContainers>().Setup(GameManager.Instance.World.GetPrimaryPlayerId(), QuickStackType.Restock), false);
			}
			else if (!GameManager.IsDedicatedServer)
			{
				EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
				Vector3i center;
				center..ctor(primaryPlayer.position);
				List<Vector3i> list = new List<Vector3i>(1024);
				foreach (ValueTuple<Vector3i, TileEntity> valueTuple in QuickStack.FindNearbyLootContainers(center, primaryPlayer.entityId))
				{
					list.Add(valueTuple.Item1);
				}
				QuickStack.ClientMoveQuickRestock(center, list);
			}
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00003340 File Offset: 0x00001540
	public static void UpdateUI()
	{
		try
		{
			if (QuickStack.playerBackpack != null)
			{
				XUiController[] itemStackControllers = QuickStack.playerBackpack.GetItemStackControllers();
				XUiController[] array = itemStackControllers;
				for (int i = 0; i < array.Length; i++)
				{
					(array[i].GetChildById("iconSlotLock").ViewComponent as XUiV_Sprite).Color = QuickStack.lockIconColor;
				}
				QuickStack.playerControls.GetChildById("btnToggleLockMode").ViewComponent.IsVisible = QuickStack.lockModeIconVisible;
			}
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x06000032 RID: 50 RVA: 0x000033D0 File Offset: 0x000015D0
	public static void LoadConfig()
	{
		try
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			if (!File.Exists(QuickStack.configFilePath))
			{
				throw new Exception("Unable to find config at: " + QuickStack.configFilePath);
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(QuickStack.configFilePath);
			string[] array = xmlDocument.GetElementsByTagName("QuickLockButtons")[0].InnerText.Trim().Split(' ', StringSplitOptions.None);
			if (array.Length == 0)
			{
				throw new Exception("Must have at least one value for tag QuickLockButtons");
			}
			QuickStack.quickLockHotkeys = new KeyCode[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				QuickStack.quickLockHotkeys[i] = (KeyCode)int.Parse(array[i]);
			}
			string[] array2 = xmlDocument.GetElementsByTagName("QuickStackButtons")[0].InnerText.Trim().Split(' ', StringSplitOptions.None);
			if (array2.Length == 0)
			{
				throw new Exception("Must have at least one value for tag QuickStackButtons");
			}
			QuickStack.quickStackHotkeys = new KeyCode[array2.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				QuickStack.quickStackHotkeys[j] = (KeyCode)int.Parse(array2[j]);
			}
			string[] array3 = xmlDocument.GetElementsByTagName("QuickRestockButtons")[0].InnerText.Trim().Split(' ', StringSplitOptions.None);
			if (array3.Length == 0)
			{
				throw new Exception("Must have at least one value for tag QuickRestockButtons");
			}
			QuickStack.quickRestockHotkeys = new KeyCode[array3.Length];
			for (int k = 0; k < array3.Length; k++)
			{
				QuickStack.quickRestockHotkeys[k] = (KeyCode)int.Parse(array3[k]);
			}
			QuickStack.lockModeIconVisible = bool.Parse(xmlDocument.GetElementsByTagName("LockModeIconVisible")[0].InnerText);
			string[] array4 = xmlDocument.GetElementsByTagName("QuickStashDistance")[0].InnerText.Trim().Split(' ', StringSplitOptions.None);
			if (array4.Length != 3)
			{
				throw new Exception("Must have exactly three values for tag QuickStashDistance");
			}
			QuickStack.stashDistance.x = Math.Min(Math.Max(int.Parse(array4[0]), 0), 127);
			QuickStack.stashDistance.y = Math.Min(Math.Max(int.Parse(array4[1]), 0), 127);
			QuickStack.stashDistance.z = Math.Min(Math.Max(int.Parse(array4[2]), 0), 127);
			string[] array5 = xmlDocument.GetElementsByTagName("LockedSlotsIconColor")[0].InnerText.Trim().Split(' ', StringSplitOptions.None);
			if (array5.Length != 4)
			{
				throw new Exception("Must have exactly four values for tag LockedSlotsIconColor");
			}
			QuickStack.lockIconColor = new Color32(byte.Parse(array5[0]), byte.Parse(array5[1]), byte.Parse(array5[2]), byte.Parse(array5[3]));
			string[] array6 = xmlDocument.GetElementsByTagName("LockedSlotsBorderColor")[0].InnerText.Trim().Split(' ', StringSplitOptions.None);
			if (array6.Length != 4)
			{
				throw new Exception("Must have exactly four values for tag LockedSlotsBorderColor");
			}
			QuickStack.lockBorderColor = new Color32(byte.Parse(array6[0]), byte.Parse(array6[1]), byte.Parse(array6[2]), byte.Parse(array6[3]));
			QuickStack.UpdateUI();
			Log.Out(string.Format("[QuickStack] Loaded config in {0} ms", stopwatch.ElapsedMilliseconds));
		}
		catch (Exception e)
		{
			QuickStack.quickLockHotkeys = new KeyCode[1];
			QuickStack.quickLockHotkeys[0] = KeyCode.LeftAlt;
			QuickStack.quickStackHotkeys = new KeyCode[2];
			QuickStack.quickStackHotkeys[0] = KeyCode.LeftAlt;
			QuickStack.quickStackHotkeys[1] = KeyCode.X;
			QuickStack.quickRestockHotkeys = new KeyCode[2];
			QuickStack.quickRestockHotkeys[0] = KeyCode.LeftAlt;
			QuickStack.quickRestockHotkeys[1] = KeyCode.Z;
			QuickStack.lockModeIconVisible = true;
			QuickStack.stashDistance = new Vector3i(7, 7, 7);
			QuickStack.lockIconColor = new Color32(byte.MaxValue, 0, 0, byte.MaxValue);
			QuickStack.lockBorderColor = new Color32(128, 0, 0, 0);
			Log.Warning("[QuickStack] Failed to load or parse config");
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x0400000A RID: 10
	public static string configFilePath;

	// Token: 0x0400000B RID: 11
	public static float[] lastClickTimes = new float[2];

	// Token: 0x0400000C RID: 12
	public static bool lockModeIconVisible = true;

	// Token: 0x0400000D RID: 13
	public static Vector3i stashDistance = new Vector3i(7, 7, 7);

	// Token: 0x0400000E RID: 14
	public static XUiC_Backpack playerBackpack;

	// Token: 0x0400000F RID: 15
	public static XUiC_BackpackWindow backpackWindow;

	// Token: 0x04000010 RID: 16
	public static XUiC_ContainerStandardControls playerControls;

	// Token: 0x04000011 RID: 17
	public static KeyCode[] quickLockHotkeys;

	// Token: 0x04000012 RID: 18
	public static KeyCode[] quickStackHotkeys;

	// Token: 0x04000013 RID: 19
	public static KeyCode[] quickRestockHotkeys;

	// Token: 0x04000014 RID: 20
	public static Color32 lockIconColor = new Color32(byte.MaxValue, 0, 0, byte.MaxValue);

	// Token: 0x04000015 RID: 21
	public static Color32 lockBorderColor = new Color32(128, 0, 0, 0);
}
