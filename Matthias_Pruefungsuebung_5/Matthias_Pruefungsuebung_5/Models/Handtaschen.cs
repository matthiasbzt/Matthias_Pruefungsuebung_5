using System;
using System.Collections.Generic;

namespace Matthias_Pruefungsuebung_5.Models;

public partial class Handtaschen
{
    public int HandtaschenId { get; set; }

    public string? Marke { get; set; }

    public string? Modell { get; set; }

    public string? Farbe { get; set; }

    public string? Material { get; set; }

    public decimal? Preis { get; set; }
}
