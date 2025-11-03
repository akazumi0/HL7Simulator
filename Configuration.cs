using System.Text.Json;

namespace HL7Simulator;

public class Configuration
{
    public string IpAddress { get; set; } = "127.0.0.1";
    public int Port { get; set; } = 2575;
    public string Frame1 { get; set; } = string.Empty;
    public string Frame2 { get; set; } = string.Empty;
    public string Frame3 { get; set; } = string.Empty;
    public string Frame4 { get; set; } = string.Empty;
    public string TabName1 { get; set; } = "Trame 1";
    public string TabName2 { get; set; } = "Trame 2";
    public string TabName3 { get; set; } = "Trame 3";
    public string TabName4 { get; set; } = "Trame 4";

    private static readonly string ConfigFilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "HL7Simulator",
        "config.json"
    );

    public static Configuration Load()
    {
        try
        {
            if (File.Exists(ConfigFilePath))
            {
                var json = File.ReadAllText(ConfigFilePath);
                return JsonSerializer.Deserialize<Configuration>(json) ?? new Configuration();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du chargement de la configuration: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        return new Configuration();
    }

    public void Save()
    {
        try
        {
            var directory = Path.GetDirectoryName(ConfigFilePath);
            if (directory != null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ConfigFilePath, json);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la sauvegarde de la configuration: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
