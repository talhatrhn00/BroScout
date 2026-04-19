using BroScout.Forms;
using AutoUpdaterDotNET;
using System.Reflection;

namespace BroScout;

static class Program
{
    // !! GÜNCELLEME URL'si !!
    // GitHub repo'ndan güncelleme kontrolü
    private const string UpdateXmlUrl = "https://raw.githubusercontent.com/talhatrhn00/BroScout/main/update.xml";

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Splash Screen göster
        using (var splash = new SplashForm())
        {
            splash.Show();
            Application.DoEvents();
            Thread.Sleep(2000); // 2 saniye göster
            splash.Close();
        }

        // Otomatik güncelleme kontrolü
        ConfigureAutoUpdater();

        Application.Run(new MainForm());
    }

    private static void ConfigureAutoUpdater()
    {
        try
        {
            // Güncelleme ayarları
            AutoUpdater.Icon = null; // Varsayılan ikon kullan
            AutoUpdater.ShowSkipButton = true;
            AutoUpdater.ShowRemindLaterButton = true;
            AutoUpdater.Mandatory = false;
            AutoUpdater.UpdateMode = Mode.Normal;
            AutoUpdater.RunUpdateAsAdmin = false;
            AutoUpdater.ReportErrors = false; // İnternet yoksa sessiz kal
            AutoUpdater.Synchronous = false;

            // Türkçe dil ayarı (opsiyonel)
            AutoUpdater.AppTitle = "BroScout Güncelleme";

            // Güncelleme kontrolü başlat
            AutoUpdater.Start(UpdateXmlUrl);
        }
        catch
        {
            // Güncelleme kontrolü başarısız olursa sessizce devam et
        }
    }

    /// <summary>
    /// Uygulama versiyonunu assembly'den okur
    /// </summary>
    public static string GetVersion()
    {
        var version = Assembly.GetExecutingAssembly().GetName().Version;
        return version != null ? $"{version.Major}.{version.Minor}.{version.Build}" : "1.0.0";
    }
}
