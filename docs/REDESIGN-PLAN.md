# طرح بازطراحی و رفع باگ PersianCat.Resume

> وضعیت: **پیش‌نویس، در انتظار تایید** (۲۰۲۶-۱۲-۱۲)

## ۰. خلاصه‌ی وضعیت فعلی

| مورد | وضعیت |
|---|---|
| ریپوی سورس | `koorshashirazi/PersinanCat.Resume` (همین پوشه). ریپوی `MyResume` فقط **خروجی Publish** را نگه می‌دارد |
| روش Deploy | Nuke (`build/Build.cs`) خروجی را در `output/` می‌سازد. آن خروجی دستی در ریپوی `MyResume` کپی می‌شود و `static.yml` همان را بدون Build روی Pages می‌برد |
| .NET | `net10.0` (تغییر Commit‌نشده) ولی پکیج‌های `Microsoft.AspNetCore.Components.WebAssembly*` روی `9.0.1` هستند. روی این ماشین فقط SDK 10.0.405 نصب است |
| UI | Bootstrap 5 + AOS + Masonry + BigPicture + PureCounter + FontAwesome (حدود ۲.۲ مگابایت) + Google Fonts از CDN |
| Componentها | Header، HeaderNav، About، Specializations، Skills، Experience، Roadmap (۲۱ کیلوبایت Markup هاردکد)، Contact، Footer، Toast، ThemeSwitcher، LanguageSwitcher، ScrollTop، SocialNav، AnalyticsTracker |
| سرویس‌ها | LanguageService، ThemeService، ToastService، GoogleAnalyticsService، TimeOnPageTracker، OfflineDataService، NetworkService، UrlChangeMonitor، Initializer، JavaScriptInterop |
| بومی‌سازی | JSON تخت در `wwwroot/Resources/{en-US,de-DE,fa-IR}.json` با `JsonStringLocalizer` سفارشی. تعداد کلیدها برابر نیست: en=288، de=263، fa=255 |

## ۱. علت خرابی روی GitHub Pages (تاییدشده روی سایت زنده)

| # | مشکل | ریشه | راه‌حل |
|---|---|---|---|
| 1 | **همه‌ی Assetها 404 می‌شوند** | `index.html` منتشرشده `<base href="/MyResume" />` **بدون `/` پایانی** دارد، پس `./_framework/blazor.webassembly.js` به `/_framework/...` می‌رود (404 تاییدشده) و همین برای css/js هم پیش می‌آید | `<base href="/MyResume/" />` که در Publish و از طریق MSBuild خودکار تزریق شود (سورس محلی همان `/` بماند) |
| 2 | Routing عمیق / Refresh | `404.html` فقط کپی قدیمی `index.html` است، با `base="/"` و مسیر `./scripts/...` که وجود ندارد. اسکریپت Redirect برای SPA ندارد | `404.html` استاندارد SPA (الگوی rafgraph) به‌همراه اسکریپت بازیابی مسیر در `index.html` |
| 3 | Service Worker نصب نمی‌شود | `service-worker.js` دستی است: مسیرهای مطلق `/_framework/...`، فایل‌های ناموجود (`dotnet.wasm`، `css/bootstrap/...`، `js/aos.js`، Globهای `**/*.png`). `cache.addAll` با اولین 404 کل نصب را رد می‌کند. همچنین Register هم نمی‌شود | استفاده از PWA استاندارد Blazor: `ServiceWorkerAssetsManifest` + `service-worker.published.js` با Cache نسخه‌دار و Navigation fallback |
| 4 | `manifest.json` | `start_url: "/"` و `scope` ندارد، پس روی `/MyResume/` نصب PWA اشتباه می‌شود | `start_url: "./"` و `scope: "./"` و رنگ‌های تم جدید |
| 5 | `CNAME` = `www.koorsha.com` | داخل `wwwroot` است و با هر Publish کپی می‌شود. اگر به Pages برسد سایت را به دامنه‌ای می‌برد که پاسخ نمی‌دهد (curl → 000) | بسته به تصمیم شما حذف یا شرطی شود (سوال ۱) |
| 6 | ناسازگاری نسخه | `net10.0` با پکیج‌های 9.0.1 | ارتقای پکیج‌ها به 10.0.x و حذف `BlazorLinkOnBuild` منسوخ |
| 7 | دو Measurement ID | `index.html` مقدار `G-D1E4WT8H1B` دارد و `GoogleAnalyticsService` مقدار `G-VRSSE3SHWF` | یک ID واحد در `appsettings.json` (سوال ۲) |
| 8 | Workflow | Build داخل CI انجام نمی‌شود. خروجی دستی کپی می‌شود و `*.br/*.gz` و Assetهای قدیمی می‌مانند | Workflow جدید در همین ریپو: `dotnet publish` → اصلاح base → `.nojekyll` + `404.html` → Deploy (سوال ۳) |
| 9 | بارگذاری بلاک‌کننده | gtag، Google Fonts و ۹ کتابخانه‌ی JS همگام بارگذاری می‌شوند | حذف وابستگی‌ها، فونت محلی، و gtag به‌صورت `async` از طریق Service |

