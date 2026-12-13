# 03 — GAMEPLAY SYSTEMS SPECIFICATION

این سند رفتار دقیق سیستم‌های بازی را تعریف می‌کند. هر سیستم باید کوچک، قابل تست و محدود به مسئولیت خودش باشد.

## 1. Player Movement
- حرکت چهارجهته با Input Vector.
- حرکت مورب Normalize شود تا سرعت مورب بیشتر نشود.
- Rigidbody2D با Gravity Scale برابر صفر.
- Rotation قفل باشد.
- حرکت با برخورد به Wall، Furniture و Station متوقف شود.
- Player از Divider فقط از Passage عبور کند.
- سرعت اولیه: 3.5 World Units / Second.
- حرکت با FixedUpdate یا روش سازگار با Rigidbody2D انجام شود.
- Animation State فقط Idle / Walk و Facing Direction را کنترل کند.
- Jump، Dash، Sprint، Attack و Physics پیچیده وجود ندارد.

## 2. Interaction System
`IInteractable` برای اشیایی استفاده شود که بازیکن می‌تواند با آن‌ها تعامل کند.

رفتار:
- PlayerInteractor در شعاع تقریبی 1.25 World Units اطراف Player، Interactableها را بررسی کند.
- نزدیک‌ترین Interactable معتبر انتخاب شود.
- Prompt مناسب نمایش داده شود.
- با E / Space / Touch Button فقط همان Interactable فعال شود.
- اگر چند مورد فاصله مشابه دارند، موردی انتخاب شود که زاویه آن نسبت به Facing بازیکن مناسب‌تر است.
- وقتی بازیکن از محدوده خارج شد، Prompt بسته شود.

از `FindObjectOfType` یا `GameObject.Find` برای پیدا کردن Interactableها در هر Frame استفاده نشود. از Trigger، Registry محلی یا Referenceهای صریح استفاده شود.

## 3. Customer System

### Customer Archetypes

| Customer | Patience Multiplier | توضیح |
|---|---:|---|
| Patrick | 1.15 | صبورتر |
| Sandy | 1.00 | عادی |
| Squidward | 0.85 | کم‌صبرتر |

این تنها تفاوت رفتاری آن‌هاست. Ability یا رفتار اختصاصی دیگری اضافه نشود.

### Customer State Machine

```mermaid
stateDiagram-v2
    [*] --> Entering
    Entering --> WalkingToSeat
    WalkingToSeat --> WaitingForOrder
    WaitingForOrder --> WaitingForFood: Player accepts order
    WaitingForOrder --> LeavingAngry: Patience reaches zero
    WaitingForFood --> LeavingHappy: Correct food delivered
    WaitingForFood --> LeavingAngry: Patience reaches zero
    LeavingHappy --> [*]
    LeavingAngry --> [*]
```

### Spawn Rules
- Spawn طبق `SpawnInterval` در LevelConfig انجام شود.
- تعداد Customerهای فعال از `MaxActiveCustomers` بیشتر نشود.
- Customer فقط وقتی Spawn شود که Seat آزاد وجود داشته باشد.
- اگر Seat آزاد نیست، Spawn به تعویق بیفتد؛ Customer اضافه ساخته نشود.
- Customer از Entrance وارد شود و با Waypoint به Seat حرکت کند.
- حرکت Customer با Waypointهای ثابت انجام شود؛ NavMesh یا A* لازم نیست.

### Seating
- SeatManager سه Seat ثابت دارد.
- هر Seat در هر لحظه فقط یک Customer می‌پذیرد.
- Seat هنگام اختصاص به Customer رزرو شود.
- Seat هنگام شروع خروج Customer آزاد شود.
- اگر Customer در مسیر Spawn یا خروج بود، نباید Seat اشتباه آزاد کند.

### Order Bubble
- پس از نشستن، حباب سفارش بالای Customer ظاهر شود.
- نوع غذا در Bubble نمایش داده شود.
- سفارش تا زمان تعامل بازیکن در وضعیت WaitingForAcceptance می‌ماند.
- وقتی بازیکن با Customer تعامل کند، سفارش پذیرفته و Ticket در HUD ظاهر می‌شود.

### Patience
- شمارش Patience از زمان نشستن شروع می‌شود.
- Patience در حالت WaitingForOrder و WaitingForFood کم می‌شود.
- Patience در حالت Entering یا Leaving کم نمی‌شود.
- مقدار پایه از LevelConfig خوانده و در Archetype Multiplier ضرب شود.
- Patience Bar بالای Customer نمایش داده شود.
- Patience Bar:
  - بیش از 60٪: سبز
  - 25٪ تا 60٪: زرد
  - کمتر از 25٪: قرمز

