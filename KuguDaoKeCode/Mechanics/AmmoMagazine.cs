using System;
using System.Collections.Generic;
using System.Linq;

namespace KuguDaoKe.KuguDaoKeCode.Mechanics;

/// <summary>
/// 枯骨镖客的弹仓队列规则。队首为 1 号位，也是下一颗被击发或退膛的子弹。
/// 此类只负责弹仓数据规则，不直接调用游戏战斗 API。
/// </summary>
public sealed class AmmoMagazine
{
    public const int DefaultCapacity = 6;

    private readonly List<AmmoType> _slots = [];

    public event Action? Changed;

    public int Capacity { get; private set; }
    public int Count => _slots.Count;
    public int TotalFiredThisCombat { get; private set; }
    public int LoadedThisTurn { get; private set; }
    public int FiredThisTurn { get; private set; }
    public bool IsEmpty => _slots.Count == 0;
    public bool IsFull => _slots.Count >= Capacity;
    public IReadOnlyList<AmmoType> Slots => _slots.AsReadOnly();

    public AmmoMagazine(int capacity = DefaultCapacity)
    {
        if (capacity < 1)
            throw new ArgumentOutOfRangeException(nameof(capacity));

        Capacity = capacity;
    }

    /// <summary>
    /// 装入一颗弹药。弹仓已满时，最早装入的弹药先退膛，新弹药进入队尾。
    /// 返回被退膛的弹药；未发生退膛时返回 null。
    /// </summary>
    public AmmoType? Load(AmmoType ammo)
    {
        AmmoType? ejected = null;

        if (IsFull)
        {
            ejected = _slots[0];
            _slots.RemoveAt(0);
        }

        _slots.Add(ammo);
        LoadedThisTurn++;
        Changed?.Invoke();
        return ejected;
    }

    /// <summary>
    /// 按击发顺序消耗弹药。弹药不足时只返回实际消耗的部分。
    /// </summary>
    public IReadOnlyList<AmmoType> Fire(int requestedCount)
    {
        if (requestedCount < 0)
            throw new ArgumentOutOfRangeException(nameof(requestedCount));

        int count = Math.Min(requestedCount, _slots.Count);
        if (count == 0)
            return Array.Empty<AmmoType>();

        var fired = _slots.Take(count).ToArray();
        _slots.RemoveRange(0, count);
        TotalFiredThisCombat += count;
        FiredThisTurn += count;
        Changed?.Invoke();
        return fired;
    }

    /// <summary>
    /// 手动退膛，始终从最早装入的弹药开始。返回实际退膛的弹药。
    /// </summary>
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

    /// <summary>
    /// 将指定位置的弹药移动到队首。索引从 0 开始，对应游戏中的 1 号位。
    /// </summary>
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

    /// <summary>
    /// 替换指定位置的弹药。用于「稍作变化」等弹药转换效果。
    /// </summary>
    public bool ReplaceAt(int index, AmmoType replacement)
    {
        if (index < 0 || index >= _slots.Count)
            return false;

        _slots[index] = replacement;
        Changed?.Invoke();
        return true;
    }

    /// <summary>
    /// 扩充弹仓容量，不会改变现有弹药顺序。
    /// </summary>
    public void IncreaseCapacity(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        Capacity = checked(Capacity + amount);
        Changed?.Invoke();
    }

    public void ResetTurnCounters()
    {
        LoadedThisTurn = 0;
        FiredThisTurn = 0;
    }

    /// <summary>
    /// 重置一场战斗的数据，但保留弹仓对象本身及其 Changed 订阅者。
    /// 这样 HUD 不会在战斗初始化时继续监听旧弹仓。
    /// </summary>
    public void ResetCombat()
    {
        _slots.Clear();
        Capacity = DefaultCapacity;
        TotalFiredThisCombat = 0;
        LoadedThisTurn = 0;
        FiredThisTurn = 0;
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
