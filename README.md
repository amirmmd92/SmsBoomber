# Deep Space / Liquid Obsidian — .NET MAUI UI Shell

A dark-mode, depth-layered **.NET 9 MAUI** UI shell built with **SkiaSharp**, **CommunityToolkit.Mvvm**, and **CommunityToolkit.Maui** using compiled bindings and reusable custom controls.

## Highlights

- **Depth-layered dark UI** (`Colors.xaml`, `Effects.xaml`, `Styles.xaml`) with color tokens, specular gradients, and dual-layer shadows.
- **Reusable controls** in `Controls/`:
  - `DepthBackground` — Layered ambient background rendered with SkiaSharp.
  - `GlassCard` — Glassmorphic container card.
  - `NeonButton` & `GhostButton` — Primary and secondary interactive button styles.
  - `StatusPill` — Compact status indicator pill.
- **MVVM architecture** with `CommunityToolkit.Mvvm`, compiled bindings, input validation, and cancellation-friendly async state management.
- **Responsive layout** (`MainPage.xaml`) with safe-area handling and staggered entrance animations.

## Technologies

- .NET 9 & .NET MAUI
- C#
- SkiaSharp (`SkiaSharp.Views.Maui.Controls`)
- CommunityToolkit.Mvvm
- CommunityToolkit.Maui

# SmsBoomber

A private .NET MAUI tool that sends repeated SMS messages using external websites' SMS gateways.

## ⚙️ How it works

The app sends HTTP POST requests to online services (like login/signup/reset forms) that trigger SMS messages to a target phone number.

## ❗ Disclaimer

This project is for **educational and testing purposes only**.  
Using it to harm others or for illegal activity is **strongly discouraged** and may have consequences.

## 🛠 Technologies

- .NET 8
- MAUI
- C#
- HttpClient

---

# طراحی رابط کاربری Deep Space / Liquid Obsidian — .NET MAUI

یک قالب رابط کاربری تیره و لایه‌بندی‌شده با **.NET 9 MAUI** که با استفاده از **SkiaSharp**، **CommunityToolkit.Mvvm** و **CommunityToolkit.Maui** و کنترل‌های قابل استفاده مجدد طراحی شده است.

## ویژگی‌های طراحی

- **سیستم طراحی تیره و چندلایه** (`Colors.xaml`، `Effects.xaml`، `Styles.xaml`) شامل توکن‌های رنگ، گرادیانت‌ها و سایه‌های دو‌لایه.
- **کنترل‌های اختصاصی و قابل استفاده مجدد** در پوشه `Controls/`:
  - `DepthBackground` — پس‌زمینه عمق‌دار با SkiaSharp
  - `GlassCard` — کارت نیمه‌شفاف (Glassmorphism)
  - `NeonButton` و `GhostButton` — دکمه‌های اصلی و ثانویه
  - `StatusPill` — نشانگر وضعیت
- **معماری MVVM** با `CommunityToolkit.Mvvm`، بایندینگ کامپایل‌شده و مدیریت وضعیت عملیات ناهمزمان.
- **چیدمان واکنش‌گرا** (`MainPage.xaml`) با پشتیبانی از `safe-area` و انیمیشن‌های ورود.

## تکنولوژی‌ها

- .NET 9 و .NET MAUI
- C#
- SkiaSharp
- CommunityToolkit.Mvvm
- CommunityToolkit.Maui


# SmsBoomber

یک ابزار خصوصی نوشته‌شده با .NET MAUI که با ارسال درخواست‌های POST به وب‌سایت‌های مختلف، باعث ارسال پیامک‌های تکراری به شماره هدف می‌شود.

## ⚙️ نحوه عملکرد

این اپلیکیشن درخواست‌های HTTP POST به سرویس‌های آنلاین (مثل فرم ثبت‌نام، ورود یا بازیابی رمز عبور) ارسال می‌کند.  
در نتیجه این سرویس‌ها پیامک‌هایی را به شماره تلفن وارد شده ارسال می‌کنند.  
این ابزار برای ارسال به شماره‌های **ایرانی** تست شده و قابل استفاده است.

## ❗ هشدار قانونی

این پروژه صرفاً برای **اهداف آموزشی و تستی** ساخته شده است.  
استفاده از آن برای آسیب رساندن به دیگران یا اقدامات غیرقانونی **به‌شدت منع شده** و ممکن است عواقب قانونی داشته باشد.

## 🛠 تکنولوژی‌های استفاده‌شده

- .NET 8  
- MAUI  
- C#  
- HttpClient  