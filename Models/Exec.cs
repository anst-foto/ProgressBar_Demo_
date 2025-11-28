using System;
using System.Threading;
using System.Threading.Tasks;

namespace ProgressBar_Demo.Models;

public static class Exec
{
    public static async Task StartAsync(int begin, int end, IProgress<int> progress)
    {
        for (int i = begin; i <= end; i++)
        {
            progress.Report(i);
            
            await Task.Delay(1000);
        }
    }
}