namespace AokmMovies.Settings;

public static class FileSettings
{
    public const string AllowedExtenstionsList = ".jpg, .jpeg, .png, .tif";
    public const int MaxFileSizeInMB = 1;
    public const int MaxFileSizeInBytes = MaxFileSizeInMB * 1024 * 1024;
}