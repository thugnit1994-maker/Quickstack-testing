using System;
using System.Collections.Generic;

// Token: 0x02000005 RID: 5
public abstract class NetPackageInvManageAction : NetPackage
{
	// Token: 0x17000004 RID: 4
	// (get) Token: 0x06000014 RID: 20 RVA: 0x00002488 File Offset: 0x00000688
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x06000015 RID: 21 RVA: 0x0000248B File Offset: 0x0000068B
	public override bool AllowedBeforeAuth
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000016 RID: 22
	public abstract override void ProcessPackage(World _world, GameManager _callbacks);

	// Token: 0x06000017 RID: 23 RVA: 0x00002490 File Offset: 0x00000690
	protected NetPackageInvManageAction Setup(Vector3i _center, List<Vector3i> _containerEntities)
	{
		NetPackageInvManageAction result;
		try
		{
			this.center = _center;
			this.containerEntities = _containerEntities;
			result = this;
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
			result = null;
		}
		return result;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x000024CC File Offset: 0x000006CC
	protected static void WriteOptimized(PooledBinaryWriter _writer, Vector3i ivec3)
	{
		try
		{
			_writer.Write((sbyte)ivec3.x);
			_writer.Write((sbyte)ivec3.y);
			_writer.Write((sbyte)ivec3.z);
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x06000019 RID: 25 RVA: 0x0000251C File Offset: 0x0000071C
	protected static void ReadOptimized(PooledBinaryReader _reader, out Vector3i ivec3)
	{
		try
		{
			Vector3i vector3i = default(Vector3i);
			vector3i.x = (int)_reader.ReadSByte();
			vector3i.y = (int)_reader.ReadSByte();
			vector3i.z = (int)_reader.ReadSByte();
			ivec3 = vector3i;
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
			ivec3 = new Vector3i(0, 0, 0);
		}
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00002588 File Offset: 0x00000788
	protected static void Write(PooledBinaryWriter _writer, Vector3i ivec3)
	{
		try
		{
			_writer.Write(ivec3.x);
			_writer.Write(ivec3.y);
			_writer.Write(ivec3.z);
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x0600001B RID: 27 RVA: 0x000025D4 File Offset: 0x000007D4
	protected static void Read(PooledBinaryReader _reader, out Vector3i ivec3)
	{
		try
		{
			Vector3i vector3i = default(Vector3i);
			vector3i.x = _reader.ReadInt32();
			vector3i.y = _reader.ReadInt32();
			vector3i.z = _reader.ReadInt32();
			ivec3 = vector3i;
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
			ivec3 = new Vector3i(0, 0, 0);
		}
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00002640 File Offset: 0x00000840
	public override int GetLength()
	{
		int result;
		try
		{
			result = 14 + 3 * this.containerEntities.Count;
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
			result = 0;
		}
		return result;
	}

	// Token: 0x0600001D RID: 29 RVA: 0x0000267C File Offset: 0x0000087C
	public override void read(PooledBinaryReader _reader)
	{
		try
		{
			NetPackageInvManageAction.Read(_reader, out this.center);
			int num = (int)_reader.ReadInt16();
			this.containerEntities = new List<Vector3i>(num);
			for (int i = 0; i < num; i++)
			{
				Vector3i item;
				NetPackageInvManageAction.ReadOptimized(_reader, out item);
				this.containerEntities.Add(item);
			}
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x0600001E RID: 30 RVA: 0x000026E4 File Offset: 0x000008E4
	public override void write(PooledBinaryWriter _writer)
	{
		try
		{
			base.write(_writer);
			NetPackageInvManageAction.Write(_writer, this.center);
			if (this.containerEntities == null)
			{
				_writer.Write(0);
			}
			else
			{
				_writer.Write((ushort)this.containerEntities.Count);
				foreach (Vector3i ivec in this.containerEntities)
				{
					NetPackageInvManageAction.WriteOptimized(_writer, ivec);
				}
			}
		}
		catch (Exception e)
		{
			QuickStack.printExceptionInfo(e);
		}
	}

	// Token: 0x04000004 RID: 4
	protected Vector3i center;

	// Token: 0x04000005 RID: 5
	protected List<Vector3i> containerEntities = new List<Vector3i>();
}
