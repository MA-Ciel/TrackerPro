using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;

namespace TrackerPro.Unity;

public class WaitForResult : CustomYieldInstruction
{
	protected object tmpResult;

	protected bool isDone;

	private readonly MonoBehaviour _runner;

	private readonly IEnumerator _inner;

	private readonly Coroutine _coroutine;

	public object result { get; private set; }

	public bool isError { get; private set; }

	public Exception error { get; private set; }

	public override bool keepWaiting
	{
		get
		{
			if (!isDone)
			{
				return !isError;
			}
			return false;
		}
	}

	public WaitForResult(MonoBehaviour runner, IEnumerator inner, long timeoutMillisec = long.MaxValue)
	{
		_runner = runner;
		_inner = inner;
		_coroutine = runner.StartCoroutine(Run(timeoutMillisec));
	}

	private IEnumerator Run(long timeoutMillisec)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (true)
		{
			try
			{
				if (stopwatch.ElapsedMilliseconds > timeoutMillisec)
				{
					_runner.StopCoroutine(_coroutine);
					throw new TimeoutException($"{stopwatch.ElapsedMilliseconds}ms has passed");
				}
				if (!_inner.MoveNext())
				{
					break;
				}
				tmpResult = _inner.Current;
				goto IL_00b1;
			}
			catch (Exception ex)
			{
				isError = true;
				error = ex;
				yield break;
			}
			IL_00b1:
			yield return tmpResult;
		}
		Done(tmpResult);
	}

	protected virtual void Done(object result)
	{
		this.result = result;
		isDone = true;
	}
}
public class WaitForResult<T> : WaitForResult
{
	public new T result { get; private set; }

	public WaitForResult(MonoBehaviour runner, IEnumerator inner, long timeoutMillisec = long.MaxValue)
		: base(runner, inner, timeoutMillisec)
	{
	}

	protected override void Done(object result)
	{
		this.result = (T)result;
		isDone = true;
	}
}
