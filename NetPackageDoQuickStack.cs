using System;
using System.Collections.Generic;

// Token: 0x02000003 RID: 3
internal class NetPackageDoQuickStack : NetPackageInvManageAction
{
	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000005 RID: 5 RVA: 0x000020BF File Offset: 0x000002BF
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return 2;
		}
	}

	// Token: 0x06000006 RID: 6 RVA: 0x000020C4 File Offset: 0x000002C4
	public NetPackageDoQuickStack Setup(Vector3i _center, List<Vector3i> _containerEntities, QuickStackType _type)
	{
		NetPackageDoQuickStack result;
		try
		{
			base.Setup(_center, _containerEntities);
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

	// Token: 0x06000007 RID: 7 RVA: 0x00002104 File Offset: 0x00000304
	public override int GetLength()
	{
		int result;
		try
		{
			result = base.GetLength() + 1;
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
			result = 0;
		}
		return result;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00002138 File Offset: 0x00000338
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		try
		{
			if (this.containerEntities != null && _world != null && this.containerEntities.Count != 0)
			{
				QuickStackType quickStackType = this.type;
				if (quickStackType != QuickStackType.Stack)
				{
					if (quickStackType == QuickStackType.Restock)
					{
						QuickStack.ClientMoveQuickRestock(this.center, this.containerEntities);
					}
				}
				else
				{
					QuickStack.ClientMoveQuickStack(this.center, this.containerEntities);
				}
				SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageUnlockContainers>().Setup(this.center, this.containerEntities), false);
			}
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x06000009 RID: 9 RVA: 0x000021D0 File Offset: 0x000003D0
	public override void read(PooledBinaryReader _reader)
	{
		try
		{
			base.read(_reader);
			this.type = (QuickStackType)_reader.ReadByte();
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x0600000A RID: 10 RVA: 0x0000220C File Offset: 0x0000040C
	public override void write(PooledBinaryWriter _writer)
	{
		try
		{
			base.write(_writer);
			_writer.Write((byte)this.type);
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x04000001 RID: 1
	protected QuickStackType type;
}
