using System;
using System.Collections.Generic;
using System.Text;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace PlantCareReminder.ViewModels;

public partial class MainViewModel : ObservableObject
{
    // TwoWay Binding
    [ObservableProperty] private string plantName;
    [ObservableProperty] private bool needsWater;
    [ObservableProperty] private bool needsFertilizer;

    // ObservableCollection Binding
    public ObservableCollection<PlantViewModel> Plants { get; } = new();

    // OneWay Binding
    public int TotalPlants => Plants.Count;

    public int PlantsNeedingCare =>
        Plants.Count(p => p.NeedsWater || p.NeedsFertilizer);

    // Command Binding
    [RelayCommand]
    void AddPlant()
    {
        if (string.IsNullOrWhiteSpace(PlantName))
            return;

        Plants.Add(new PlantViewModel
        {
            Name = PlantName,
            NeedsWater = NeedsWater,
            NeedsFertilizer = NeedsFertilizer
        });

        PlantName = string.Empty;
        NeedsWater = false;
        NeedsFertilizer = false;

        OnPropertyChanged(nameof(TotalPlants));
        OnPropertyChanged(nameof(PlantsNeedingCare));
    }
}
