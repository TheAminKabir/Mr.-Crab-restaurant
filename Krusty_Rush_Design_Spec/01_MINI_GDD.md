# 01 — MINI GAME DESIGN DOCUMENT
# KRUSTY RUSH

## 1. خلاصه بازی
**Krusty Rush** یک بازی کوچک 2D Top-Down درباره مدیریت شیفت‌های شلوغ رستوران Krusty Krab است. بازیکن در نقش باب‌اسفنجی باید مشتری‌ها را بپذیرد، سفارش آن‌ها را دریافت کند، مواد اولیه مناسب را انتخاب کند، غذا را با یک Timing Mini-game آماده کند، غذای درست را به مشتری درست تحویل دهد و پول و موجودی رستوران را مدیریت کند.

بازی در یک رستوران ثابت اتفاق می‌افتد. بازیکن در هر مرحله باید تعداد مشخصی سفارش را پیش از تمام‌شدن زمان تحویل دهد.

## 2. Player Fantasy
«من باب‌اسفنجی هستم و باید در یک شیفت شلوغ، رستوران آقای خرچنگ را سرپا نگه دارم.»

تجربه باید حس سرعت، شلوغی بامزه، مدیریت چند کار و رضایت از تحویل موفق سفارش را منتقل کند. بازی نباید شبیه یک نرم‌افزار مدیریت رستوران یا شبیه‌سازی پیچیده باشد.

## 3. Design Pillars
### Fast & Readable
بازیکن باید سریع بفهمد چه سفارشی در انتظار است، کدام مشتری عجله دارد و قدم بعدی چیست.

### Small but Complete
هر سیستم باید در Core Loop نقش مستقیم داشته باشد. سیستم تزئینی یا Feature بدون کاربرد اضافه نشود.

### Skillful, Not Punishing
Cooking Timing باید مهارت بازیکن را پاداش دهد، اما یک خطای کوچک نباید باعث نابودی غذا یا تکرار طولانی فرآیند شود.

### Manage the Rush
چالش اصلی از اولویت‌بندی سفارش‌ها، حرکت بین میزها و آشپزخانه، موجودی محدود و زمان مشتری‌ها می‌آید.

## 4. مشخصات کلی
| مورد | تصمیم |
|---|---|
| Engine | Unity؛ نسخه موجود پروژه حفظ شود |
| Genre | Casual Time-Management / Restaurant Management |
| Camera | 2D Top-Down، ثابت |
| Art | Pixel Art |
| Orientation | Landscape |
| Reference Resolution | 640×360 |
| Platforms | Windows و Android |
| Playable Character | یک شخصیت |
| Main Environment | یک رستوران |
| Levels | چهار مرحله |
| Target Run Length | حدود 4 تا 7 دقیقه برای اجرای کامل؛ وابسته به سرعت بازیکن |
| Multiplayer | ندارد |

## 5. Core Gameplay Loop
1. مشتری وارد رستوران می‌شود.
2. مشتری یک میز خالی می‌گیرد.
3. حباب سفارش بالای سرش ظاهر می‌شود.
4. بازیکن به میز نزدیک می‌شود و Interact می‌زند؛ سفارش وارد Order Queue می‌شود.
5. بازیکن به Prep Counter می‌رود.
6. یک Order Ticket را انتخاب می‌کند.
7. Ingredientهای موردنیاز Recipe را از موجودی انتخاب می‌کند.
8. بازیکن به Cooking Station مربوط به آن غذا می‌رود.
9. Cooking Timing را انجام می‌دهد.
10. غذا در Pickup Shelf قرار می‌گیرد.
11. بازیکن غذا را از Shelf برمی‌دارد.
12. به مشتری مربوط به همان سفارش تحویل می‌دهد.
13. مشتری پول پرداخت می‌کند و خارج می‌شود.
14. بازیکن چرخه را برای سفارش بعدی تکرار می‌کند.

هم‌زمان ممکن است مشتری‌های دیگری در میزهای دیگر منتظر باشند. بازیکن باید اولویت سفارش‌ها را مدیریت کند.

## 6. ساختار هر شیفت
- هر Level یک Shift کوتاه با Timer و Target Orders دارد.
- Timer از ابتدای مرحله شروع می‌شود.
- مشتری‌ها طبق Spawn Interval وارد می‌شوند.
- اگر Target Orders پیش از صفرشدن Timer تکمیل شود، مرحله موفق و بلافاصله تمام می‌شود.
- اگر Timer صفر شود و هدف تکمیل نشده باشد، مرحله شکست می‌خورد.
- در صورت شکست، بازیکن می‌تواند همان مرحله را Retry کند.
- Retry باید Money و Inventory را به Snapshot ابتدای همان Level برگرداند.
- پس از موفقیت، مشتری‌های باقی‌مانده بدون جریمه از صحنه خارج یا پاک‌سازی می‌شوند.

## 7. کنترل بازیکن
### PC
- WASD یا Arrow Keys: حرکت
- E یا Space: تعامل
- Escape: Pause

