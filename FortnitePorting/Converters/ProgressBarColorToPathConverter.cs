using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;

namespace FortnitePorting.Helpers;

public static class ProgressBarColorManager
{
    public static void UpdateProgressBarBrush(string color)
    {
        var uri = color switch
        {
            "Fire"   => "avares://FortnitePorting/Assets/PBFire.png",
            "Ice"    => "avares://FortnitePorting/Assets/PBIce.png",
            "Plasma" => "avares://FortnitePorting/Assets/PBPlasma.png",
            "Stelar" => "avares://FortnitePorting/Assets/PBStelar.png",
            _        => "avares://FortnitePorting/Assets/PBFPHalf.png"
        };

        // Cargar asset correctamente en Avalonia 11
        using var stream = AssetLoader.Open(new Uri(uri));
        var bitmap = new Bitmap(stream);

        var brush = new ImageBrush(bitmap)
        {
            Stretch = Stretch.Fill
        };

        Avalonia.Application.Current!.Resources["ProgressBarBrush"] = brush;
    }
}
//Fix Identity