using System;
using System.Collections.Generic;
using System.Linq;

namespace KuguDaoKe.KuguDaoKeCode.Mechanics;

/// <summary>
/// 枯骨镖客的弹仓队列规则。队首为 1 号位，也是下一颗被击发或退膛的子弹。
/// </summary>
public sealed class AmmoMagazine
{
    public const int DefaultCapacity = 6;

    private readonly List<AmmoType> _slots = [];

    public event Action? Changed;

    public int Capacity { get; private set; }
    public int Count => _slots.Count;
    public int TotalFiredThisCombat { get; private set; }
    public bool IsEmpty => _slots.Count == 0;
    public bool IsFull => _slots.Count >= Capacity;
    public IReadOnlyList<AmmoType> Slots => _slots.AsReadOnly();
    public IReadOnlyList<int> LastFiredBulletNumbers { get; private set; } = Array.Empty<int>();
    public bool MetalBecomesMagic { get; }

    public AmmoMagazine(int capacity = DefaultCapacity, bool metalBecomesMagic = false)
    {
        if (capacity < 1)
            throw new ArgumentOutOfRangeException(nameof(capacity));

        Capacity = capacity;
        MetalBecomesMagic = metalBecomesMagic;
    }

    /// <summary>
    /// 装入一颗弹药。魔弹射手会将所有新装填的金属弹转化为魔弹。
    /// 弹仓已满时，最早装入的弹药先退膛。
    /// </summary>
    public AmmoType? Load(AmmoType ammo)
    {
        if (MetalBecomesMagic && ammo == AmmoType.Metal)
            ammo = AmmoType.Magic;

        AmmoType? ejected = null;
        if (IsFull)
        {
            ejected = _slots[0];
            _slots.RemoveAt(0);
        }

        _slots.Add(ammo);
        Changed?.Invoke();
        return ejected;
    }

    /// <summary>
    /// 按击发顺序消耗弹药，并记录每颗子弹在本场战斗中的击发序号。
    /// </summary>
    public IReadOnlyList<AmmoType> Fire(int requestedCount)
    {
        if (requestedCount < 0)
            throw new ArgumentOutOfRangeException(nameof(requestedCount));

        int count = Math.Min(requestedCount, _slots.Count);
        if (count == 0)
        {
            LastFiredBulletNumbers = Array.Empty<int>();
            return Array.Empty<AmmoType>();
        }

        int firstBulletNumber = TotalFiredThisCombat + 1;
        var fired = _slots.Take(count).ToArray();
        LastFiredBulletNumbers = Enumerable.Range(firstBulletNumber, count).ToArray();
        _slots.RemoveRange(0, count);
        TotalFiredThisCombat += count;
        Changed?.Invoke();
        return fired;
    }

    public IReadOnlyList<AmmoType> Eject(int requestedCount)
    {
        if (requestedCount < 0)
            throw new ArgumentOutOfRangeException(nameof(requestedCount));

        int count = Math.Min(requestedCount, _slots.Count);
        if (count == 0)
            return Array.Empty<AmmoType>();

        var ejected = _slots.Take(count).ToArray();
        _slots.RemoveRange(0, count);
        Changed?.Invoke();
        return ejected;
    }

    public bool MoveToFront(int index)
    {
        if (index < 0 || index >= _slots.Count)
            return false;
        if (index == 0)
            return true;

        AmmoType ammo = _slots[index];
        _slots.RemoveAt(index);
        _slots.Insert(0, ammo);
        Changed?.Invoke();
        return true;
    }

    public bool ReplaceAt(int index, AmmoType replacement)
    {
        if (index < 0 || index >= _slots.Count)
            return false;

        if (MetalBecomesMagic && replacement == AmmoType.Metal)
            replacement = AmmoType.Magic;

        _slots[index] = replacement;
        Changed?.Invoke();
        return true;
    }

    public void IncreaseCapacity(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        Capacity = checked(Capacity + amount);
        Changed?.Invoke();
    }

    public void Clear()
    {
        _slots.Clear();
        Changed?.Invoke();
    }
}

public enum AmmoType
{
    Metal = 0,
    Fire = 1,
    Ice = 2,
    Piercing = 3,
    Shotgun = 4,
    Magic = 5
}
