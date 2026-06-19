using System;
using System.Collections.Generic;

// Token: 0x02000006 RID: 6
internal class NetPackageUnlockContainers : NetPackageInvManageAction
{
	// Token: 0x17000006 RID: 6
	// (get) Token: 0x06000020 RID: 32 RVA: 0x00002797 File Offset: 0x00000997
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x06000021 RID: 33 RVA: 0x0000279C File Offset: 0x0000099C
	public new NetPackageUnlockContainers Setup(Vector3i _center, List<Vector3i> _containerEntities)
	{
		NetPackageUnlockContainers result;
		try
		{
			base.Setup(_center, _containerEntities);
			result = this;
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
			result = null;
		}
		return result;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x000027D4 File Offset: 0x000009D4
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		try
		{
			if (this.containerEntities != null && _world != null)
			{
				foreach (Vector3i vector3i in this.containerEntities)
				{
					TileEntity tileEntity = _world.GetTileEntity(0, this.center + vector3i);
					if (tileEntity != null)
					{
						GameManager.Instance.lockedTileEntities.Remove(tileEntity);
					}
				}
			}
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}
}
