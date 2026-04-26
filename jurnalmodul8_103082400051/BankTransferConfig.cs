using System.Text.Json;

public class Config
{
    public string lang { get; set; }
    public TransferConfig transfer { get; set; }
    public List<string> methods { get; set; }
    public ConfirmationConfig confirmation { get; set; }

    public Config() { } // Constructor kosong untuk Deserialization
}

public class TransferConfig
{
    public int threshold { get; set; }
    public int low_fee { get; set; }
    public int high_fee { get; set; }
}

public class ConfirmationConfig
{
    public string en { get; set; }
    public string id { get; set; }
}

public class BankTransferConfig
{
    public Config config;
    private const string filePath = "bank_transfer_config.json";

    public BankTransferConfig()
    {
        ReadOrCreateConfig();
    }

    private void ReadOrCreateConfig()
    {
        if (File.Exists(filePath))
        {
            string jsonString = File.ReadAllText(filePath);
            config = JsonSerializer.Deserialize<Config>(jsonString);
        }
        else
        {
            SetDefault();
            WriteConfig();
        }
    }

    private void SetDefault()
    {
        config = new Config
        {
            lang = "en", // CONFIG1 [cite: 92]
            transfer = new TransferConfig
            {
                threshold = 25000000, // CONFIG2 [cite: 93]
                low_fee = 6500,       // CONFIG3 [cite: 95]
                high_fee = 15000      // CONFIG4 [cite: 97]
            },
            methods = new List<string> { "RTO (real-time)", "SKN", "RTGS", "BI FAST" }, // CONFIG5 [cite: 99]
            confirmation = new ConfirmationConfig
            {
                en = "yes", // CONFIG6 [cite: 101]
                id = "ya"   // CONFIG7 [cite: 103]
            }
        };
    }

    private void WriteConfig()
    {
        JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
        string jsonString = JsonSerializer.Serialize(config, options);
        File.WriteAllText(filePath, jsonString);
    }
}