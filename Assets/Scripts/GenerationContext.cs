using System;
using System.Diagnostics;
using UnityEngine;

public class GenerationContext
{
    public Stopwatch stopwatch = new Stopwatch();
    public TimeSpan timeBudget;

    public bool CanContinue()
    {
        return stopwatch.Elapsed < timeBudget;
    }
}
