using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace TrackerPro.Unity;

public class GlobalInstanceTable<TKey, TValue> where TValue : class
{
	private readonly Dictionary<TKey, WeakReference<TValue>> _table;

	private readonly int _maxSize;

	public GlobalInstanceTable(int maxSize)
	{
		_table = new Dictionary<TKey, WeakReference<TValue>>();
		_maxSize = maxSize;
	}

	public void Add(TKey key, TValue value)
	{
		if (_table.Count >= _maxSize)
		{
			ClearUnusedKeys();
		}
		lock (((ICollection)_table).SyncRoot)
		{
			if (_table.Count >= _maxSize)
			{
				throw new InvalidOperationException("The table is full");
			}
			if (_table.ContainsKey(key))
			{
				if (_table[key].TryGetTarget(out var _))
				{
					throw new ArgumentException("An instance with the same key already exists");
				}
				_table[key].SetTarget(value);
			}
			else
			{
				_table[key] = new WeakReference<TValue>(value);
			}
		}
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		lock (((ICollection)_table).SyncRoot)
		{
			if (_table.ContainsKey(key))
			{
				return _table[key].TryGetTarget(out value);
			}
		}
		value = null;
		return false;
	}

	public void Clear()
	{
		lock (((ICollection)_table).SyncRoot)
		{
			_table.Clear();
		}
	}

	public bool ContainsKey(TKey key)
	{
		return _table.ContainsKey(key);
	}

	private void ClearUnusedKeys()
	{
		lock (((ICollection)_table).SyncRoot)
		{
			TValue target;
			TKey[] array = (from x in _table
				where !x.Value.TryGetTarget(out target)
				select x.Key).ToArray();
			foreach (TKey key in array)
			{
				_table.Remove(key);
			}
		}
	}
}