### Android
- Virtual D-Pad یا Virtual Joystick: حرکت
- دکمه Interact: تعامل
- دکمه Pause: توقف بازی

هر دو پلتفرم باید از منطق مشترک Movement و Interaction استفاده کنند؛ فقط Input Source متفاوت باشد.

## 8. تعامل‌ها
بازیکن با نزدیک‌شدن به Interactable و فشردن Interact عمل می‌کند.

Interactableهای اصلی:
- Customer
- Cash Register
- Prep Counter
- Grill
- Fryer
- Soda Dispenser
- Pickup Shelf

وقتی چند Interactable در محدوده هستند، نزدیک‌ترین مورد انتخاب شود. Prompt نام عمل را نشان دهد؛ مثلاً `E — Take Order`.

## 9. مشتری‌ها
سه نوع ظاهر مشتری:
- Patrick
- Sandy
- Squidward

تفاوت آن‌ها فقط در ضریب صبر است؛ رفتار AI، دیالوگ یا Ability اختصاصی ندارند.

هر مشتری:
- در زمان مشخص Spawn می‌شود.
- یک Seat آزاد انتخاب می‌کند.
- به آن Seat حرکت می‌کند.
- یک سفارش از Recipeهای Unlock‌شده دریافت می‌کند.
- تا زمان تحویل غذا صبر می‌کند.
- اگر Patience به صفر برسد، ناراضی خارج می‌شود.
- اگر غذای صحیح را دریافت کند، پول پرداخت می‌کند و خارج می‌شود.

## 10. غذاها
فقط سه Recipe:
1. Krabby Patty
2. Kelp Fries
3. Kelp Soda

هر مشتری دقیقاً یک محصول سفارش می‌دهد. سفارش ترکیبی، Combo یا چند آیتم در یک Ticket وجود ندارد.

## 11. سیستم Cooking
- Krabby Patty → Grill
- Kelp Fries → Fryer
- Kelp Soda → Soda Dispenser

Cooking با Timing Bar انجام می‌شود:
- نشانگر از چپ به راست حرکت می‌کند.
- بازیکن در لحظه مناسب Interact می‌زند.
- Perfect: بیشترین پاداش
- Good: پاداش متوسط
- Normal: غذا آماده می‌شود، اما پاداش اضافه ندارد.
- اگر بازیکن هیچ دکمه‌ای نزند، نتیجه Normal است.

هیچ نتیجه‌ای باعث سوختن یا نابودی غذا نمی‌شود.

## 12. Inventory و خرید
هفت Ingredient:
- Bun
- Patty
- Lettuce
- Potato
- Salt
- Cup
- Syrup

Ingredientها تعداد مشخص دارند. با شروع Cooking، مقدار لازم از موجودی کم می‌شود. اگر حتی یکی از Ingredientها کافی نباشد، Cooking شروع نمی‌شود.

بازیکن از Cash Register Supply Pack می‌خرد. خرید، پول را کم و تعداد Ingredientها را زیاد می‌کند.

## 13. Economy
- هر سفارش موفق درآمد پایه دارد.
- Cooking با کیفیت Perfect یا Good می‌تواند Tip بدهد.
- خرید Supply Pack هزینه دارد.
- مشتری ازدست‌رفته جریمه امتیاز و جریمه مالی کوچک ایجاد می‌کند.
- موجودی پول همیشه در HUD دیده می‌شود.
- پایان هر مرحله Revenue، Supply Expenses و Net Change نمایش داده می‌شود.

Money هیچ‌وقت منفی نمی‌شود؛ اگر جریمه از موجودی بیشتر باشد، موجودی روی صفر می‌ماند.

## 14. Progression
چهار Level:
- Level 1: فقط Burger
- Level 2: Burger + Fries
- Level 3: Burger + Fries + Soda
- Level 4: تمام غذاها با سرعت بیشتر، Patience کمتر و Supply Cost بالاتر

Unlockها:
- پس از Level 1: Fryer و Fries
- پس از Level 2: Soda Dispenser و Soda
- پس از Level 3: Improved Grill
- پس از Level 4: Golden Grill Decoration / Trophy

Unlockها در همین Run باقی می‌مانند. Save دائمی در Scope نسخه اول نیست.

## 15. پایان بازی
پس از موفقیت در Level 4، صفحه Final Results نمایش داده می‌شود:
- Total Score
- Total Orders Served
- Customers Lost
- Total Revenue
- Total Supply Expenses
- Net Profit
- مجموع Starها

## 16. Out of Scope
- استخدام کارمند
- مدیریت چند رستوران
- نقشه‌های متعدد یا چند اتاق
- Story Mode و Dialogue System
- سفارش چندآیتمی یا Combo
- Recipeهای قابل ترکیب
- سیستم ارتقای درختی
- خرید میز و صندلی بیشتر
- Daily Mission
- Achievement و Leaderboard
- Save/Load دائمی
- Multiplayer
- Procedural Generation
- Pathfinding عمومی یا NavMesh
- سیستم پیچیده مشتریان
- Inventory Drag & Drop
- سیستم سوختن غذا و چندمرحله‌ای‌کردن پخت
