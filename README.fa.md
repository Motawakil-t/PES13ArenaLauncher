# PES13 Arena Launcher

لانچر مستقل و غیررسمی برای Pro Evolution Soccer 2013. این پروژه محصول Konami یا ThirteenServer نیست.

## وضعیت این نسخه

این بسته یک پروژه تازه WPF است. سورس‌های قبلی در آن استفاده نشده‌اند.

### امکانات پیاده‌سازی‌شده در سورس

- پنجره Native ویندوز با پوسته اختصاصی و نوار عنوان سفارشی.
- داشبورد فارسی دری با چیدمان RTL.
- پوسته روشن و تاریک با ذخیره انتخاب کاربر.
- تغییر زبان دری و انگلیسی با تغییر جهت کل رابط.
- فونت Vazirmatn Bold به‌صورت Resource داخل برنامه.
- انتخاب فایل `pes2013.exe` و ذخیره مسیر نصب.
- تلاش برای شناسایی بازی از مسیرهای شناخته‌شده و Registry.
- فعال‌شدن دکمه اجرا فقط بعد از پیدا شدن فایل اجرایی.
- اجرای فایل اصلی با Working Directory پوشه بازی، بدون ویرایش فایل بازی.
- بررسی فقط‌خواندنی Hosts ویندوز.
- ذخیره تنظیمات در `%LOCALAPPDATA%\PES13Arena`.
- ثبت خطاها در `%LOCALAPPDATA%\PES13Arena\Logs`.
- آیکون ICO و دارایی‌های گرافیکی داخل پروژه.

### عمداً فعال نشده‌اند

- نصب Patch 1.04: هنوز منبع رسمی دانلود و SHA256 قابل اتکا در اختیار پروژه نیست. دکمه نصب غیرفعال می‌ماند.
- وضعیت زنده ThirteenServer: نشانی رسمی API یا Health Check مشخص نشده است. برنامه وضعیت آنلاین یا آفلاین جعل نمی‌کند.
- وب‌سایت رسمی: نشانی تأییدشده ارائه نشده است.
- بررسی آپدیت لانچر: Feed انتشار و امضای دیجیتال هنوز تعریف نشده است.

این موارد تا زمان داشتن منبع معتبر، فقط وضعیت توضیحی دارند.

## نیازمندی ساخت

- Windows 10 نسخه 22H2 یا Windows 11، x64.
- برای ساخت: Visual Studio 2022 با workload مربوط به .NET Desktop Development، .NET Framework 4.8 Developer Pack و .NET SDK.
- برای اجرا: .NET Framework 4.8 لازم است. Windows 10 نسخه 22H2 آن را به‌صورت پیش‌فرض دارد و Windows 11 نیز نسخه جدیدتر و سازگار آن را شامل می‌شود.


## ساخت EXE بدون نصب Visual Studio در لپ‌تاپ (ساخت ابری)

اگر نمی‌خواهی Visual Studio یا Build Tools را دانلود کنی، از GitHub Actions استفاده کن. فقط سورس پروژه را در یک مخزن GitHub قرار بده؛ فایل workflow داخل `.github/workflows/windows-build.yml` روی سرور Windows مایکروسافت پروژه را می‌سازد و خروجی را به‌صورت Artifact می‌دهد.

1. یک مخزن جدید در GitHub بساز.
2. محتوای همین پوشه پروژه را در مخزن آپلود کن. فایل `.github/workflows/windows-build.yml` را نیز حتماً اضافه کن.
3. پس از Push، در مخزن به زبانه **Actions** برو و Workflow با نام **Build PES13 Arena Launcher (Windows)** را باز کن.
4. اجرای سبز و موفق را باز کن، از بخش **Artifacts** فایل `PES13Arena-Launcher-Windows-x64` را دریافت کن.
5. ZIP را Extract کن و `PES13Arena.Launcher.exe` را اجرا کن. فایل `SHA256SUMS.txt` هش فایل EXE را دارد.

این روش به نصب Visual Studio روی لپ‌تاپ تو نیاز ندارد. برای مخزن خصوصی ممکن است محدودیت دقیقه‌های رایگان GitHub Actions اعمال شود؛ مخزن عمومی معمولاً گزینه ساده‌تری برای Build عمومی است. تا وقتی Workflow واقعاً موفق نشود، وجود EXE را تضمین‌شده فرض نکن.

## ساخت در Visual Studio

1. فایل `PES13Arena.sln` را باز کن.
2. Configuration را روی `Release` و Platform را روی `Any CPU` بگذار. پروژه خودش برای x64 تنظیم شده است.
3. Restore NuGet را اجرا کن. پروژه به پکیج ثالثی نیاز ندارد.
4. Build را اجرا کن.

## ساخت با PowerShell

در پوشه اصلی پروژه اجرا کن:

```powershell
.\scripts\build.ps1 -Configuration Release
```

## ساخت نسخه Portable

این دستور را روی Windows اجرا کن:

```powershell
.\scripts\publish.ps1
```

خروجی در `artifacts\portable` قرار می‌گیرد. خروجی یک پوشه Portable شامل EXE و فایل‌های وابسته است. چون پروژه برای .NET Framework 4.8 ساخته می‌شود، Runtime از خود ویندوز تأمین می‌شود و داخل EXE ادغام نمی‌شود. ساخت واقعی باید روی Windows انجام شود.

## ساخت SHA256

پس از Publish:

```powershell
.\scripts\hash.ps1
```

خروجی در `artifacts\portable\SHA256SUMS.txt` ذخیره می‌شود.

## فونت

فایل ورودی `Vazirmatn-Bold.woff2` بود. برای سازگاری با WPF به TTF تبدیل و در `Assets/Fonts` بسته‌بندی شد. گلیف‌ها عمداً تغییر داده نشدند. مجوز SIL Open Font License 1.1 در کنار فونت قرار دارد.

## تنظیمات و گزارش‌ها

```text
%LOCALAPPDATA%\PES13Arena\settings.json
%LOCALAPPDATA%\PES13Arena\Logs\launcher.log
```

## نکات امنیتی

- لانچر با سطح دسترسی عادی اجرا می‌شود، نه Administrator.
- فایل بازی را تغییر نمی‌دهد.
- فایل Hosts را فقط می‌خواند.
- Patch ناشناخته را دانلود یا نصب نمی‌کند.
- مسیر و تنظیمات فقط در پروفایل محلی کاربر ذخیره می‌شود.
- هیچ تنظیمی از SmartScreen یا Windows Defender دست‌کاری نمی‌شود.

## تست

در محیط ساخت فعلی امکان اجرای Windows و WPF وجود ندارد. بنابراین Build ویندوز، اجرای EXE، تست بصری Themeها، مصرف RAM/CPU و تست واقعی روی Dell Latitude E5440 تأیید نشده‌اند. این موارد باید پس از Build روی Windows ثبت شوند.