### خروج ناراضی
وقتی Patience به صفر برسد:
1. Customer به LeavingAngry برود.
2. Seat آزاد شود.
3. سفارش Cancel شود.
4. اگر سفارش در حال آماده‌سازی است، فرآیند همان سفارش Cancel شود.
5. اگر غذای آماده در Pickup Shelf است، حذف شود.
6. اگر Player همان غذا را حمل می‌کند، غذا Discard شود.
7. Score و Money طبق Economy Rules جریمه شوند.
8. Customer از Exit خارج شود.

Ingredient مصرف‌شده در این حالت Refund نمی‌شود.

### خروج موفق
پس از دریافت غذای صحیح:
1. Customer غذا را قبول کند.
2. EconomyManager پرداخت را ثبت کند.
3. Score و Satisfaction محاسبه شود.
4. Customer وارد LeavingHappy شود.
5. Seat آزاد شود.
6. Customer از Exit خارج شود.

## 4. Order System

هر Customer دقیقاً یک Order دارد.

### Order Data
هر Order باید حداقل این داده‌ها را داشته باشد:
- OrderId
- CustomerId
- SeatId
- Recipe Reference
- OrderStatus
- CookingQuality
- Selected Ingredients
- Creation Time
- Delivery Time (در صورت نیاز)

### Order States

```mermaid
stateDiagram-v2
    [*] --> WaitingForAcceptance
    WaitingForAcceptance --> Accepted
    Accepted --> IngredientsSelected
    IngredientsSelected --> Cooking
    Cooking --> Ready
    Ready --> Carried
    Carried --> Delivered
    WaitingForAcceptance --> Cancelled
    Accepted --> Cancelled
    IngredientsSelected --> Cancelled
    Cooking --> Cancelled
    Ready --> Cancelled
    Carried --> Cancelled
```

### Order Rules
- Ticket فقط بعد از Accept شدن در HUD نمایش داده شود.
- حداکثر سه Ticket فعال وجود داشته باشد؛ برابر با حداکثر سه Customer.
- بازیکن بتواند از بین Ticketهای Accepted یکی را برای آماده‌سازی انتخاب کند.
- فقط یک Order در هر لحظه می‌تواند در مرحله Ingredient Selection / Cooking فعال باشد.
- Order به CustomerId مشخص متصل بماند.
- تحویل به Customer اشتباه مجاز نیست.
- اگر Customer خارج شد، Order مربوط به او Cancel شود.

## 5. Recipe & Ingredient Selection

### Recipeها

| Recipe | Ingredientها |
|---|---|
| Krabby Patty | Bun ×1, Patty ×1, Lettuce ×1 |
| Kelp Fries | Potato ×2, Salt ×1 |
| Kelp Soda | Cup ×1, Syrup ×1 |

### Ingredient Selection Flow
1. Player با Prep Counter تعامل می‌کند.
2. پنل Prep باز می‌شود.
3. Ticketهای Accepted نمایش داده می‌شوند.
4. Player یک Ticket را انتخاب می‌کند.
5. Slotهای موردنیاز Recipe نمایش داده می‌شوند.
6. Player باید Ingredientهای لازم را از Iconهای Inventory انتخاب کند.
7. اگر مقدار کافی موجود نباشد، Icon غیرفعال یا با عدد قرمز نمایش داده شود.
8. Ingredient اشتباه Slot را پر نمی‌کند و پیام کوتاه خطا نمایش داده می‌شود.
9. وقتی تمام Slotها پر شدند، دکمه `Confirm Ingredients` فعال می‌شود.
10. با تأیید، Order به IngredientsSelected می‌رود.
11. پنل بسته می‌شود و Player باید به Cooking Station صحیح برود.

Ingredientها در لحظه Confirm مصرف نشوند؛ در لحظه شروع Cooking مصرف شوند. اگر Customer قبل از شروع Cooking خارج شد، Ingredient مصرف نشده است.

## 6. Cooking Stations

| Recipe | Station |
|---|---|
| Krabby Patty | Grill |
| Kelp Fries | Fryer |
| Kelp Soda | Soda Dispenser |

