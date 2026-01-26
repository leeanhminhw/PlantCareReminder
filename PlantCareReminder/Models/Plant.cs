using System;
using System.Collections.Generic;
using System.Text;

namespace PlantCareReminder.Models;

public class Plant
{
    public string Name { get; set; }

    // Nhu cầu ban đầu
    public bool NeedsWater { get; set; }
    public bool NeedsFertilizer { get; set; }

    public DateTime CreatedAt { get; set; }
}
