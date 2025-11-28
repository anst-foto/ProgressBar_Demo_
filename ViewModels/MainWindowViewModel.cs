using System;
using System.Threading.Tasks;
using System.Windows.Input;
using ProgressBar_Demo.Models;

namespace ProgressBar_Demo.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private int _max;
    public int Max
    {
        get => _max;
        set => SetProperty(ref _max, value);
    }
    
    private int _min;
    public int Min
    {
        get => _min;
        set => SetProperty(ref _min, value);
    }
    
    private int _value;
    public int Value
    {
        get => _value;
        set => SetProperty(ref _value, value);
    }
    
    public ICommand StartCommand { get; }

    public MainWindowViewModel()
    {
        StartCommand = new RelayCommand(
            execute: async void (_) =>
            {
                try
                {
                    await Proc();
                }
                catch (Exception e)
                {
                    throw; // TODO handle exception
                }
            },
            canExecute: _ => Max > Min);
    }

    private async Task Proc()
    {
        var progress = new Progress<int>();
        progress.ProgressChanged += (_, x) =>
        {
            Value = x;
        };
        await Exec.StartAsync(Min, Max, progress);
    }
}