# رزومه‌ی جواد باقری (Blazor WebAssembly)

رزومه‌ی شخصی به‌صورت یک PWA با Blazor WebAssembly و .NET 10؛ سه‌زبانه (English / Deutsch / فارسی با RTL کامل)، تم تاریک و روشن، و قابل استفاده در حالت Offline.

نسخه‌ی منتشرشده: <https://koorshashirazi.github.io/MyResume/>

---

## اجرا روی سیستم

پیش‌نیاز: .NET SDK 10.0

```bash
dotnet run --project PersianCat.Resume
```

سپس <http://localhost:5055> را باز کنید. در حالت Development، Service Worker هیچ چیزی را Cache نمی‌کند تا تغییرات فورا دیده شوند.

## ساختار پروژه

```
PersianCat.Resume/
├─ Components/
│  ├─ Sections/   Hero, About, Specializations, Skills, Experience, Roadmap, Contact
│  └─ Shared/     Icon, SectionHeader, SkillBar, PriorityBadge, Timeline(Item),
│                 SocialLinks, ToastHost, ThemeToggle, LanguageSwitcher, AnalyticsTracker
├─ Layout/        MainLayout, SiteHeader (Scroll-spy + منوی موبایل), SiteFooter
├─ Localization/  JsonStringLocalizer, LocalizedDataAnnotationsValidator, CultureFormat
├─ Models/        ResumeData (مدل‌های داده) + ResumeJsonContext (Source-generated JSON)
├─ Services/      BrowserInterop, LanguageService, ThemeService, ToastService,
│                 AnalyticsService, ResumeDataService, TimeOnPageTracker
└─ wwwroot/
   ├─ data/resume.json        ساختار رزومه (مشترک بین زبان‌ها)
   ├─ Resources/{culture}.json تمام متن‌ها برای هر زبان
   ├─ css/  tokens.css (رنگ‌ها و متغیرها) · base.css · print.css
   ├─ js/site.js               Interop سبک (تم، زبان، Scroll-spy، انیمیشن، GA)
   ├─ fonts/                   Inter و Vazirmatn (محلی، woff2)
   └─ service-worker(.published).js · manifest.json · 404.html
```

## ویرایش محتوا

- **متن‌ها:** فقط در `wwwroot/Resources/en-US.json`، `de-DE.json` و `fa-IR.json`. هر کلید باید در هر سه فایل وجود داشته باشد.
- **ساختار:** در `wwwroot/data/resume.json`. مقادیر متنی آن «کلید» هستند، نه متن نهایی. برای مثال، یک مهارت جدید در Roadmap:

  ```json
  { "title": "Blazor", "details": "BlazorDetails", "level": "AdvancedLevel", "priority": "Must" }
  ```

  و سپس کلیدهای `Blazor` و `BlazorDetails` را به هر سه فایل زبان اضافه کنید. مقدار `priority` یکی از `Must`، `Good` یا `Optional` است.
- **سوابق کاری:** فیلدهای `company` و `period` در بخش `experience` فعلا خالی‌اند و در صورت پر شدن نمایش داده می‌شوند.
- **سن:** از `profile.birthDate` به‌صورت خودکار محاسبه می‌شود. **آدرس** از کلید `AddressValue` می‌آید.
- **Google Analytics:** Measurement ID در `wwwroot/appsettings.json` است.

## Publish

```bash
dotnet publish PersianCat.Resume -c Release -o output
```

بعد از Publish، Target ‏`SetGitHubPagesBasePath` (در `PersianCat.Resume.csproj`) این کارها را انجام می‌دهد:

- مقدار `<base href>` را در `index.html` و `404.html` روی `/MyResume/` می‌گذارد.
- فایل `.nojekyll` را می‌سازد.
- نسخه‌های فشرده‌ی کهنه‌ی HTML را حذف می‌کند.

برای انتشار روی ریشه‌ی یک دامنه:

```bash
dotnet publish PersianCat.Resume -c Release -o output -p:SiteBasePath=/
```

برای تست نسخه‌ی Publish زیر همان مسیر GitHub Pages:

```bash
mkdir -p output/pages-root && cp -r output/wwwroot output/pages-root/MyResume
python3 -m http.server 5080 --directory output/pages-root
```

سپس <http://localhost:5080/MyResume/> را باز کنید. برای تست Offline، سرور را متوقف و صفحه را Reload کنید.

## Deploy روی GitHub Pages

Workflow ‏`.github/workflows/deploy.yml` با هر push روی `main` این مراحل را اجرا می‌کند:

1. Build و Publish
2. بررسی خروجی (base href، `.nojekyll`، manifest سرویس‌ورکر)
3. همگام‌سازی خروجی با ریپوی `koorshashirazi/MyResume`

در ریپوی MyResume، همان Workflow موجود (`static.yml`) سایت را روی Pages منتشر می‌کند.

**تنظیم یک‌باره:**

```bash
ssh-keygen -t ed25519 -C "deploy MyResume" -f myresume_deploy -N ""
```

1. در ریپوی **MyResume** به Settings → Deploy keys بروید و محتوای `myresume_deploy.pub` را با تیک «Allow write access» اضافه کنید.
2. در **این ریپو** به Settings → Secrets and variables → Actions بروید و یک Secret با نام `MYRESUME_DEPLOY_KEY` بسازید که مقدارش محتوای `myresume_deploy` باشد.
3. فایل‌های کلید را از سیستم حذف کنید.

## تست‌ها

```bash
dotnet build PersianCat.sln
dotnet test PersianCat.E2E.Tests   # Playwright + Testcontainers؛ به Docker نیاز دارد
```

## حجم نسخه‌ی منتشرشده (.NET 10، Trimmed)

| | حجم |
|---|---|
| کل فایل‌ها (بدون نسخه‌های فشرده) | ‎9.6 MB (نسخه‌ی قبلی: ‎15.9 MB) |
| Assetهای خود سایت (CSS، JS، فونت، تصویر، JSON) | ‎330 KB |
| دانلود اولیه با Brotli (تخمینی) | ‎2.9 MB |

AOT عمدا خاموش است چون حجم دانلود را برای یک صفحه‌ی ایستا چند برابر می‌کند. دیتای کامل ICU هم نگه داشته شده تا تغییر زبان به فارسی بدون دانلود دوباره کار کند.

## مجوز

کد: MIT (فایل `LICENSE`). فونت‌ها: SIL Open Font License (فایل‌های `wwwroot/fonts/LICENSE-*.txt`).