## ۲. سیستم طراحی

- `wwwroot/css/tokens.css`: همه‌ی رنگ‌ها، فاصله‌ها، شعاع‌ها و سایه‌ها به‌صورت CSS variable. `[data-theme=dark]` پیش‌فرض و `[data-theme=light]` با کنتراست AA (مثلا accent روشن `#4d7c0f` روی `#f7f8fa`)
- `wwwroot/css/base.css`: Reset، تایپوگرافی، Focus ring، Skip-link، `prefers-reduced-motion`، کلاس‌های Utility کم
- `wwwroot/css/print.css`: یک‌ستونه، بدون Nav/فرم/Toast، رنگ سیاه روی سفید، نمایش URL لینک‌ها
- استایل هر Component در `.razor.css` (CSS Isolation)
- **Bootstrap، AOS، Masonry، BigPicture، PureCounter و FontAwesome حذف می‌شوند.** آیکون‌ها به‌صورت SVG inline در یک Component به نام `Icon`
- فونت‌ها: Inter و Vazirmatn (woff2، Subset، با `font-display: swap`) در `wwwroot/fonts`
- تم بدون Flash: اسکریپت کوچک inline در `<head>` که پیش از رندر، `data-theme` و `dir`/`lang` را از localStorage تنظیم می‌کند
- Animation: فقط IntersectionObserver سبک (`reveal.js`، حدود ۱ کیلوبایت) که با Reduced motion خاموش می‌شود

## ۳. ساختار پوشه‌ها و Componentها

```
PersianCat.Resume/
├─ Models/            ← رکوردهای strongly-typed: ResumeData, Profile, Specialization, Skill,
│                       ExperienceItem, RoadmapTrack, RoadmapNode, Priority(enum), ContactInfo
├─ Services/
│  ├─ ResumeDataService.cs   ← خواندن wwwroot/data/resume.{lang}.json (جدید)
│  ├─ LanguageService.cs     ← تغییر زبان بدون Reload (حذف NavigationManager.Refresh)
│  ├─ ThemeService.cs, ToastService.cs (+ مدت، صف، Dismiss), AnalyticsService.cs
│  └─ ScrollSpyService.cs    ← Interop با IntersectionObserver
├─ Components/
│  ├─ Shared/   SectionHeader, Card, Chip, SkillBar, PriorityBadge, Icon, Timeline, TimelineItem,
│  │            ToastHost, SkipLink, LanguageSwitcher, ThemeToggle
│  ├─ Layout/   SiteHeader (sticky+blur+mobile menu+scroll-spy), SiteFooter
│  └─ Sections/ Hero, About, Specializations, Skills, Experience, Roadmap, Contact
├─ wwwroot/
│  ├─ data/        resume.en-US.json, resume.de-DE.json, resume.fa-IR.json  (داده‌ی ساخت‌یافته)
│  ├─ Resources/   *.json  (فقط رشته‌های UI: برچسب‌ها، پیام‌ها، اعتبارسنجی)
│  ├─ css/ fonts/ js/ images/ (webp/svg)
│  ├─ service-worker.js / service-worker.published.js
│  └─ 404.html, .nojekyll, manifest.webmanifest
.github/workflows/deploy.yml
README.md (فارسی)
```

**تصمیم داده:** محتوای رزومه (لیست مهارت‌ها، درصدها، تجربه‌ها، Roadmap با ده‌ها گره) از Markup هاردکد به JSON ساخت‌یافته برای هر زبان منتقل می‌شود. رشته‌های UI در JSONهای فعلی `Resources` می‌مانند. کلیدهای موجود حفظ و مهاجرت داده می‌شوند و کلیدهای جاافتاده‌ی de/fa پر می‌شوند (با علامت‌گذاری برای بازبینی شما).

## ۴. بخش‌ها و الگوی نمایش

