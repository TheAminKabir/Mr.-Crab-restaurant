# 04 — UI / UX SPECIFICATION

## 1. اصول UI
- UI با Pixel Art محیط هماهنگ باشد.
- متن‌ها کوتاه و خوانا باشند.
- اطلاعات حیاتی در زمان Gameplay همیشه قابل مشاهده باشند.
- پنل‌ها کوچک باشند و محیط را بیش از حد نپوشانند.
- Reference Resolution برابر 640×360 باشد.
- Android Safe Area رعایت شود.
- UI با تغییر Aspect Ratio کشیده یا Crop نشود.

## 2. HUD اصلی

### Top HUD
ارتفاع: 32 px، از Y=0 تا Y=32.

| عنصر | محدوده پیشنهادی | اندازه تقریبی | محتوا |
|---|---|---:|---|
| Money | X=8–112 | 104×24 | Coin Icon + پول |
| Level Label | X=210–280 | 70×24 | `SHIFT 1` |
| Timer | X=286–360 | 74×24 | زمان باقی‌مانده |
| Orders | X=380–460 | 80×24 | `2 / 4` |
| Score | X=470–560 | 90×24 | امتیاز |
| Pause | X=592–632 | 32×24 | Pause Icon |

Timer باید در نگاه اول قابل تشخیص باشد. در 10 ثانیه آخر رنگ یا Flash ملایم می‌تواند هشدار دهد، اما نباید چشم‌آزار باشد.

### Bottom HUD
ارتفاع: 48 px، از Y=312 تا Y=360.

| عنصر | محدوده | محتوا |
|---|---|---|
| Ticket Slot 1 | X=8–132 | سفارش اول |
| Ticket Slot 2 | X=138–262 | سفارش دوم |
| Ticket Slot 3 | X=268–392 | سفارش سوم |
| Inventory Strip | X=404–632 | هفت Ingredient و Count |

هر Ticket:
- Food Icon
- Table Number
- Status
- Patience Bar کوچک یا زمان باقی‌مانده

اگر Ticket وجود ندارد، Slot خالی یا Hidden باشد. Ticketها بر اساس زمان Accept شدن مرتب شوند؛ قدیمی‌ترین Ticket اول باشد. بازیکن همچنان بتواند هر Ticket را از Prep Panel انتخاب کند.

### Inventory Strip
هفت Icon با Count:
- Bun
- Patty
- Lettuce
- Potato
- Salt
- Cup
- Syrup

اگر Count صفر شد، Icon خاکستری یا Count قرمز شود. نمایش Count باید واضح باشد.

## 3. World-Space UI

### Customer
بالای سر هر Customer:
- Food Order Bubble
- Patience Bar
- در صورت نیاز Table Number کوچک

Patience Bar:
- عرض تقریبی 28–36 px
- ارتفاع 4 px
- Green / Yellow / Red بر اساس درصد باقی‌مانده

### Player
وقتی Player غذا حمل می‌کند:
- Food Icon کوچک بالای سر یا کنار دست
- Icon از محیط قابل تشخیص باشد.

### Interaction Prompt
نزدیک Player یا در پایین مرکز تصویر:
- `E — Take Order`
- `E — Use Grill`
- `E — Pick Up Food`
- روی Android متن می‌تواند `TAP INTERACT` باشد.

Prompt فقط وقتی Interactable معتبر در محدوده است نمایش داده شود.

## 4. Main Menu
Scene: `MainMenu`

محتوا:
- Logo / Game Title: `KRUSTY RUSH`
- دکمه `PLAY`
- دکمه `SETTINGS`
- دکمه `QUIT` برای PC؛ در Android می‌تواند مخفی باشد.
- تزئینات پس‌زمینه بسیار محدود.

Settings:
- Music On/Off
- SFX On/Off
- Back

Slider پیچیده، Resolution Menu یا Control Remapping لازم نیست.

## 5. Prep Counter Panel
پنل مرکزی با اندازه پیشنهادی 480×250 px.

اجزا:
1. Header: `PREP ORDER`
2. فهرست Ticketهای Accepted
3. انتخاب یک Ticket
4. نمایش Food Icon و نام Recipe
5. Ingredient Slots موردنیاز
6. Ingredient Inventory Icons با Count
7. دکمه Clear Selection
8. دکمه Confirm Ingredients
9. Close

رفتار:
- فقط Ticketهای Accepted قابل انتخاب باشند.
- Ingredient موردنیاز باید از Inventory انتخاب شود.
- انتخاب Ingredient نامرتبط پذیرفته نشود.
- اگر Ingredient کافی نیست، Confirm غیرفعال بماند.
- پس از Confirm، Order به IngredientsSelected برود و پنل بسته شود.
- اگر Order Cancel شد، از فهرست حذف شود.

