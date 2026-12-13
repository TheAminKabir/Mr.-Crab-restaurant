# 07 — IMPLEMENTATION PLAN & QA

## 1. قانون توسعه
Codex نباید کل بازی را در یک مرحله و با یک تغییر بزرگ بسازد. توسعه باید به Milestoneهای کوچک تقسیم شود. هر Milestone:
1. فقط Scope همان مرحله را پیاده‌سازی کند.
2. Compile شود.
3. تست پذیرش خودش را پاس کند.
4. Commit شود.
5. سپس Milestone بعدی شروع شود.

## 2. Milestone 0 — Project Audit

### کارها
- خواندن Unity Version
- بررسی Render Pipeline
- بررسی Input Handling
- بررسی Packageها
- بررسی Sceneها و Assets موجود
- بررسی Build Target
- ارائه گزارش کوتاه از وضعیت پروژه

### Acceptance Criteria
- هیچ فایلی تغییر نکرده باشد.
- نسخه Unity و محدودیت‌های پروژه مشخص شده باشند.
- Codex تأیید کند که می‌تواند اسناد را بدون تغییر Packageهای اصلی پیاده‌سازی کند.

## 3. Milestone 1 — Foundation & World

### کارها
- ساخت Folder Structure در صورت نیاز
- ساخت Restaurant Scene
- تنظیم Camera و Pixel Perfect
- ساخت Floor / Walls / Divider / Passage
- ساخت Placeholder برای Stationها و Tableها
- ساخت Player Prefab
- حرکت Player و Collision
- Interaction System اولیه
- Interaction Prompt

### Acceptance Criteria
- بازی در Resolution مرجع 640×360 اجرا شود.
- کل رستوران در Camera دیده شود.
- Player با WASD حرکت کند.
- Player از موانع عبور نکند.
- Player از Passage عبور کند.
- Interactable نزدیک انتخاب شود و Prompt نمایش داده شود.
- تعامل با Station Placeholder کار کند.
- Console بدون Error باشد.

Commit:
`feat: add restaurant world and player interaction foundation`

## 4. Milestone 2 — Customer & Seat System

### کارها
- سه Seat
- SeatManager
- Customer Prefab
- CustomerSpawner
- Waypoint Movement
- Customer State Machine
- Patience Bar
- Order Bubble
- Customer Exit

### Acceptance Criteria
- Customer طبق Interval وارد شود.
- Customer Seat آزاد انتخاب کند.
- دو Customer یک Seat را رزرو نکنند.
- اگر Seat آزاد نیست، Spawn به تعویق بیفتد.
- Customer پس از نشستن سفارش مشخص داشته باشد.
- Patience کم شود.
- Customer با صفرشدن Patience خارج شود.
- Seat پس از خروج آزاد شود.

Commit:
`feat: add customer spawning seating and patience`

## 5. Milestone 3 — Orders & Ticket UI

### کارها
- OrderData
- OrderManager
- Accept Order Interaction
- Order State
- Ticket UI
- ارتباط Customer و Order

### Acceptance Criteria
- Interact با Customer سفارش را Accept کند.
- Ticket با Table Number و Food Icon در HUD ظاهر شود.
- حداکثر سه Ticket فعال باشد.
- Order به CustomerId صحیح وصل باشد.
- Customer Lost باعث Cancel شدن Order شود.

Commit:
`feat: add order management and ticket UI`

## 6. Milestone 4 — Inventory, Register & Economy

### کارها
- IngredientSO
- SupplyPackSO
- InventoryManager
- EconomyManager
- RegisterStation
- Register Panel
- خرید و مصرف مواد اولیه
- Money / Inventory HUD

### Acceptance Criteria
- خرید Pack پول را کم کند.
- خرید Pack Ingredient Count را زیاد کند.
- خرید با پول ناکافی انجام نشود.
- Ingredient Count منفی نشود.
- Inventory Snapshot و Restore کار کند.
- Supply Expenses ثبت شود.
- Money در HUD به‌روز شود.