- هر Station فقط Recipe مربوط به خودش را می‌پذیرد.
- اگر Player به Station اشتباه برود، پیام کوتاه نمایش داده شود.
- اگر Ingredient کافی نباشد، Cooking شروع نشود.
- اگر Pickup Shelf پر باشد، Cooking شروع نشود.
- با شروع Cooking، Ingredientهای Recipe از Inventory کم شوند.
- فقط یک Cooking Job فعال در لحظه وجود داشته باشد.

## 7. Cooking Timing Mini-game

### هدف
ایجاد یک لحظه Skill-based کوتاه و قابل فهم، بدون افزایش زیاد Scope.

### رفتار
- با تعامل در Station صحیح، Timing Panel باز شود.
- Marker از چپ به راست حرکت کند.
- Target Zone در بخش انتهایی نوار قرار داشته باشد.
- Player با Interact / Tap، Marker را متوقف کند.
- اگر Player هیچ ورودی ندهد، نوار کامل شود و نتیجه Normal ثبت شود.

### Zones
- Perfect Zone: مرکز Target، عرض تقریبی 12٪ نوار
- Good Zone: اطراف Perfect، مجموع عرض تقریبی 32٪ نوار
- Outside: هر قسمت دیگر

### Results
- Perfect: Tip کامل و Bonus Score
- Good: Tip کوچک و Bonus Score کمتر
- Normal: بدون Tip، اما غذا سالم آماده می‌شود

هیچ Food Waste یا Burn System وجود ندارد.

### Initial Cooking Durations
- Burger: 2.8s
- Fries: 2.2s
- Soda: 1.5s

Duration در Level 4 با Timing Speed Multiplier تنظیم می‌شود. Improved Grill فقط روی Burger اثر دارد.

## 8. Pickup & Carry
- پس از اتمام Timing، Order به Ready می‌رود.
- Order در Pickup Shelf نمایش داده می‌شود.
- Shelf ظرفیت سه Order دارد.
- Player فقط یک غذا را در لحظه حمل می‌کند.
- تعامل با Shelf، لیست Orderهای Ready را باز می‌کند.
- Player یک Order را انتخاب می‌کند.
- Order به Carried می‌رود و Food Icon بالای Player یا کنار او نمایش داده می‌شود.
- اگر Player چیزی حمل می‌کند، نمی‌تواند غذای دیگری بردارد.
- اگر Customer هدف خارج شود، غذای حمل‌شده Discard می‌شود.

## 9. Delivery
- Player با Customer تعامل می‌کند.
- Customer فقط Orderی را می‌پذیرد که CustomerId آن با Order حمل‌شده یکی باشد.
- اگر Customer اشتباه باشد:
  - تحویل انجام نشود.
  - غذا از دست نرود.
  - پیام `Wrong Customer!` نمایش داده شود.
- اگر Customer درست باشد:
  - Order Delivered شود.
  - Food از دست Player حذف شود.
  - EconomyManager پرداخت را به‌عنوان تراکنش Cash Register ثبت کند؛ یک Coin VFX کوتاه به سمت صندوق نمایش داده شود. بازیکن برای دریافت پول نیاز به تعامل دوم ندارد.
  - Customer خارج شود.
  - LevelController تعداد Orders Served را افزایش دهد.

## 10. Inventory
Inventory شامل تعداد هفت Ingredient است:
- Bun
- Patty
- Lettuce
- Potato
- Salt
- Cup
- Syrup

قوانین:
- مقدار هر Ingredient عدد صحیح و حداقل صفر است.
- Inventory در شروع Run مقدار اولیه دارد.
- Ingredient با شروع Cooking کم می‌شود.
- Ingredient با خرید Pack زیاد می‌شود.
- مقدار منفی ممنوع است.
- مصرف Ingredient باید Atomic باشد: یا تمام مواد Recipe کم شوند یا هیچ‌کدام.
- UI موجودی را با Icon و Count نمایش دهد.

## 11. Cash Register / Supply Shop
بازیکن در Cash Register پنل خرید را باز می‌کند. همین Cash Register مقصد بصری تراکنش‌های پرداخت مشتریان نیز هست؛ پس از Delivery صحیح، پرداخت خودکار ثبت و Coin VFX به سمت صندوق پخش می‌شود. برای دریافت پول، تعامل جداگانه لازم نیست.

قوانین:
- خرید فقط برای Recipeهای Unlock‌شده مجاز است.
- اگر Money کافی نیست، خرید انجام نشود.
- در خرید موفق، Money کم و Ingredientها زیاد شوند.
- Supply Expenses در آمار Level ثبت شود.
- در Level 4، قیمت‌ها در Supply Cost Multiplier ضرب و به عدد صحیح رو به بالا گرد شوند.
- خرید یک Pack، تمام Ingredientهای همان Pack را اضافه می‌کند.

