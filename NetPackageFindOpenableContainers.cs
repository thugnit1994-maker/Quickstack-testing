using System;
using System.Collections.Generic;

// Token: 0x02000004 RID: 4
internal class NetPackageFindOpenableContainers : NetPackage
{
	// Token: 0x17000002 RID: 2
	// (get) Token: 0x0600000C RID: 12 RVA: 0x00002250 File Offset: 0x00000450
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x0600000D RID: 13 RVA: 0x00002253 File Offset: 0x00000453
	public override bool AllowedBeforeAuth
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00002258 File Offset: 0x00000458
	public NetPackageFindOpenableContainers Setup(int _playerEntityId, QuickStackType _type)
	{
		NetPackageFindOpenableContainers result;
		try
		{
			this.playerEntityId = _playerEntityId;
			this.type = _type;
			result = this;
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
			result = null;
		}
		return result;
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00002294 File Offset: 0x00000494
	public override int GetLength()
	{
		return 5;
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00002298 File Offset: 0x00000498
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		try
		{
			if (_world != null)
			{
				if (this.type < QuickStackType.Count && this.type >= QuickStackType.Stack)
				{
					EntityPlayer entityPlayer;
					if (_world.Players.dict.TryGetValue(this.playerEntityId, out entityPlayer) && !(entityPlayer == null))
					{
						ClientInfo clientInfo = SingletonMonoBehaviour<ConnectionManager>.Instance.Clients.ForEntityId(this.playerEntityId);
						if (clientInfo != null)
						{
							List<Vector3i> list = new List<Vector3i>(256);
							Vector3i center;
							center..ctor(entityPlayer.position);
							foreach (ValueTuple<Vector3i, TileEntity> valueTuple in QuickStack.FindNearbyLootContainers(center, this.playerEntityId))
							{
								if (valueTuple.Item2 != null)
								{
									list.Add(valueTuple.Item1);
									GameManager.Instance.lockedTileEntities.Add(valueTuple.Item2, this.playerEntityId);
								}
							}
							if (list.Count > 0)
							{
								clientInfo.SendPackage(NetPackageManager.GetPackage<NetPackageDoQuickStack>().Setup(center, list, this.type));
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

	// Token: 0x06000011 RID: 17 RVA: 0x000023EC File Offset: 0x000005EC
	public override void read(PooledBinaryReader _reader)
	{
		try
		{
			_reader.ReadInt32();
			this.playerEntityId = base.Sender.entityId;
			this.type = (QuickStackType)_reader.ReadByte();
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00002438 File Offset: 0x00000638
	public override void write(PooledBinaryWriter _writer)
	{
		try
		{
			base.write(_writer);
			_writer.Write(this.playerEntityId);
			_writer.Write((byte)this.type);
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x04000002 RID: 2
	protected int playerEntityId;

	// Token: 0x04000003 RID: 3
	protected QuickStackType type;
}
