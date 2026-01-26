using System;
using System.Collections.Generic;
using System.Text;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace PlantCareReminder.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty] private string plantName;
    [ObservableProperty] private bool needsWater;
    [ObservableProperty] private bool needsFertilizer;

    public ObservableCollection<PlantViewModel> Plants { get; } = new();

    public int TotalPlants => Plants.Count;

    public int CaredPlants =>
        Plants.Count(p => p.IsFullyCared);

    public int PlantsNeedingCare =>
        Plants.Count(p => !p.IsFullyCared);

    [RelayCommand]
    void AddPlant()
    {
        if (string.IsNullOrWhiteSpace(PlantName))
            return;

        Plants.Add(new PlantViewModel
        {
            Name = PlantName,
            NeedsWater = NeedsWater,
            NeedsFertilizer = NeedsFertilizer,
            Watered = false,
            Fertilized = false,
            CreatedAt = DateTime.Now
        });

        PlantName = string.Empty;
        NeedsWater = false;
        NeedsFertilizer = false;

        OnPropertyChanged(nameof(TotalPlants));
        OnPropertyChanged(nameof(CaredPlants));
        OnPropertyChanged(nameof(PlantsNeedingCare));
    }
}
