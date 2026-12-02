<div align="center">

# ◈ MyUniqueBrowser

**متصفح ويب حديث لسطح المكتب على Windows 10/11 مبني بـ C# (.NET 8)، WPF، و CefSharp (x64) بتصميم زجاجي (Glassmorphism).**

[![.NET 8](https://img.shields.io/badge/.NET-8.0%20Windows-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![WPF](https://img.shields.io/badge/UI-WPF%20Glassmorphism-0078D4?style=for-the-badge&logo=windows)](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/)
[![CefSharp](https://img.shields.io/badge/Engine-CefSharp%20x64-4285F4?style=for-the-badge&logo=googlechrome)](https://cefsharp.github.io/)

</div>

---

## 📸 لقطات الشاشة (Screenshots)

> أضف لقطات الشاشة الخاصة بك داخل مجلد `screenshots/` لعرضها هنا:

| الوضع الداكن (Dark Glass) | الوضع الفاتح (Light Glass) |
| :---: | :---: |
| ![Dark Mode](screenshots/dark-mode.png) | ![Light Mode](screenshots/light-mode.png) |

---

## ✨ المميزات الرئيسية

- 🎨 **واجهة زجاجية (Glassmorphism)** مع ثيم داكن وفاتح قياسيين (`DarkTheme.xaml` / `LightTheme.xaml`) وقابلية التبديل الفوري.
- 🗂️ **نظام تبويبات متكامل:** عرض أيقونة الموقع (`Favicon`)، عنوان الصفحة، مؤشر التحميل، تمرير أفقي سلس، وإعادة فتح آخر تبويب مغلق (`Ctrl+Shift+T`).
- 🔍 **شريط عنوان ذكي (Smart Omnibox):** يميّز تلقائياً بين الروابط المباشرة وعبارات البحث، مع مؤشر أمان `HTTPS` وزر النجمة السريع للمفضلة.
- 📚 **لوحة جانبية زجاجية:** إدارة **المفضلة (Bookmarks)**، **السجل (History)** مع البحث والمسح، و**التنزيلات (Downloads)** لحظياً.
- ⚡ **إدارة نظيفة للذاكرة و CEF:** تحرير مثيل `ChromiumWebBrowser` فور إغلاق التبويب، ومعالجة `target="_blank"` لفتحها في تبويب جديد.

---

<details>
<summary>⌨️ <b>اختصارات لوحة المفاتيح (اضغط للعرض)</b></summary>

| الاختصار | الوظيفة |
| :--- | :--- |
| `Ctrl + T` | فتح تبويب جديد |
| `Ctrl + W` | إغلاق التبويب الحالي |
| `Ctrl + Shift + T` | إعادة فتح آخر تبويب مغلق |
| `Ctrl + L` أو `F6` | التركيز على شريط العنوان وتحديد النص |
| `Ctrl + R` أو `F5` | تحديث الصفحة / إيقاف التحميل |
| `Alt + Left` / `Alt + Right` | الرجوع / التقدم |

</details>

<details>
<summary>🏗️ <b>البنية المعمارية للمشروع (اضغط للعرض)</b></summary>

```mermaid
flowchart LR
    UI["MainWindow.xaml (Glass UI)"] --> VM["MainViewModel"]
    VM --> Models["Models (Tab, Bookmark, History, Download)"]
    VM --> Storage["StorageService (JSON)"]
    UI --> Handlers["CefSharp Handlers (LifeSpan & Download)"]
```

</details>

---

## 🚀 التشغيل والبناء (VS Code / PowerShell)

```powershell
git clone https://github.com/YOUR_USERNAME/MyUniqueBrowser.git
cd MyUniqueBrowser
dotnet restore
dotnet run -r win-x64
```

لإصدار نسخة `.exe`:

```powershell
dotnet publish -c Release -r win-x64 --self-contained false
```