## 12. Economy & Scoring

### Payment
- فقط پس از تحویل صحیح غذا پول دریافت می‌شود.
- Base Price از RecipeSO خوانده می‌شود.
- Perfect و Good Tip دارند.
- Normal Tip ندارد.

### Late Delivery
اگر Patience باقی‌مانده هنگام تحویل کمتر یا مساوی 20٪ باشد:
- سفارش همچنان موفق و قابل پرداخت است.
- Speed Bonus حذف می‌شود.
- 20 امتیاز جریمه Late Delivery اعمال می‌شود.
- Satisfaction پایین‌تر محاسبه می‌شود.

### Lost Customer
- هیچ درآمدی دریافت نمی‌شود.
- 50 امتیاز منفی
- 5 واحد جریمه مالی؛ Money کمتر از صفر نمی‌شود.
- Satisfaction آن Customer برابر صفر است.

### Satisfaction
- برای هر سفارش Delivered یک Satisfaction بین 0 تا 100 محاسبه شود.
- Average Satisfaction در Results نمایش داده شود.
- Customer Lost مقدار صفر برای Satisfaction دارد.

## 13. Level System
چهار Level از `LevelConfigSO` خوانده شوند.

| Level | Time | Target Orders | Max Active Customers | Spawn Interval | Base Patience |
|---|---:|---:|---:|---:|---:|
| 1 | 60s | 3 | 1 | 14s | 45s |
| 2 | 70s | 4 | 2 | 11s | 40s |
| 3 | 80s | 5 | 3 | 9s | 35s |
| 4 | 90s | 6 | 3 | 7s | 30s |

### Recipe Unlocks
- Level 1: Burger
- Level 2: Burger + Fries
- Level 3: Burger + Fries + Soda
- Level 4: همه

### Order Weights
- Level 1: Burger 100%
- Level 2: Burger 60%, Fries 40%
- Level 3: Burger 40%, Fries 35%, Soda 25%
- Level 4: Burger 40%, Fries 35%, Soda 25%

### Level Success
اگر Orders Served به Target Orders برسد:
- Spawn متوقف شود.
- Level Complete شود.
- Customerهای باقی‌مانده بدون جریمه پاک‌سازی شوند.
- Unlock مرحله بعد اعمال شود.

### Level Failure
اگر Timer به صفر برسد و Target تکمیل نشده باشد:
- Spawn متوقف شود.
- Level Failed شود.
- Results نمایش داده شود.
- Retry مجاز باشد.
- Retry باید Money و Inventory را به Snapshot ابتدای Level برگرداند.

## 14. Pause
وقتی Pause فعال است:
- Player حرکت نکند.
- Customer حرکت نکند.
- Patience کم نشود.
- Level Timer متوقف شود.
- Cooking Timer متوقف شود.
- Spawn متوقف شود.
- UI Pause قابل استفاده بماند.

از `Time.timeScale = 0` یا راهکار سازگار استفاده شود. UIهای لازم باید با Unscaled Time کار کنند.

## 15. Audio Feedback
AudioManager فقط نقش پخش AudioClipهای Assign‌شده را دارد.

Audio Eventها:
- Button Click
- Customer Enter
- Order Accepted
- Ingredient Selected
- Cooking Start
- Perfect
- Good
- Normal
- Food Pickup
- Successful Delivery
- Coin / Payment
- Customer Angry Exit
- Level Complete
- Level Failed

یک Background Music Loop کافی است. اگر Audio Asset آماده نبود، سیستم با Clip خالی بدون Error کار کند.

## 16. Cancellation و Edge Cases
- Customer ممکن است هنگام WaitingForOrder یا WaitingForFood ناراضی خارج شود.
- Order Cancel باید در تمام سیستم‌ها منعکس شود.
- اگر Order در حال Cooking بود، Cooking Job متوقف شود؛ Ingredient مصرف‌شده Refund نشود.
- اگر Order روی Pickup Shelf بود، از Shelf حذف شود.
- اگر Player آن را حمل می‌کرد، Carry پاک شود.
- Seat فقط یک بار آزاد شود.
- Payment فقط یک بار انجام شود.
- Order Delivered دوباره قابل تحویل نباشد.
- دو بار Interact کردن روی Station نباید دو Cooking Job بسازد.
- Inventory هیچ‌وقت منفی نشود.
- پس از Level Complete یا Failed هیچ Gameplay Input دیگری اجرا نشود.