Commit:
`feat: add inventory supply shop and economy`

## 7. Milestone 5 — Prep & Ingredient Selection

### کارها
- RecipeSO
- PrepStation
- PrepPanelUI
- انتخاب Ticket
- Ingredient Slots
- Ingredient Validation
- Confirm Ingredients

### Acceptance Criteria
- فقط Ticketهای Accepted قابل انتخاب باشند.
- Recipe صحیح Ingredientهای موردنیاز را نمایش دهد.
- Ingredient اشتباه پذیرفته نشود.
- اگر Count کافی نیست Confirm غیرفعال باشد.
- تأیید موفق Order را به IngredientsSelected ببرد.
- Ingredient تا شروع Cooking مصرف نشود.

Commit:
`feat: add recipe preparation and ingredient selection`

## 8. Milestone 6 — Cooking, Pickup & Delivery

### کارها
- Grill / Fryer / Soda Station
- CookingTimingController
- Perfect / Good / Normal
- Pickup Shelf
- PlayerCarryController
- Delivery Validation
- Payment
- Score / Satisfaction

### Acceptance Criteria
- هر Recipe فقط در Station صحیح پخته شود.
- Ingredient در شروع Cooking مصرف شود.
- Timing نتیجه درست تولید کند.
- عدم Input نتیجه Normal بدهد.
- غذا در Pickup Shelf قرار بگیرد.
- Player فقط یک غذا حمل کند.
- تحویل به Customer اشتباه رد شود.
- تحویل صحیح پرداخت را فقط یک بار انجام دهد.
- Customer خارج و Seat آزاد شود.
- Lost Customer سفارش را از تمام بخش‌ها پاک کند.

Commit:
`feat: add cooking timing pickup and delivery loop`

## 9. Milestone 7 — Level Progression & Results

### کارها
- چهار LevelConfigSO
- Level Timer
- Target Orders
- Success / Failure
- Retry Snapshot
- Unlock Rewards
- Results Panel
- Final Results

### Acceptance Criteria
- چهار Level تنظیمات متفاوت داشته باشند.
- Target Orders پایان موفق ایجاد کند.
- صفرشدن Timer پیش از Target شکست ایجاد کند.
- Retry Money و Inventory را به Snapshot برگرداند.
- Unlockها فقط یک بار داده شوند.
- Level 4 به Final Results برسد.

Commit:
`feat: add four level progression and results`

## 10. Milestone 8 — Main Menu, Pause, Audio & Mobile

### کارها
- Main Menu
- Settings ساده
- Pause
- Touch Controls
- Android Landscape
- AudioManager
- Sound Hooks
- UI Safe Area

### Acceptance Criteria
- Main Menu به بازی وارد شود.
- Pause تمام Gameplay Timerها را متوقف کند.
- Resume بازی را ادامه دهد.
- Touch Controls روی Android کار کنند.
- Touch Controls در PC مخفی باشند.
- بازی در Landscape اجرا شود.
- Clip خالی باعث Error نشود.

Commit:
`feat: add menus audio and mobile controls`

## 11. Milestone 9 — Final Polish & Build

### کارها
- جایگزینی Placeholderها با Art نهایی کاربر
- Animation Setup
- Sorting
- VFX کوچک
- Audio Assignment
- تست کامل
- Android APK
- PC Build
- GitHub Push

### Acceptance Criteria
- تمام مراحل از ابتدا تا انتها قابل بازی باشند.
- Pixel Art Blur یا Filter اشتباه نداشته باشد.
- هیچ Missing Reference وجود نداشته باشد.
- Console بدون Error باشد.
- APK روی دستگاه Android اجرا شود.
- PC Build اجرا شود.
- ویدئوی Gameplay قابل ضبط باشد.

Commit:
`build: finalize gameplay polish and android release`

## 12. QA Test Cases

