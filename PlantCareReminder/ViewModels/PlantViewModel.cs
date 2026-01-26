using System;
using System.Collections.Generic;
using System.Text;

using CommunityToolkit.Mvvm.ComponentModel;

namespace PlantCareReminder.ViewModels;

public partial class PlantViewModel : ObservableObject
{
    [ObservableProperty]
    private string name;

    [ObservableProperty]
    private bool needsWater;

    [ObservableProperty]
    private bool needsFertilizer;
}
