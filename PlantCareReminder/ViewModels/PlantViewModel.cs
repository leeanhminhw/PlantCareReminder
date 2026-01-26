using System;
using System.Collections.Generic;
using System.Text;

using CommunityToolkit.Mvvm.ComponentModel;

namespace PlantCareReminder.ViewModels;

public partial class PlantViewModel : ObservableObject
{
    [ObservableProperty] private string name;

    // Nhu cầu ban đầu (chỉ để hiển thị)
    public bool NeedsWater { get; set; }
    public bool NeedsFertilizer { get; set; }

    // Checkbox hoàn thành
    [ObservableProperty] private bool watered;
    [ObservableProperty] private bool fertilized;

    public DateTime CreatedAt { get; set; }

    public bool IsFullyCared =>
        (!NeedsWater || Watered) &&
        (!NeedsFertilizer || Fertilized);
}
