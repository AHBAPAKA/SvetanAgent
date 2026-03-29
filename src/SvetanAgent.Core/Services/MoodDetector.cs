using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SvetanAgent.Config.Constants;
using SvetanAgent.Shared.Models;

namespace SvetanAgent.Core.Services;

public interface IMoodDetector
{
    Task<(MoodClassification Mood, double Confidence)> DetectMoodAsync(string filePath);
}

public class MoodDetector : IMoodDetector
{
    // Sample a small thumbnail to extract dominant color signature
    private const int SampleSize = 64;

    public async Task<(MoodClassification Mood, double Confidence)> DetectMoodAsync(string filePath)
    {
        try
        {
            var dominantColor = await ExtractDominantColorAsync(filePath);
            return ClassifyByColor(dominantColor);
        }
        catch
        {
            return (MoodClassification.Alpine, 0.0);
        }
    }

    private static async Task<(float H, float S, float V)> ExtractDominantColorAsync(string filePath)
    {
        return await Task.Run(() =>
        {
            using var image = Image.Load<Rgb24>(filePath);
            image.Mutate(x => x.Resize(SampleSize, SampleSize));

            double totalR = 0, totalG = 0, totalB = 0;
            int count = 0;

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    var pixel = image[x, y];
                    totalR += pixel.R;
                    totalG += pixel.G;
                    totalB += pixel.B;
                    count++;
                }
            }

            float r = (float)(totalR / count / 255.0);
            float g = (float)(totalG / count / 255.0);
            float b = (float)(totalB / count / 255.0);

            return RgbToHsv(r, g, b);
        });
    }

    private static (float H, float S, float V) RgbToHsv(float r, float g, float b)
    {
        float max = Math.Max(r, Math.Max(g, b));
        float min = Math.Min(r, Math.Min(g, b));
        float delta = max - min;

        float h = 0;
        if (delta > 0.0001f)
        {
            if (max == r)      h = 60 * (((g - b) / delta) % 6);
            else if (max == g) h = 60 * (((b - r) / delta) + 2);
            else               h = 60 * (((r - g) / delta) + 4);
        }
        if (h < 0) h += 360;

        float s = max < 0.0001f ? 0 : delta / max;
        float v = max;

        return (h, s, v);
    }

    private static (MoodClassification Mood, double Confidence) ClassifyByColor((float H, float S, float V) hsv)
    {
        var (h, s, v) = hsv;

        // Low saturation + high value = Alpine (silver/white/grey)
        if (s < 0.15f && v > 0.6f)
            return (MoodClassification.Alpine, 0.75);

        // Low saturation + low value = Urban (grey stone/shadow)
        if (s < 0.15f && v < 0.5f)
            return (MoodClassification.Urban, 0.70);

        // High saturation blues (180–240°) = Coastal or Caribbean
        if (h >= 180 && h <= 240 && s > 0.3f)
        {
            // Caribbean is more turquoise (lighter blue-green)
            if (h >= 180 && h <= 200 && v > 0.5f)
                return (MoodClassification.Caribbean, 0.72);
            return (MoodClassification.Coastal, 0.70);
        }

        // Greens (80–160°) = Tropical or Rainforest
        if (h >= 80 && h <= 160 && s > 0.25f)
        {
            // Dark dense greens = Rainforest; brighter = Tropical
            if (v < 0.45f)
                return (MoodClassification.Rainforest, 0.68);
            return (MoodClassification.Tropical, 0.68);
        }

        // Warm golds/oranges/reds (10–50°) = Desert
        if (h >= 10 && h <= 50 && s > 0.3f && v > 0.4f)
            return (MoodClassification.Desert, 0.72);

        // Deep indigo/purple (250–290°) = Highland (sacred)
        if (h >= 250 && h <= 290 && s > 0.2f && v < 0.55f)
            return (MoodClassification.Highland, 0.65);

        // Default: Alpine (neutral, works for most landscapes)
        return (MoodClassification.Alpine, 0.40);
    }
}