### Customer
- [ ] Customer طبق Interval وارد می‌شود.
- [ ] Customer Seat آزاد انتخاب می‌کند.
- [ ] Seat تکراری رزرو نمی‌شود.
- [ ] Customer کم‌صبرتر سریع‌تر ناراضی می‌شود.
- [ ] Patience Bar رنگ درست دارد.
- [ ] Customer Lost Seat را آزاد می‌کند.

### Order
- [ ] Order پس از Accept در Ticket UI ظاهر می‌شود.
- [ ] Order به Customer صحیح وصل است.
- [ ] Cancel Order در تمام سیستم‌ها پاک‌سازی می‌شود.
- [ ] Order Delivered دوباره قابل تحویل نیست.

### Ingredient / Inventory
- [ ] هر Recipe مواد صحیح را نمایش می‌دهد.
- [ ] انتخاب Ingredient اشتباه رد می‌شود.
- [ ] Out of Stock مانع Cooking می‌شود.
- [ ] Inventory منفی نمی‌شود.
- [ ] Pack خریداری‌شده مقدار صحیح اضافه می‌کند.

### Cooking
- [ ] Burger فقط روی Grill.
- [ ] Fries فقط روی Fryer.
- [ ] Soda فقط روی Soda Dispenser.
- [ ] Perfect / Good / Normal درست تشخیص داده می‌شوند.
- [ ] Miss شدن Timing غذا را نابود نمی‌کند.
- [ ] Pause Timing را متوقف می‌کند.

### Pickup / Delivery
- [ ] Ready Order روی Shelf نمایش داده می‌شود.
- [ ] Player فقط یک غذا حمل می‌کند.
- [ ] Wrong Customer تحویل را رد می‌کند.
- [ ] Correct Customer تحویل را قبول می‌کند.
- [ ] Payment فقط یک بار ثبت می‌شود.

### Economy / Progression
- [ ] خرید از Money کم می‌کند.
- [ ] Revenue بعد از تحویل اضافه می‌شود.
- [ ] Supply Expenses درست محاسبه می‌شود.
- [ ] Late Penalty اعمال می‌شود.
- [ ] Lost Customer Penalty اعمال می‌شود.
- [ ] Level Success / Failure درست است.
- [ ] Retry Snapshot را Restore می‌کند.
- [ ] Unlock دوباره اعطا نمی‌شود.

### UI / Platform
- [ ] Money و Inventory قابل مشاهده‌اند.
- [ ] Ticketها قابل خواندن‌اند.
- [ ] Patience مشتری‌ها دیده می‌شود.
- [ ] Pause کار می‌کند.
- [ ] Results درست نمایش داده می‌شود.
- [ ] Android Touch کار می‌کند.
- [ ] Landscape و Safe Area درست‌اند.

## 13. Git Strategy
استاد چند Commit مستقل خواسته است. Commitهای کوچک و معنادار ثبت شوند؛ یک Commit بزرگ در پایان کافی نیست.

پیشنهاد:
1. `chore: initialize project structure`
2. `feat: add restaurant world and player`
3. `feat: add customer and seat systems`
4. `feat: add order tickets`
5. `feat: add inventory and supply shop`
6. `feat: add recipe preparation`
7. `feat: add cooking and delivery`
8. `feat: add level progression`
9. `feat: add UI and mobile controls`
10. `build: prepare final android release`

اگر پروژه دو نفره است، هر دو عضو باید Commit و Push مستقل داشته باشند؛ طبق صورت استاد.

## 14. Submission Checklist
- [ ] GitHub Repository عمومی یا قابل دسترسی برای استاد
- [ ] چند Commit معنادار
- [ ] اضافه‌کردن ایمیل‌های اعلام‌شده استاد در Collaborators
- [ ] APK نهایی
- [ ] ویدئوی Gameplay
- [ ] ارسال APK و ویدئو طبق دستور استاد
- [ ] ارسال لینک GitHub
- [ ] بررسی آخرین Build روی دستگاه واقعی
