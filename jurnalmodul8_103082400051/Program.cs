using System;

class Program
{
    static void Main(string[] args)
    {
        BankTransferConfig configManager = new BankTransferConfig();
        var cfg = configManager.config;

        // Pesan input berdasarkan bahasa
        if (cfg.lang == "en")
            Console.WriteLine("Please insert the amount of money to transfer:");
        else
            Console.WriteLine("Masukkan jumlah uang yang akan di-transfer:");

        string inputNominal = Console.ReadLine();
        int nominal = int.Parse(inputNominal);

        // Logika Biaya Transfer
        int biayaTransfer = nominal <= cfg.transfer.threshold ? cfg.transfer.low_fee : cfg.transfer.high_fee;
        int totalBiaya = nominal + biayaTransfer;

        // Output Biaya [cite: 115, 116]
        if (cfg.lang == "en")
        {
            Console.WriteLine($"Transfer fee = {biayaTransfer}");
            Console.WriteLine($"Total amount = {totalBiaya}");
            Console.WriteLine("Select transfer method:");
        }
        else
        {
            Console.WriteLine($"Biaya transfer = {biayaTransfer}");
            Console.WriteLine($"Total biaya = {totalBiaya}");
            Console.WriteLine("Pilih metode transfer:");
        }

        // Menampilkan metode transfer dengan penomoran
        for (int i = 0; i < cfg.methods.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {cfg.methods[i]}");
        }

        string methodInput = Console.ReadLine();

        // Pertanyaan Konfirmasi
        if (cfg.lang == "en")
            Console.Write($"Please type \"{cfg.confirmation.en}\" to confirm the transaction: ");
        else
            Console.Write($"Ketik \"{cfg.confirmation.id}\" untuk mengkonfirmasi transaksi: ");

        string konfirmasi = Console.ReadLine();

        string targetKonfirmasi = cfg.lang == "en" ? cfg.confirmation.en : cfg.confirmation.id;

        if (konfirmasi == targetKonfirmasi)
        {
            Console.WriteLine(cfg.lang == "en" ? "The transfer is completed" : "Proses transfer berhasil");
        }
        else
        {
            Console.WriteLine(cfg.lang == "en" ? "Transfer is cancelled" : "Transfer dibatalkan");
        }
    }
}