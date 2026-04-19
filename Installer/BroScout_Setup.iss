; ============================================
; BroScout - Inno Setup Installer Script
; ============================================
; Bu dosyayı Inno Setup ile derlemek için:
; 1. Inno Setup'ı aç
; 2. File → Open → Bu dosyayı seç
; 3. Build → Compile (veya Ctrl+F9)
; 4. Output klasöründe BroScout_Setup.exe oluşacak
; ============================================

#define MyAppName "BroScout"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "BroScout Team"
#define MyAppURL "https://github.com/talhatrhn00/BroScout"
#define MyAppExeName "BroScout.exe"
#define MyAppDescription "Kapsamlı Futbol Veritabanı Yönetim Sistemi"

[Setup]
; Benzersiz uygulama kimliği
AppId={{E8B2C7A1-5D4F-4E3B-8A9C-1F2D3E4A5B6C}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
; Installer çıktı ayarları
OutputDir=Output
OutputBaseFilename=BroScout_Setup
; Sıkıştırma
Compression=lzma2/ultra64
SolidCompression=yes
; 64-bit
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
; Görsel ayarlar
SetupIconFile=..\Resources\app_icon.ico
WizardStyle=modern
WizardImageFile=compiler:WizModernImage-IS.bmp
WizardSmallImageFile=compiler:WizModernSmallImage-IS.bmp
; Kaldırma ayarları
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
; Minimum Windows versiyonu
MinVersion=10.0

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "Masaüstüne kısayol oluştur"; GroupDescription: "Ek görevler:"; Flags: checked
Name: "quicklaunchicon"; Description: "Görev çubuğuna sabitle"; GroupDescription: "Ek görevler:"

[Files]
; Publish klasöründeki tüm dosyalar
Source: "..\bin\Release\net8.0-windows\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
; Masaüstü kısayolu
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon; Comment: "{#MyAppDescription}"
; Başlat menüsü
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Comment: "{#MyAppDescription}"
Name: "{group}\{#MyAppName}'ı Kaldır"; Filename: "{uninstallexe}"

[Run]
; Kurulum bittikten sonra uygulamayı çalıştır
Filename: "{app}\{#MyAppExeName}"; Description: "{#MyAppName}'ı şimdi çalıştır"; Flags: nowait postinstall skipifsilent

[Code]
// Eski sürüm kuruluysa önce kaldır
function InitializeSetup(): Boolean;
var
  ResultCode: Integer;
  UninstallString: String;
begin
  Result := True;
  // Önceki kurulumu kontrol et
  if RegQueryStringValue(HKLM, 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{#SetupSetting("AppId")}_is1', 'UninstallString', UninstallString) then
  begin
    if MsgBox('BroScout''un eski bir sürümü zaten kurulu. Devam etmek için önce kaldırılması gerekiyor.' + #13#10 + #13#10 + 'Eski sürümü kaldırıp devam etmek ister misiniz?', mbConfirmation, MB_YESNO) = IDYES then
    begin
      Exec(RemoveQuotes(UninstallString), '/SILENT', '', SW_SHOW, ewWaitUntilTerminated, ResultCode);
    end
    else
    begin
      Result := False;
    end;
  end;
end;