| بخش | الگو | دلیل |
|---|---|---|
| Header | Navbar چسبان با blur، Scroll-spy، منوی کشویی موبایل | ناوبری همیشه در دسترس است بی‌آنکه محتوا را بپوشاند. Scroll-spy جای کاربر را در صفحه‌ی بلند نشان می‌دهد |
| Hero | دوستونه: عنوان و خلاصه و CTA در یک ستون، کارت پروفایل در ستون دیگر (در موبایل زیر هم) | در ۵ ثانیه‌ی اول «چه کسی، چه نقشی، تماس» را می‌رساند |
| About | متن دوستونه + کارت آمار/شعار + تحصیلات | متن بلند خواناتر است و کارت آمار برای اسکن سریع مناسب است |
| Specializations | Grid کارتی 4/2/1 با آیکون | آیتم‌های هم‌وزن و موازی، پس Grid برای مقایسه بهترین است |
| Skills | SkillBar برای مهارت‌های اصلی + Chip برای تکنولوژی‌ها | درصد را فقط برای چند حوزه‌ی کلان نشان می‌دهیم و جزئیات را به‌صورت Chip، تا عدد کاذب برای هر ابزار ساخته نشود |
| Experience | Timeline عمودی با کارت | ترتیب زمانی، مهم‌ترین بُعد این بخش است |
| Roadmap | Trackهای افقی با گره‌های رنگی بر اساس اولویت + Legend + Timeline آینده (3/6/9/12 ماه). در موبایل لیست عمودی | ساختار شاخه‌ای «مسیر یادگیری» را مثل Template نشان می‌دهد و رنگ اولویت را بدون متن اضافه می‌رساند |
| Contact | دو ستون: اطلاعات تماس و فرم با `EditForm` + DataAnnotations بومی‌سازی‌شده + Toast | الگوی آشنا، اعتبارسنجی در سمت کلاینت |
| Footer | برند، سال پویا، بازگشت به بالا | ساده |

## ۵. ترتیب Commitها (هرکدام با Build سبز)

1. `fix(build)`: ارتقای پکیج‌ها به .NET 10 و Build تمیز
2. `fix(pages)`: base href هنگام Publish، 404.html از نوع SPA، .nojekyll، manifest، تصمیم CNAME
3. `feat(pwa)`: Service Worker استاندارد Blazor + تست Offline
4. `ci`: Workflow برای Build و Deploy
5. `feat(design)`: tokens، base، print، فونت‌های محلی، اسکریپت ضد Flash تم
6. `refactor(data)`: مدل‌ها + ResumeDataService + JSONهای داده + پرکردن کلیدهای جاافتاده
7. `feat(ui)`: Componentهای مشترک
8. `feat(ui)`: Header/Hero/About → Specializations/Skills → Experience → Roadmap → Contact/Footer (هر بخش یک Commit)
9. `refactor`: حذف Bootstrap/JSهای قدیمی، Analytics و Toast بازنویسی‌شده
10. `test`: به‌روزرسانی E2E (SpecFlow/Selenium) با Selectorهای جدید
11. `docs`: README فارسی + گزارش حجم Publish

## ۶. تست نهایی
سه زبان (شامل RTL)، دو تم، Offline (DevTools → Offline + Reload)، عرض‌های 360/768/1280، اجرای `output/wwwroot` روی یک سرور محلی زیر مسیر `/MyResume/`، Lighthouse (Performance/A11y/SEO/PWA)، و پیش‌نمایش چاپ.

## ۷. تصمیم‌های گرفته‌شده (۲۰۲۶-۱۲-۱۲)
1. **مقصد Deploy:** `https://koorshashirazi.github.io/MyResume/`. در Publish مقدار `base href="/MyResume/"` تنظیم و `CNAME` از خروجی حذف می‌شود.
2. **Measurement ID:** `G-D1E4WT8H1B`. مقدار `G-VRSSE3SHWF` حذف می‌شود.
3. **CI:** Workflow در همین ریپو Build می‌کند و خروجی را در شاخه‌ی `main` ریپوی `MyResume` پوش می‌کند. Secret لازم: `MYRESUME_DEPLOY_KEY` (Deploy key با دسترسی نوشتن روی MyResume). همان `static.yml` موجود در MyResume کار Deploy به Pages را انجام می‌دهد.
4. **Experience:** متن Template در هر سه زبان، با فیلدهای خالی `company`/`period` در JSON که بعدا پر می‌شوند. **فرم تماس:** `mailto:`.
