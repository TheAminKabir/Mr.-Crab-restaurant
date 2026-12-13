# KRUSTY RUSH — Design & Development Specification
نسخه: 1.0 | وضعیت: مرجع پیاده‌سازی | عنوان کاری: **Krusty Rush**

## هدف این بسته
این پوشه مرجع واحد طراحی و پیاده‌سازی بازی است. Codex باید قبل از نوشتن کد، تمام فایل‌های این پوشه را بخواند و سپس پروژه را مرحله‌به‌مرحله مطابق آن بسازد.

هدف ساخت یک بازی کوچک، کامل، سرگرم‌کننده و قابل تحویل است؛ نه یک شبیه‌ساز بزرگ مدیریت رستوران.

## ترتیب مطالعه
1. `01_MINI_GDD.md` — بازی چیست و بازیکن چه تجربه‌ای دارد.
2. `02_WORLD_LAYOUT_AND_PIXEL_ART.md` — ابعاد، مختصات، نقشه و Art.
3. `03_GAMEPLAY_SYSTEMS.md` — قوانین دقیق Gameplay.
4. `04_UI_UX_SPEC.md` — ابعاد و رفتار UI.
5. `05_TECHNICAL_DESIGN.md` — معماری Unity و مسئولیت کلاس‌ها.
6. `06_DATA_AND_BALANCE.md` — داده‌ها، Recipeها، قیمت‌ها و اعداد اولیه.
7. `07_IMPLEMENTATION_AND_QA.md` — Milestoneها و تست‌ها.
8. `08_ASSIGNMENT_TRACEABILITY.md` — تطبیق با الزامات استاد.
9. `09_CODEX_MASTER_PROMPT.md` — پرامپت اجرایی Codex.

## قوانین غیرقابل مذاکره
- بازی 2D Top-Down است؛ دوربین ثابت و بدون Scroll.
- فقط یک رستوران، یک شخصیت قابل کنترل، سه میز، سه غذا و هفت Ingredient.
- فقط چهار Level وجود دارد.
- Art نهایی توسط کاربر ساخته می‌شود. Codex نباید Art نهایی تولید، دانلود، redraw، recolor یا upscale کند.
- تا زمان آماده‌شدن Art، Placeholder ساده مجاز است.
- Unity Version، Render Pipeline، Input Package و Packageهای فعلی بدون بررسی تغییر نکنند.
- هیچ Feature خارج از محدوده اسناد اضافه نشود.
- Save/Load، Multiplayer، Employee Management، چندرستورانی، Daily Missions، Achievement و Leaderboard در Scope نسخه اول نیستند.
- از ECS/DOTS، Event Bus عمومی، Dependency Injection Framework، Singletonهای متعدد و Abstraction غیرضروری استفاده نشود.
- مقادیر Balance در Configuration قابل تغییر باشند. اعداد سند، مقدار اولیه‌اند و هنوز Playtest واقعی نشده‌اند.
- هر Milestone باید Compile شود، معیارهای پذیرش را پاس کند و Commit مستقل داشته باشد.

## انواع تصمیم
- **Design Decision:** تصمیم قطعی؛ Codex نباید خودسرانه تغییر دهد.
- **Initial Tuning Value:** مقدار اولیه برای شروع؛ بعداً با تست تنظیم می‌شود.
- **Implementation Detail:** روش فنی پیشنهادی؛ در صورت محدودیت واقعی پروژه، کوچک‌ترین جایگزین انتخاب شود.
- **Out of Scope:** نباید پیاده‌سازی شود.

## اگر تعارضی وجود داشت
اولویت:
1. الزامات صریح استاد در `08_ASSIGNMENT_TRACEABILITY.md`
2. تصمیمات قفل‌شده در `01_MINI_GDD.md`
3. جزئیات فنی و عددی در اسناد تخصصی
4. انتخاب فنی Codex فقط در مواردی که سند تصمیمی نگرفته است

اگر Codex با محدودیت پروژه مواجه شد، نباید بی‌صدا طراحی را عوض کند؛ باید مشکل و کوچک‌ترین جایگزین را گزارش کند.

## خروجی مورد انتظار
- پروژه Unity قابل اجرا
- Main Menu و چهار Level قابل بازی
- نسخه PC برای تست در Editor
- Android APK
- ساختار پوشه‌ای خوانا
- چند Commit معنادار
- بدون Missing Reference و Error
- گزارش نهایی شامل Featureها، موارد ناقص، روش اجرا و مسیر Build
