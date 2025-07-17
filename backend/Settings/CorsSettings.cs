namespace backend.Settings;

public class CorsSettings
{
    public string[] AllowedOrigins { get; set; } = { "http://localhost:5173" };
    public string[] AllowedMethods { get; set; } = { "GET", "POST", "PUT", "DELETE", "OPTIONS" };
    public string[] AllowedHeaders { get; set; } = { "Content-Type", "Authorization" };
    public bool AllowCredentials { get; set; } = true;
}
