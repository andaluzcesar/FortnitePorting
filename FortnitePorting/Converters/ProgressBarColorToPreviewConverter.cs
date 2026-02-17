using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;

namespace FortnitePorting.Converters;

public class ProgressBarColorToPreviewConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        var color = value?.ToString() ?? "Half";

        var uri = color switch
        {
            "Ice"    => "avares://FortnitePorting/Assets/PBIce.png",
            "Plasma" => "avares://FortnitePorting/Assets/PBPlasma.png",
            "Stelar" => "avares://FortnitePorting/Assets/PBStelar.png",
            "Fire"   => "avares://FortnitePorting/Assets/PBFire.png",
            _        => "avares://FortnitePorting/Assets/PBFPHalf.png"
        };

        using var stream = AssetLoader.Open(new Uri(uri));
        return new Bitmap(stream);
    }

    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        => throw new NotImplementedException();
}
//fix identity