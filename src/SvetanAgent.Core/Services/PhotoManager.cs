using SixLabors.ImageSharp;
using MetadataExtractor;
using MetadataExtractor.Formats.Exif;
using SvetanAgent.Shared.Models;
using System.IO;

namespace SvetanAgent.Core.Services;

public interface IPhotoManager
{
    Task<List<Photo>> ScanDirectoryAsync(string directoryPath);
    Task<Photo?> LoadPhotoAsync(string filePath);
    Task SavePhotoMetadataAsync(Photo photo, string outputPath);
}

public class PhotoManager : IPhotoManager
{
    private readonly string[] _supportedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".bmp" };
    
    public async Task<List<Photo>> ScanDirectoryAsync(string directoryPath)
    {
        var photos = new List<Photo>();
        
        if (!System.IO.Directory.Exists(directoryPath))
            throw new DirectoryNotFoundException($"Directory not found: {directoryPath}");
        
        var files = System.IO.Directory.GetFiles(directoryPath, "*.*")
            .Where(f => _supportedExtensions.Contains(Path.GetExtension(f).ToLower()))
            .ToList();
        
        foreach (var filePath in files)
        {
            try
            {
                var photo = await LoadPhotoAsync(filePath);
                if (photo != null)
                    photos.Add(photo);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading {filePath}: {ex.Message}");
            }
        }
        
        return photos;
    }
    
    public async Task<Photo?> LoadPhotoAsync(string filePath)
    {
        if (!File.Exists(filePath))
            return null;
        
        var fileInfo = new FileInfo(filePath);
        var photo = new Photo
        {
            FilePath = filePath,
            FileName = fileInfo.Name,
            FileSizeBytes = fileInfo.Length
        };
        
        // Extract image properties
        try
        {
            using (var image = Image.Load(filePath))
            {
                photo.Width = image.Width;
                photo.Height = image.Height;
                photo.ColorSpace = "RGB";
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to load image: {filePath}", ex);
        }
        
        // Extract EXIF metadata
        try
        {
            var directories = ImageMetadataReader.ReadMetadata(filePath);
            
            var exifIfd0 = directories.OfType<ExifIfd0Directory>().FirstOrDefault();
            if (exifIfd0 != null)
            {
                if (exifIfd0.ContainsTag(ExifIfd0Directory.TagModel))
                    photo.CameraModel = exifIfd0.GetString(ExifIfd0Directory.TagModel);
            }
            
            var exifSubIfd = directories.OfType<ExifSubIfdDirectory>().FirstOrDefault();
            if (exifSubIfd != null && exifSubIfd.TryGetDateTime(ExifSubIfdDirectory.TagDateTimeOriginal, out var dateTime))
                photo.DateTaken = dateTime;
            
            var gpsDir = directories.OfType<GpsDirectory>().FirstOrDefault();
            if (gpsDir?.TryGetGeoLocation(out var geoLocation) == true)
            {
                photo.Latitude = geoLocation.Latitude;
                photo.Longitude = geoLocation.Longitude;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Failed to extract EXIF from {filePath}: {ex.Message}");
        }
        
        return photo;
    }
    
    public async Task SavePhotoMetadataAsync(Photo photo, string outputPath)
    {
        System.IO.Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
        
        var json = System.Text.Json.JsonSerializer.Serialize(photo, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });
        
        await File.WriteAllTextAsync(outputPath, json);
    }
}