## 6. Cash Register Panel
اندازه پیشنهادی: 400×220 px.

سه Supply Pack:
- Burger Supply Pack
- Fries Supply Pack
- Soda Supply Pack

برای هر Pack:
- Icon
- Ingredientهای دریافتی
- قیمت
- دکمه BUY

رفتار:
- Pack قفل‌شده Disabled باشد.
- اگر پول کافی نیست، BUY غیرفعال و پیام `NOT ENOUGH MONEY` نمایش داده شود.
- پس از خرید موفق، Money و Inventory فوراً به‌روزرسانی شوند.
- پس از پرداخت مشتری، Money فوراً به‌روزرسانی شود و Coin Feedback کوتاهی در سمت Cash Register نمایش داده شود.
- پنل Close داشته باشد.

## 7. Cooking Timing Panel
اندازه پیشنهادی: 360×112 px.

اجزا:
- Food Name
- Timing Bar
- Good Zone
- Perfect Zone
- Moving Marker
- Prompt: `STOP!`

رفتار:
- با شروع Cooking ظاهر شود.
- Marker از چپ به راست حرکت کند.
- Player با Interact / Tap آن را متوقف کند.
- Perfect / Good / Normal با Text و VFX کوتاه نمایش داده شود.
- اگر Marker به انتها برسد، Normal ثبت شود.
- پنل پس از ثبت نتیجه بسته شود.

## 8. Pickup Shelf Panel
اندازه پیشنهادی: 360×180 px.
- لیست Orderهای Ready
- Food Icon
- Table Number
- دکمه `PICK UP`

اگر Player چیزی حمل می‌کند، دکمه Pickup برای سفارش‌های دیگر غیرفعال باشد.

## 9. Pause Menu
پنل مرکزی با Overlay تیره.

دکمه‌ها:
- Resume
- Restart Level
- Settings
- Main Menu

Restart Level باید Confirmation کوچک داشته باشد.

## 10. Level Results
پنل با اندازه پیشنهادی 480×270 px.

نمایش:
- Level Complete / Level Failed
- Star Rating (1–3)
- Orders Served
- Customers Lost
- Average Satisfaction
- Revenue
- Supply Expenses
- Net Profit / Net Change
- Score
- Unlock Reward (در صورت وجود)

دکمه‌ها:
- Success: `NEXT LEVEL`, `RETRY`, `MAIN MENU`
- Failure: `RETRY`, `MAIN MENU`
- پس از Level 4: `PLAY AGAIN`, `MAIN MENU`

## 11. Final Results
پس از Level 4:
- Total Score
- Total Orders
- Total Customers Lost
- Total Revenue
- Total Supply Expenses
- Net Profit
- Total Stars
- `PLAY AGAIN`
- `MAIN MENU`

## 12. Android Touch Controls

فقط در Android فعال باشند؛ در PC مخفی باشند.

### Virtual Movement
- D-Pad یا Virtual Joystick در گوشه پایین چپ.
- محدوده پیشنهادی 72×72 px.
- محل پیشنهادی X=12–88, Y=232–304.
- کنترل باید Input Vector تولید کند؛ منطق Player Movement جدا باقی بماند.

### Interact Button
- دکمه گرد یا مربعی در گوشه پایین راست.
- محدوده پیشنهادی 64×64 px.
- محل پیشنهادی X=552–616, Y=232–296.
- با Pointer Down یک Interact اجرا شود؛ نگه‌داشتن دکمه نباید چند بار Interact تکراری ایجاد کند.
- برای حرکت، Pointer Down / Up پیوسته استفاده شود.

### Touch UX
- دکمه‌ها روی Ticketها یا Inventory Bottom HUD قرار نگیرند.
- Interact Button فقط وقتی Interactable در محدوده است Highlight شود.
- هنگام بازبودن پنل Modal، کنترل حرکت غیرفعال باشد.
- Pause همیشه قابل دسترسی باشد.

## 13. UI State Rules
- Main Menu فقط در MainMenu Scene.
- Gameplay HUD فقط در GameState.Playing.
- Pause Panel فقط در GameState.Paused.
- Results فقط در LevelComplete / LevelFailed / GameComplete.
- Station Panels فقط در Playing و وقتی Player در محدوده Station است.
- وقتی Modal باز است، Player حرکت نکند.
- هنگام Pause تمام Gameplay Timerها متوقف شوند.
- هنگام Level End تمام Inputهای Gameplay غیرفعال شوند.
