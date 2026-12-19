using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Globalization;
using System.Reflection;

[assembly: AssemblyTitle("DigitShift Screen Saver")]
[assembly: AssemblyProduct("DigitShift Screen Saver")]
[assembly: AssemblyDescription("1980s-style digital clock screen saver for Windows")]
[assembly: AssemblyCompany("Roman I.")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace DigitShiftScreenSaver
{
    internal static class Program
    {
        private static readonly string[] LanguageCodes = { "ar", "en", "hu", "id", "es", "it", "zh-TW", "zh-CN", "ko", "de", "pl", "ru", "tr", "uk", "fr", "hi", "cs", "ja" };
        // Each option is named in its own language, a common convention for language pickers.
        private static readonly string[] LanguageNames = { "العربية", "English", "Magyar", "Bahasa Indonesia", "Español", "Italiano", "繁體中文", "简体中文", "한국어", "Deutsch", "Polski", "Русский", "Türkçe", "Українська", "Français", "हिन्दी", "Čeština", "日本語" };
        private static readonly Dictionary<string, string[]> Texts = new Dictionary<string, string[]>
        {
            { "window", new[] { "DigitShift Screen Saver — الإعدادات", "DigitShift Screen Saver — Settings", "DigitShift Screen Saver — Beállítások", "DigitShift Screen Saver — Pengaturan", "DigitShift Screen Saver — Configuración", "DigitShift Screen Saver — Impostazioni", "DigitShift Screen Saver — 設定", "DigitShift Screen Saver — 设置", "DigitShift Screen Saver — 설정", "DigitShift Screen Saver — Einstellungen", "DigitShift Screen Saver — Ustawienia", "DigitShift Screen Saver — настройки", "DigitShift Screen Saver — Ayarlar", "DigitShift Screen Saver — Налаштування", "DigitShift Screen Saver — Paramètres", "DigitShift Screen Saver — सेटिंग्स", "DigitShift Screen Saver — Nastavení", "DigitShift Screen Saver — 設定" } },
            { "heading", new[] { "إعدادات شاشة التوقف", "Screen saver settings", "Képernyővédő beállításai", "Pengaturan screensaver", "Configuración del protector", "Impostazioni salvaschermo", "スクリーンセーバーの設定", "屏幕保护程序设置", "화면 보호기 설정", "Bildschirmschonereinstellungen", "Ustawienia wygaszacza ekranu", "Настройки заставки", "Ekran koruyucu ayarları", "Налаштування заставки", "Paramètres de l’écran de veille", "स्क्रीनसेवर सेटिंग्स", "Nastavení spořiče obrazovky", "スクリーンセーバー設定" } },
            { "subtitle", new[] { "اختر لون الأرقام ونمطها.", "Choose the digit color and style.", "Válassza ki a számjegyek színét és stílusát.", "Pilih warna dan gaya angka.", "Elige el color y estilo de los dígitos.", "Scegli il colore e lo stile delle cifre.", "数字の色とスタイルを選択してください。", "选择数字颜色和样式。", "숫자 색상과 스타일을 선택하세요.", "Wählen Sie Farbe und Stil der Ziffern.", "Wybierz kolor i styl cyfr.", "Выберите цвет и стиль цифр.", "Rakam rengini ve stilini seçin.", "Виберіть колір і стиль цифр.", "Choisissez la couleur et le style des chiffres.", "अंकों का रंग और शैली चुनें।", "Vyberte barvu a styl číslic.", "数字の色とスタイルを選んでください。" } },
            { "color", new[] { "لون الأرقام", "Digit color", "Számjegyek színe", "Warna angka", "Color de los dígitos", "Colore cifre", "数字の色", "数字颜色", "숫자 색상", "Ziffernfarbe", "Kolor cyfr", "Цвет цифр", "Rakam rengi", "Колір цифр", "Couleur des chiffres", "अंकों का रंग", "Barva číslic", "数字の色" } },
            { "choose", new[] { "اختر اللون…", "Choose color…", "Szín kiválasztása…", "Pilih warna…", "Elegir color…", "Scegli colore…", "色を選択…", "选择颜色…", "색상 선택…", "Farbe wählen…", "Wybierz kolor…", "Выбрать цвет…", "Renk seç…", "Вибрати колір…", "Choisir une couleur…", "रंग चुनें…", "Vybrat barvu…", "色を選ぶ…" } },
            { "style", new[] { "نمط الأرقام", "Digit style", "Számjegyek stílusa", "Gaya angka", "Estilo de dígitos", "Stile cifre", "数字のスタイル", "数字样式", "숫자 스타일", "Ziffernstil", "Styl cyfr", "Стиль цифр", "Rakam stili", "Стиль цифр", "Style des chiffres", "अंक शैली", "Styl číslic", "数字のスタイル" } },
            { "default", new[] { "الافتراضي", "Default", "Alapértelmezett", "Bawaan", "Predeterminado", "Predefinito", "既定", "默认", "기본값", "Standard", "Domyślny", "По умолчанию", "Varsayılan", "За замовчуванням", "Par défaut", "डिफ़ॉल्ट", "Výchozí", "標準" } },
            { "custom", new[] { "نمط مخصص", "Custom style", "Egyéni stílus", "Gaya khusus", "Estilo personalizado", "Stile personalizzato", "カスタムスタイル", "自定义样式", "사용자 지정 스타일", "Eigener Stil", "Własny styl", "Свой стиль", "Özel stil", "Власний стиль", "Style personnalisé", "कस्टम शैली", "Vlastní styl", "カスタムスタイル" } },
            { "font", new[] { "خط Windows", "Windows font", "Windows-betűtípus", "Font Windows", "Fuente de Windows", "Carattere Windows", "Windows フォント", "Windows 字体", "Windows 글꼴", "Windows-Schriftart", "Czcionka Windows", "Шрифт Windows", "Windows yazı tipi", "Шрифт Windows", "Police Windows", "Windows फ़ॉन्ट", "Písmo Windows", "Windows フォント" } },
            { "seconds", new[] { "إظهار الثواني", "Show seconds", "Másodpercek megjelenítése", "Tampilkan detik", "Mostrar segundos", "Mostra secondi", "秒を表示", "显示秒", "초 표시", "Sekunden anzeigen", "Pokaż sekundy", "Показывать секунды", "Saniyeleri göster", "Показувати секунди", "Afficher les secondes", "सेकंड दिखाएँ", "Zobrazit sekundy", "秒を表示する" } },
            { "language", new[] { "اللغة", "Language", "Nyelv", "Bahasa", "Idioma", "Lingua", "言語", "语言", "언어", "Sprache", "Język", "Язык", "Dil", "Мова", "Langue", "भाषा", "Jazyk", "言語" } },
            { "preview", new[] { "معاينة", "Preview", "Előnézet", "Pratinjau", "Vista previa", "Anteprima", "プレビュー", "预览", "미리 보기", "Vorschau", "Podgląd", "Предпросмотр", "Önizleme", "Попередній перегляд", "Aperçu", "पूर्वावलोकन", "Náhled", "プレビュー" } },
            { "install", new[] { "تثبيت شاشة التوقف", "Install screen saver", "Képernyővédő telepítése", "Pasang screensaver", "Instalar protector", "Installa salvaschermo", "スクリーンセーバーをインストール", "安装屏幕保护程序", "화면 보호기 설치", "Bildschirmschoner installieren", "Zainstaluj wygaszacz", "Установить заставку", "Ekran koruyucuyu yükle", "Установити заставку", "Installer l’écran de veille", "स्क्रीनसेवर इंस्टॉल करें", "Instalovat spořič", "スクリーンセーバーをインストール" } },
            { "save", new[] { "حفظ", "Save", "Mentés", "Simpan", "Guardar", "Salva", "保存", "保存", "저장", "Speichern", "Zapisz", "Сохранить", "Kaydet", "Зберегти", "Enregistrer", "सहेजें", "Uložit", "保存" } },
            { "about", new[] { "حول التطبيق", "About", "Névjegy", "Tentang", "Acerca de", "Informazioni", "アプリについて", "关于", "정보", "Über", "O programie", "О приложении", "Hakkında", "Про програму", "À propos", "ऐप के बारे में", "O aplikaci", "アプリ情報" } },
            { "hintTitle", new[] { "مساعدة نمط الأرقام", "Digit style help", "Számjegystílus súgó", "Bantuan gaya angka", "Ayuda sobre estilos", "Aiuto stile cifre", "数字スタイルのヘルプ", "数字样式说明", "숫자 스타일 도움말", "Hilfe zum Ziffernstil", "Pomoc dotycząca stylu cyfr", "Подсказка о стиле цифр", "Rakam stili yardımı", "Довідка щодо стилю цифр", "Aide sur le style", "अंक शैली सहायता", "Nápověda ke stylu číslic", "数字スタイルのヘルプ" } },
            { "hint", new[] { "يمكنك إبقاء النمط الافتراضي أو اختيار خط مثبت في Windows. ستظهر الخطوط الجديدة في القائمة بعد تثبيتها.", "Keep the default style or choose a font installed in Windows. Newly installed fonts will appear in the list.", "Megtarthatja az alapértelmezett stílust, vagy választhat telepített Windows-betűtípust. Az új betűtípusok telepítés után megjelennek a listában.", "Gunakan gaya bawaan atau pilih font Windows yang terpasang. Font baru akan muncul di daftar setelah dipasang.", "Puedes usar el estilo predeterminado o elegir una fuente instalada en Windows. Las fuentes nuevas aparecerán en la lista.", "Puoi mantenere lo stile predefinito o scegliere un carattere installato in Windows. I nuovi caratteri appariranno nell’elenco.", "既定のスタイルを使うか、Windows にインストール済みのフォントを選べます。新しいフォントはインストール後に一覧に表示されます。", "可以保留默认样式，也可以选择 Windows 中已安装的字体。新安装的字体会出现在列表中。", "기본 스타일을 사용하거나 Windows에 설치된 글꼴을 선택할 수 있습니다. 새 글꼴은 설치 후 목록에 표시됩니다.", "Sie können den Standardstil beibehalten oder eine installierte Windows-Schriftart wählen. Neue Schriftarten erscheinen nach der Installation in der Liste.", "Możesz pozostawić styl domyślny lub wybrać czcionkę zainstalowaną w Windows. Nowe czcionki pojawią się na liście po instalacji.", "Можно оставить стиль по умолчанию либо выбрать свой стиль из установленных шрифтов Windows. После установки нового шрифта он появится в списке.", "Varsayılan stili kullanabilir veya Windows'ta yüklü bir yazı tipi seçebilirsiniz. Yeni yazı tipleri yüklendikten sonra listede görünür.", "Можна залишити стиль за замовчуванням або вибрати шрифт, установлений у Windows. Новий шрифт з’явиться у списку після встановлення.", "Gardez le style par défaut ou choisissez une police installée dans Windows. Les nouvelles polices apparaîtront dans la liste.", "डिफ़ॉल्ट शैली रखें या Windows में इंस्टॉल फ़ॉन्ट चुनें। नया फ़ॉन्ट इंस्टॉल करने के बाद सूची में दिखेगा।", "Můžete ponechat výchozí styl nebo vybrat písmo nainstalované ve Windows. Nová písma se po instalaci zobrazí v seznamu.", "既定のスタイルを使うか、Windows にインストールされたフォントを選択できます。新しいフォントはインストール後に一覧に表示されます。" } },
            { "aboutBody", new[] { "DigitShift Screen Saver\nVersion 1.0\nAuthor: Roman I.\nLicense: PolyForm Noncommercial License 1.0.0\nFor personal and other noncommercial use. See the license terms below.", "DigitShift Screen Saver\nVersion 1.0\nAuthor: Roman I.\nLicense: PolyForm Noncommercial License 1.0.0\nFor personal and other noncommercial use. See the license terms below.", "DigitShift Screen Saver\n1.0 verzió\nSzerző: Roman I.\nLicenc: PolyForm Noncommercial License 1.0.0\nSzemélyes és egyéb nem kereskedelmi használatra.", "DigitShift Screen Saver\nVersi 1.0\nPenulis: Roman I.\nLisensi: PolyForm Noncommercial License 1.0.0\nUntuk penggunaan pribadi dan nonkomersial.", "DigitShift Screen Saver\nVersión 1.0\nAutor: Roman I.\nLicencia: PolyForm Noncommercial License 1.0.0\nPara uso personal y otros fines no comerciales.", "DigitShift Screen Saver\nVersione 1.0\nAutore: Roman I.\nLicenza: PolyForm Noncommercial License 1.0.0\nPer uso personale e non commerciale.", "DigitShift Screen Saver\nバージョン 1.0\n作者: Roman I.\nライセンス: PolyForm Noncommercial License 1.0.0\n個人および非営利目的で利用できます。", "DigitShift Screen Saver\n版本 1.0\n作者：Roman I.\n许可证：PolyForm Noncommercial License 1.0.0\n供个人及其他非商业用途。", "DigitShift Screen Saver\n버전 1.0\n제작자: Roman I.\n라이선스: PolyForm Noncommercial License 1.0.0\n개인 및 비영리 목적으로 사용할 수 있습니다.", "DigitShift Screen Saver\nVersion 1.0\nAutor: Roman I.\nLizenz: PolyForm Noncommercial License 1.0.0\nFür private und andere nicht kommerzielle Nutzung.", "DigitShift Screen Saver\nWersja 1.0\nAutor: Roman I.\nLicencja: PolyForm Noncommercial License 1.0.0\nDo użytku osobistego i niekomercyjnego.", "DigitShift Screen Saver\nВерсия 1.0\nАвтор: Roman I.\nЛицензия: PolyForm Noncommercial License 1.0.0\nДля личного и другого некоммерческого использования.", "DigitShift Screen Saver\nSürüm 1.0\nYazar: Roman I.\nLisans: PolyForm Noncommercial License 1.0.0\nKişisel ve diğer ticari olmayan kullanımlar içindir.", "DigitShift Screen Saver\nВерсія 1.0\nАвтор: Roman I.\nЛіцензія: PolyForm Noncommercial License 1.0.0\nДля особистого та іншого некомерційного використання.", "DigitShift Screen Saver\nVersion 1.0\nAuteur : Roman I.\nLicence : PolyForm Noncommercial License 1.0.0\nPour un usage personnel et non commercial.", "DigitShift Screen Saver\nसंस्करण 1.0\nलेखक: Roman I.\nलाइसेंस: PolyForm Noncommercial License 1.0.0\nव्यक्तिगत और गैर-व्यावसायिक उपयोग के लिए।", "DigitShift Screen Saver\nVerze 1.0\nAutor: Roman I.\nLicence: PolyForm Noncommercial License 1.0.0\nPro osobní a jiné nekomerční použití.", "DigitShift Screen Saver\nバージョン 1.0\n作者: Roman I.\nライセンス: PolyForm Noncommercial License 1.0.0\n個人および非営利目的で利用できます。" } },
            { "installed", new[] { "تم تثبيت شاشة التوقف. اختر DigitShift Screen Saver في إعدادات Windows.", "Screen saver installed. Select DigitShift Screen Saver in Windows screen saver settings.", "A képernyővédő telepítve. Válassza a DigitShift Screen Savert a Windows beállításaiban.", "Screensaver terpasang. Pilih DigitShift Screen Saver di pengaturan Windows.", "Protector instalado. Selecciona DigitShift Screen Saver en la configuración de Windows.", "Salvaschermo installato. Seleziona DigitShift Screen Saver nelle impostazioni di Windows.", "スクリーンセーバーをインストールしました。Windows の設定で選択してください。", "屏幕保护程序已安装。请在 Windows 设置中选择 DigitShift Screen Saver。", "화면 보호기가 설치되었습니다. Windows 설정에서 DigitShift Screen Saver를 선택하세요.", "Bildschirmschoner installiert. Wählen Sie DigitShift Screen Saver in den Windows-Einstellungen.", "Wygaszacz zainstalowany. Wybierz DigitShift Screen Saver w ustawieniach Windows.", "Заставка установлена. Выберите DigitShift Screen Saver в настройках заставки Windows.", "Ekran koruyucu yüklendi. Windows ayarlarından DigitShift Screen Saver'ı seçin.", "Заставку встановлено. Виберіть DigitShift Screen Saver у налаштуваннях Windows.", "Écran de veille installé. Sélectionnez DigitShift Screen Saver dans les paramètres Windows.", "स्क्रीनसेवर इंस्टॉल हो गया। Windows सेटिंग्स में DigitShift Screen Saver चुनें।", "Spořič je nainstalován. Vyberte DigitShift Screen Saver v nastavení Windows.", "スクリーンセーバーをインストールしました。Windows の設定で選択してください。" } }
        };
        internal static string T(string key) { string[] values; int i = LanguageIndex(); return Texts.TryGetValue(key, out values) ? values[i] : key; }
        private static int LanguageIndex() { string code = GetLanguage(); for (int i = 0; i < LanguageCodes.Length; i++) if (LanguageCodes[i] == code) return i; return 0; }
        internal sealed class LanguageChoice
        {
            internal readonly string Code;
            internal readonly string Name;
            internal LanguageChoice(string code, string name) { Code = code; Name = name; }
            public override string ToString() { return Name; }
        }
        internal static LanguageChoice[] GetLanguageChoices()
        {
            List<LanguageChoice> choices = new List<LanguageChoice>();
            for (int i = 0; i < LanguageCodes.Length; i++) choices.Add(new LanguageChoice(LanguageCodes[i], LanguageNames[i]));
            CultureInfo culture;
            try { culture = CultureInfo.GetCultureInfo(GetLanguage()); } catch { culture = CultureInfo.GetCultureInfo("en"); }
            choices.Sort(delegate(LanguageChoice a, LanguageChoice b) { int order = StringComparer.Create(culture, false).Compare(a.Name, b.Name); return order != 0 ? order : StringComparer.Ordinal.Compare(a.Code, b.Code); });
            return choices.ToArray();
        }
        internal static string GetLanguage()
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\FlipClockColor"))
            {
                string saved = Convert.ToString(key.GetValue("Language", ""));
                if (saved == "zh") return "zh-CN";
                if (Array.IndexOf(LanguageCodes, saved) >= 0) return saved;
                string culture = CultureInfo.CurrentUICulture.Name;
                if (culture.StartsWith("zh-TW", StringComparison.OrdinalIgnoreCase) || culture.StartsWith("zh-HK", StringComparison.OrdinalIgnoreCase) || culture.StartsWith("zh-MO", StringComparison.OrdinalIgnoreCase)) return "zh-TW";
                if (culture.StartsWith("zh", StringComparison.OrdinalIgnoreCase)) return "zh-CN";
                string system = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                return Array.IndexOf(LanguageCodes, system) >= 0 ? system : "en";
            }
        }
        internal static void SetLanguage(string code) { using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\FlipClockColor")) key.SetValue("Language", code); }
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string mode = args.Length == 0 ? "config" : args[0].TrimStart('/', '-').ToLowerInvariant();
            if (mode == "install") { InstallScreenSaver(); return; }
            if (mode == "s") { Application.Run(new SaverForm()); return; }
            if (mode == "p")
            {
                IntPtr parent = IntPtr.Zero; long value;
                if (args.Length > 1 && Int64.TryParse(args[1], out value)) parent = new IntPtr(value);
                Application.Run(new SaverForm(parent)); return;
            }
            Application.Run(new SettingsForm());
        }

        internal static Color GetColor()
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\FlipClockColor"))
            {
                string value = Convert.ToString(key.GetValue("Color", "#00F52A"));
                try { return ColorTranslator.FromHtml(value); }
                catch { return Color.FromArgb(0, 245, 42); }
            }
        }
        internal static string GetFontName()
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\FlipClockColor")) return Convert.ToString(key.GetValue("Font", "Arial"));
        }
        internal static string GetStyle()
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\FlipClockColor")) return Convert.ToString(key.GetValue("Style", "segments"));
        }
        internal static bool GetShowSeconds()
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\FlipClockColor")) return Convert.ToInt32(key.GetValue("ShowSeconds", 1)) != 0;
        }
        internal static void SaveSettings(Color color, string font, string style, bool showSeconds)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\FlipClockColor"))
            {
                key.SetValue("Color", ColorTranslator.ToHtml(color));
                key.SetValue("Font", font);
                key.SetValue("Style", style);
                key.SetValue("ShowSeconds", showSeconds ? 1 : 0, RegistryValueKind.DWord);
            }
        }
        internal static void InstallScreenSaver()
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DigitShift Screen Saver");
            Directory.CreateDirectory(folder);
            string target = Path.Combine(folder, "DigitShift Screen Saver.scr");
            string source = Application.ExecutablePath;
            if (!String.Equals(Path.GetFullPath(source), Path.GetFullPath(target), StringComparison.OrdinalIgnoreCase)) File.Copy(source, target, true);
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Control Panel\Desktop"))
            {
                key.SetValue("SCRNSAVE.EXE", target, RegistryValueKind.String);
                key.SetValue("ScreenSaveActive", "1", RegistryValueKind.String);
            }
            try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("control.exe", "desk.cpl,,@screensaver") { UseShellExecute = true }); }
            catch { MessageBox.Show(T("installed"), "DigitShift Screen Saver", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        }
    }

    internal sealed class SettingsForm : Form
    {
        private Color chosen = Program.GetColor();
        private readonly Label fontLabel, colorLabel, styleLabel, languageLabel;
        private readonly ComboBox fonts;
        private readonly ComboBox styles;
        private readonly ComboBox languages;
        private readonly CheckBox showSeconds;
        private readonly Label heading, subtitle;
        private readonly Button colorButton, preview, install, done, about, styleHelp;

        internal SettingsForm()
        {
            Text = Program.T("window"); FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false; StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(540, 460); BackColor = Color.FromArgb(18, 18, 18); ForeColor = Color.White;
            Font = new Font("Segoe UI", 10f);
            heading = new Label { Text = Program.T("heading"), Font = new Font("Segoe UI", 17f, FontStyle.Bold), AutoSize = true, Location = new Point(26, 22) }; Controls.Add(heading);
            subtitle = new Label { Text = Program.T("subtitle"), AutoSize = true, ForeColor = Color.Silver, Location = new Point(28, 62) }; Controls.Add(subtitle);

            colorLabel = new Label { Text = Program.T("color"), AutoSize = true, Location = new Point(30, 112) }; Controls.Add(colorLabel);
            colorButton = new Button { Text = Program.T("choose"), Location = new Point(155, 104), Size = new Size(180, 36), FlatStyle = FlatStyle.Flat, BackColor = chosen, ForeColor = Contrast(chosen) };
            colorButton.Click += ChooseColor; Controls.Add(colorButton);

            styleLabel = new Label { Text = Program.T("style"), AutoSize = true, Location = new Point(30, 164) }; Controls.Add(styleLabel);
            styles = new ComboBox { Location = new Point(155, 156), Size = new Size(292, 34), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(35, 35, 35), ForeColor = Color.White };
            styles.Items.Add(Program.T("default")); styles.Items.Add(Program.T("custom"));
            styles.SelectedIndex = Program.GetStyle() == "segments" ? 0 : 1; Controls.Add(styles);
            styleHelp = new Button { Text = "?", Location = new Point(454, 156), Size = new Size(28, 32), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(42, 42, 42), ForeColor = Color.White, Font = new Font("Segoe UI", 10f, FontStyle.Bold), TabStop = false };
            styleHelp.Click += delegate
            {
                MessageBox.Show(this, Program.T("hint"), Program.T("hintTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            Controls.Add(styleHelp);

            fontLabel = new Label { Text = Program.T("font"), AutoSize = true, Location = new Point(30, 216) };
            Controls.Add(fontLabel);
            fonts = new ComboBox { Location = new Point(155, 208), Size = new Size(330, 34), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(35, 35, 35), ForeColor = Color.White };
            using (InstalledFontCollection installed = new InstalledFontCollection()) foreach (FontFamily family in installed.Families) fonts.Items.Add(family.Name);
            if (fonts.Items.Count == 0) fonts.Items.Add("Arial");
            int selectedFont = fonts.Items.IndexOf(Program.GetFontName()); fonts.SelectedIndex = selectedFont >= 0 ? selectedFont : Math.Max(0, fonts.Items.IndexOf("Arial"));
            Controls.Add(fonts);

            showSeconds = new CheckBox { Text = Program.T("seconds"), AutoSize = true, Location = new Point(155, 250), Checked = Program.GetShowSeconds(), ForeColor = Color.White };
            Controls.Add(showSeconds);
            languageLabel = new Label { Text = Program.T("language"), AutoSize = true, Location = new Point(30, 300) }; Controls.Add(languageLabel);
            languages = new ComboBox { Location = new Point(155, 292), Size = new Size(327, 34), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(35, 35, 35), ForeColor = Color.White };
            RefreshLanguageChoices(); Controls.Add(languages);
            languages.SelectedIndexChanged += delegate
            {
                if (changingLanguageList) return;
                Program.LanguageChoice choice = languages.SelectedItem as Program.LanguageChoice;
                if (choice != null) { Program.SetLanguage(choice.Code); ApplyLanguage(); }
            };
            styles.SelectedIndexChanged += delegate { UpdateStyleControls(); };
            UpdateStyleControls();

            preview = new Button { Text = Program.T("preview"), Location = new Point(25, 385), Size = new Size(125, 40), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(42, 42, 42), ForeColor = Color.White };
            preview.Click += delegate { if (Save()) System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Application.ExecutablePath, "/s") { UseShellExecute = true }); };
            Controls.Add(preview);
            install = new Button { Text = Program.T("install"), Location = new Point(160, 385), Size = new Size(190, 40), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(34, 92, 53), ForeColor = Color.White };
            install.Click += delegate { if (Save()) Program.InstallScreenSaver(); }; Controls.Add(install);
            done = new Button { Text = Program.T("save"), Location = new Point(405, 385), Size = new Size(110, 40), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(42, 42, 42), ForeColor = Color.White };
            done.Click += delegate { if (Save()) Close(); }; Controls.Add(done);
            about = new Button { Text = Program.T("about"), Location = new Point(25, 340), Size = new Size(140, 34), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(42, 42, 42), ForeColor = Color.White };
            about.Click += delegate { ShowAbout(); }; Controls.Add(about);
        }
        private static Color Contrast(Color c) { return c.R * 299 + c.G * 587 + c.B * 114 > 145000 ? Color.Black : Color.White; }
        private void UpdateStyleControls()
        {
            bool customFont = styles.SelectedIndex == 1;
            fontLabel.Visible = customFont;
            fonts.Visible = customFont;
            showSeconds.Location = new Point(155, customFont ? 250 : 216);
            languageLabel.Location = new Point(30, customFont ? 300 : 266);
            languages.Location = new Point(155, customFont ? 292 : 258);
        }
        private bool changingLanguageList;
        private void RefreshLanguageChoices()
        {
            changingLanguageList = true;
            try
            {
                languages.Items.Clear();
                Program.LanguageChoice[] choices = Program.GetLanguageChoices();
                languages.Items.AddRange(choices);
                for (int i = 0; i < choices.Length; i++) if (choices[i].Code == Program.GetLanguage()) { languages.SelectedIndex = i; break; }
            }
            finally { changingLanguageList = false; }
        }
        private void ApplyLanguage()
        {
            Text = Program.T("window"); heading.Text = Program.T("heading"); subtitle.Text = Program.T("subtitle"); colorLabel.Text = Program.T("color"); colorButton.Text = Program.T("choose"); styleLabel.Text = Program.T("style");
            int styleIndex = styles.SelectedIndex; styles.Items[0] = Program.T("default"); styles.Items[1] = Program.T("custom"); styles.SelectedIndex = styleIndex;
            fontLabel.Text = Program.T("font"); showSeconds.Text = Program.T("seconds"); languageLabel.Text = Program.T("language");
            preview.Text = Program.T("preview"); install.Text = Program.T("install"); done.Text = Program.T("save"); about.Text = Program.T("about");
            RefreshLanguageChoices();
            UpdateStyleControls();
        }
        private void ShowAbout()
        {
            using (Form dialog = new Form { Text = Program.T("about"), FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(440, 230), BackColor = BackColor, ForeColor = ForeColor, MaximizeBox = false, MinimizeBox = false })
            {
                Label info = new Label { Text = Program.T("aboutBody"), AutoSize = false, Location = new Point(18, 18), Size = new Size(405, 150), ForeColor = ForeColor };
                LinkLabel license = new LinkLabel { Text = "polyformproject.org/licenses/noncommercial/1.0.0", AutoSize = true, Location = new Point(18, 178), LinkColor = Color.LightBlue, BackColor = BackColor };
                license.LinkClicked += delegate { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://polyformproject.org/licenses/noncommercial/1.0.0") { UseShellExecute = true }); };
                dialog.Controls.Add(info); dialog.Controls.Add(license); dialog.ShowDialog(this);
            }
        }
        private void ChooseColor(object sender, EventArgs e)
        {
            using (ColorDialog dialog = new ColorDialog { Color = chosen, FullOpen = true })
                if (dialog.ShowDialog(this) == DialogResult.OK) { chosen = dialog.Color; colorButton.BackColor = chosen; colorButton.ForeColor = Contrast(chosen); }
        }
        private bool Save()
        {
            Program.SaveSettings(chosen, Convert.ToString(fonts.SelectedItem), styles.SelectedIndex == 1 ? "font" : "segments", showSeconds.Checked); return true;
        }
    }

    internal sealed class SaverForm : Form
    {
        private readonly Timer timer = new Timer();
        private readonly string fontName;
        private readonly string style;
        private readonly Color ink;
        private readonly bool showSeconds;
        private readonly bool preview;
        private readonly IntPtr previewParent;
        private GraphicsPath[] digitGlyphs;
        private RectangleF[] digitGlyphBounds;
        private float digitGlyphMaxWidth, digitGlyphMaxHeight;
        private Point firstMouse;
        private bool mouseStarted;

        [DllImport("user32.dll", SetLastError = true)] private static extern IntPtr SetParent(IntPtr child, IntPtr parent);
        [DllImport("user32.dll", EntryPoint = "GetWindowLong", SetLastError = true)] private static extern int GetWindowLong(IntPtr hwnd, int index);
        [DllImport("user32.dll", EntryPoint = "SetWindowLong", SetLastError = true)] private static extern int SetWindowLong(IntPtr hwnd, int index, int value);
        [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr hwnd, out RECT rect);
        [StructLayout(LayoutKind.Sequential)] private struct RECT { public int Left, Top, Right, Bottom; }

        internal SaverForm() : this(IntPtr.Zero) { }
        internal SaverForm(IntPtr parent)
        {
            previewParent = parent; preview = parent != IntPtr.Zero;
            FormBorderStyle = FormBorderStyle.None; BackColor = Color.Black; TopMost = !preview; ShowInTaskbar = false; KeyPreview = true;
            StartPosition = FormStartPosition.Manual; ink = Program.GetColor(); fontName = Program.GetFontName(); style = Program.GetStyle(); showSeconds = Program.GetShowSeconds(); DoubleBuffered = true;
            timer.Interval = 100; timer.Tick += delegate { Invalidate(); };
            Shown += OnSaverShown; MouseMove += OnMouseMove;
            MouseDown += delegate { if (!preview) Close(); }; KeyDown += delegate { if (!preview) Close(); }; Deactivate += delegate { if (!preview) Close(); };
        }
        private void OnSaverShown(object sender, EventArgs e)
        {
            if (preview)
            {
                SetParent(Handle, previewParent); int windowStyle = GetWindowLong(Handle, -16); SetWindowLong(Handle, -16, windowStyle | 0x40000000);
                RECT r; if (GetClientRect(previewParent, out r)) Bounds = new Rectangle(0, 0, r.Right - r.Left, r.Bottom - r.Top);
            }
            else { Bounds = Screen.PrimaryScreen.Bounds; firstMouse = Cursor.Position; mouseStarted = true; Cursor.Hide(); }
            timer.Start();
        }
        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (preview) return; Point current = Cursor.Position;
            if (mouseStarted && (Math.Abs(current.X - firstMouse.X) > 8 || Math.Abs(current.Y - firstMouse.Y) > 8)) Close();
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timer.Stop(); timer.Dispose();
            if (digitGlyphs != null) foreach (GraphicsPath path in digitGlyphs) if (path != null) path.Dispose();
            if (!preview) Cursor.Show(); base.OnFormClosed(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            int digitCount = showSeconds ? 6 : 4, colonCount = showSeconds ? 2 : 1;
            float widthUnits = digitCount * .50f + (digitCount / 2) * .07f + colonCount * (.20f + .24f);
            float previewShiftX = preview ? ClientSize.Width * .095f : 0f;
            float previewWidthRatio = preview ? .78f : .90f;
            float digitH = Math.Min(ClientSize.Height * .66f, ClientSize.Width * previewWidthRatio / widthUnits);
            float digitW = digitH * .50f, innerGap = digitH * .07f, colonW = digitH * .20f, colonSide = digitH * .12f;
            float total = digitW * digitCount + innerGap * (digitCount / 2) + colonCount * (colonW + colonSide * 2);
            float x = (ClientSize.Width - total) / 2f, y = (ClientSize.Height - digitH) / 2f;
            // The Windows screensaver settings thumbnail has asymmetric monitor/bezel insets.
            // Compensate only for its small embedded preview; full-screen output stays centered normally.
            if (preview) { x += previewShiftX; y += ClientSize.Height * .073f; }
            string time = DateTime.Now.ToString(showSeconds ? "HHmmss" : "HHmm");
            for (int i = 0; i < digitCount; i++)
            {
                RectangleF cell = new RectangleF(x, y, digitW, digitH);
                if (style == "segments") DrawSegmentDigit(g, cell, time[i]); else DrawTextDigit(g, cell, time[i]);
                x += digitW;
                if (i == 1 || (showSeconds && i == 3)) { DrawColon(g, x + colonSide, y, colonW, digitH); x += colonSide * 2 + colonW; }
                else if ((i & 1) == 0) x += innerGap;
            }
        }

        private void DrawTextDigit(Graphics g, RectangleF cell, char digit)
        {
            try
            {
                EnsureDigitGlyphs();
                int index = digit - '0';
                if (digitGlyphs == null || index < 0 || index > 9 || digitGlyphs[index] == null) throw new InvalidOperationException("Font glyph unavailable");
                float scale = Math.Min(cell.Height * .80f / digitGlyphMaxHeight, cell.Width * .88f / digitGlyphMaxWidth);
                RectangleF bounds = digitGlyphBounds[index];
                float dx = cell.Left + cell.Width / 2f - (bounds.Left + bounds.Width / 2f) * scale;
                float dy = cell.Top + cell.Height / 2f - (bounds.Top + bounds.Height / 2f) * scale;
                GraphicsState state = g.Save();
                try
                {
                    using (Matrix transform = new Matrix(scale, 0f, 0f, scale, dx, dy))
                    using (SolidBrush brush = new SolidBrush(ink))
                    {
                        g.Transform = transform;
                        g.FillPath(brush, digitGlyphs[index]);
                    }
                }
                finally { g.Restore(state); }
            }
            catch
            {
                float size = cell.Height * .80f;
                using (Font f = new Font(FontFamily.GenericSansSerif, size, FontStyle.Bold, GraphicsUnit.Pixel))
                using (SolidBrush b = new SolidBrush(ink))
                using (StringFormat fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center }) g.DrawString(digit.ToString(), f, b, cell, fmt);
            }
        }

        private void EnsureDigitGlyphs()
        {
            if (digitGlyphs != null) return;
            GraphicsPath[] paths = new GraphicsPath[10];
            RectangleF[] bounds = new RectangleF[10];
            FontFamily family = null;
            try
            {
                try { family = new FontFamily(fontName); }
                catch { family = new FontFamily(FontFamily.GenericSansSerif.Name); }
                int fontStyle = family.IsStyleAvailable(FontStyle.Bold) ? (int)FontStyle.Bold : (int)FontStyle.Regular;
                using (StringFormat format = (StringFormat)StringFormat.GenericTypographic.Clone())
                {
                    for (int i = 0; i < 10; i++)
                    {
                        paths[i] = new GraphicsPath();
                        paths[i].AddString(i.ToString(), family, fontStyle, 1000f, new PointF(0f, 0f), format);
                        bounds[i] = paths[i].GetBounds();
                        digitGlyphMaxWidth = Math.Max(digitGlyphMaxWidth, bounds[i].Width);
                        digitGlyphMaxHeight = Math.Max(digitGlyphMaxHeight, bounds[i].Height);
                    }
                }
                if (digitGlyphMaxWidth <= 0f || digitGlyphMaxHeight <= 0f) throw new InvalidOperationException("Invalid font metrics");
                digitGlyphs = paths; digitGlyphBounds = bounds;
            }
            catch
            {
                foreach (GraphicsPath path in paths) if (path != null) path.Dispose();
                digitGlyphMaxWidth = digitGlyphMaxHeight = 0f;
                digitGlyphs = new GraphicsPath[0]; digitGlyphBounds = new RectangleF[0];
            }
            finally { if (family != null) family.Dispose(); }
        }

        private void DrawSegmentDigit(Graphics g, RectangleF r, char digit)
        {
            if (digit == '1')
            {
                float oneWidth = r.Height * .125f;
                float oneX = r.Left + (r.Width - oneWidth) / 2f;
                float seam = r.Height * .018f;
                using (SolidBrush oneBrush = new SolidBrush(ink))
                {
                    FillVertical(g, oneBrush, oneX, r.Top, r.Height / 2f - seam, oneWidth, oneWidth * .42f);
                    FillVertical(g, oneBrush, oneX, r.Top + r.Height / 2f + seam, r.Height / 2f - seam, oneWidth, oneWidth * .42f);
                }
                return;
            }
            int mask = SegmentMask(digit);
            float t = r.Height * .105f, inset = t * .55f, mid = r.Top + r.Height / 2f, bevel = t * .42f, centerGap = r.Height * .018f;
            float topInset = (mask & 0x01) != 0 ? inset : 0f;
            float bottomInset = (mask & 0x08) != 0 ? inset : 0f;
            using (SolidBrush brush = new SolidBrush(ink))
            {
                if ((mask & 0x01) != 0) FillHorizontal(g, brush, r.Left + inset, r.Top, r.Width - inset * 2f, t, bevel);
                if ((mask & 0x02) != 0) FillVertical(g, brush, r.Right - t, r.Top + topInset, mid - r.Top - topInset - centerGap, t, bevel);
                if ((mask & 0x04) != 0) FillVertical(g, brush, r.Right - t, mid + centerGap, r.Bottom - mid - bottomInset - centerGap, t, bevel);
                if ((mask & 0x08) != 0) FillHorizontal(g, brush, r.Left + inset, r.Bottom - t, r.Width - inset * 2f, t, bevel);
                if ((mask & 0x10) != 0) FillVertical(g, brush, r.Left, mid + centerGap, r.Bottom - mid - bottomInset - centerGap, t, bevel);
                if ((mask & 0x20) != 0) FillVertical(g, brush, r.Left, r.Top + topInset, mid - r.Top - topInset - centerGap, t, bevel);
                if ((mask & 0x40) != 0) FillHorizontal(g, brush, r.Left + inset, mid - t / 2f, r.Width - inset * 2f, t, bevel);
            }
        }

        private static int SegmentMask(char digit)
        {
            switch (digit)
            {
                case '0': return 0x3f; case '1': return 0x06; case '2': return 0x5b;
                case '3': return 0x4f; case '4': return 0x66; case '5': return 0x6d;
                case '6': return 0x7d; case '7': return 0x07; case '8': return 0x7f;
                case '9': return 0x6f; default: return 0;
            }
        }

        private static void FillHorizontal(Graphics g, Brush brush, float x, float y, float w, float h, float bevel)
        {
            PointF[] points = { new PointF(x + bevel, y), new PointF(x + w - bevel, y), new PointF(x + w, y + h / 2f), new PointF(x + w - bevel, y + h), new PointF(x + bevel, y + h), new PointF(x, y + h / 2f) };
            g.FillPolygon(brush, points);
        }
        private static void FillVertical(Graphics g, Brush brush, float x, float y, float h, float w, float bevel)
        {
            PointF[] points = { new PointF(x + w / 2f, y), new PointF(x + w, y + bevel), new PointF(x + w, y + h - bevel), new PointF(x + w / 2f, y + h), new PointF(x, y + h - bevel), new PointF(x, y + bevel) };
            g.FillPolygon(brush, points);
        }
        private void DrawColon(Graphics g, float x, float y, float w, float h)
        {
            if (!showSeconds && (DateTime.Now.Second & 1) != 0) return;
            float d = h * .075f, cx = x + w / 2f;
            using (SolidBrush b = new SolidBrush(ink))
            {
                g.FillEllipse(b, cx - d / 2f, y + h * .38f - d / 2f, d, d);
                g.FillEllipse(b, cx - d / 2f, y + h * .62f - d / 2f, d, d);
            }
        }
    }
}
