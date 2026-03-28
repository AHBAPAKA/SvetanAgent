namespace SvetanAgent.Shared.Models;

public class Photo
{
    public required string FilePath { get; set; }
    public required string FileName { get; set; }
    public long FileSizeBytes { get; set; }
    
    // Image properties
    public int Width { get; set; }
    public int Height { get; set; }
    public string? ColorSpace { get; set; }
    
    // EXIF data
    public string? CameraModel { get; set; }
    public string? LensModel { get; set; }
    public DateTime? DateTaken { get; set; }
    public double? FocalLength { get; set; }
    public double? Aperture { get; set; }
    public int? IsoSpeed { get; set; }
    public string? ExposureTime { get; set; }
    
    // Geographic (if available)
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? LocationName { get; set; }
    
    // Processing state
    public MoodClassification? DetectedMood { get; set; }
    public string? Description { get; set; }
    public Caption? Caption { get; set; }
    public List<Poem>? Poems { get; set; }
    public int? ConsistencyScore { get; set; }
    
    // Metadata
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    public bool IsPending { get; set; } = true;
    public bool IsProcessed { get; set; } = false;
    
    public string GetDimensions() => $"{Width}x{Height}";
}

