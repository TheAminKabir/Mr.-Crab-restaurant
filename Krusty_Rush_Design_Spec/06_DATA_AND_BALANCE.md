# 06 — DATA & INITIAL BALANCE SPECIFICATION

تمام اعداد این سند Initial Tuning Values هستند؛ هنوز Playtest واقعی نشده‌اند. Codex باید آن‌ها را در ScriptableObject یا Configuration قابل تغییر نگه دارد و از Hardcode کردن در چند کلاس خودداری کند.

## 1. Ingredient Database

| ID | Display Name | Icon | Starting Count |
|---|---|---|---:|
| bun | Bun | Bun Icon | 2 |
| patty | Patty | Patty Icon | 2 |
| lettuce | Lettuce | Lettuce Icon | 2 |
| potato | Potato | Potato Icon | 0 |
| salt | Salt | Salt Icon | 0 |
| cup | Cup | Cup Icon | 0 |
| syrup | Syrup | Syrup Icon | 0 |

Starting Money: **25 Coins**

Starting Inventory شامل مواد اولیه دو Krabby Patty است. مواد اولیه رایگان آغاز بازی هستند و در Supply Expenses آغازین محاسبه نمی‌شوند.

## 2. Recipe Database

| Recipe ID | Name | Ingredients | Station | Cooking Duration | Base Price |
|---|---|---|---|---:|---:|
| krabby_patty | Krabby Patty | Bun×1, Patty×1, Lettuce×1 | Grill | 2.8s | 15 |
| kelp_fries | Kelp Fries | Potato×2, Salt×1 | Fryer | 2.2s | 10 |
| kelp_soda | Kelp Soda | Cup×1, Syrup×1 | Soda Dispenser | 1.5s | 8 |

هر Order دقیقاً یک Recipe دارد.

## 3. Supply Packs

### Burger Supply Pack
- Cost: 18 Coins
- Bun: +3
- Patty: +3
- Lettuce: +3
- Unlock: Level 1

### Fries Supply Pack
- Cost: 12 Coins
- Potato: +6
- Salt: +3
- Unlock: پس از Level 1

### Soda Supply Pack
- Cost: 9 Coins
- Cup: +3
- Syrup: +3
- Unlock: پس از Level 2

در Level 4 قیمت Packها در `SupplyCostMultiplier = 1.2` ضرب و با Ceiling به عدد صحیح رو به بالا گرد شوند:
- Burger: 22
- Fries: 15
- Soda: 11

## 4. Level Configuration

| Parameter | Level 1 | Level 2 | Level 3 | Level 4 |
|---|---:|---:|---:|---:|
| Time Limit | 60s | 70s | 80s | 90s |
| Target Orders | 3 | 4 | 5 | 6 |
| Max Active Customers | 1 | 2 | 3 | 3 |
| Spawn Interval | 14s | 11s | 9s | 7s |
| Base Patience | 45s | 40s | 35s | 30s |
| Supply Cost Multiplier | 1.0 | 1.0 | 1.0 | 1.2 |
| Timing Speed Multiplier | 1.0 | 1.0 | 1.0 | 1.15 |

Timer از شروع Level فعال می‌شود. Spawn اولین Customer پس از کوتاه‌ترین تأخیر قابل تنظیم انجام شود؛ مقدار پیشنهادی 2 ثانیه.

## 5. Recipe Unlock & Order Weights

| Level | Available Recipes | Order Weights |
|---|---|---|
| 1 | Burger | Burger 100% |
| 2 | Burger, Fries | Burger 60%, Fries 40% |
| 3 | Burger, Fries, Soda | Burger 40%, Fries 35%, Soda 25% |
| 4 | Burger, Fries, Soda | Burger 40%, Fries 35%, Soda 25% |

Random selection فقط از Recipeهای Unlock‌شده انجام شود.

## 6. Customer Archetypes

| Archetype | Patience Multiplier | Selection |
|---|---:|---|
| Patrick | 1.15 | Random |
| Sandy | 1.00 | Random |
| Squidward | 0.85 | Random |

هیچ Ability یا رفتار دیگری برای Customer Archetypeها پیاده‌سازی نشود.

Effective Patience:
`Level Base Patience × Customer Patience Multiplier`

## 7. Cooking Timing Values

| Recipe | Base Duration | Perfect Zone | Good Zone |
|---|---:|---:|---:|
| Burger | 2.8s | 12% of bar | 32% total bar |
| Fries | 2.2s | 12% of bar | 32% total bar |
| Soda | 1.5s | 12% of bar | 32% total bar |

- Marker از 0 تا 1 حرکت کند.
- Perfect Zone در بخش پایانی Bar قرار گیرد.
- Good Zone دو طرف Perfect Zone را در بر بگیرد.
- Outside Zone نتیجه Normal است.
- عدم Input تا پایان Bar نتیجه Normal است.
- Level 4 Timing Speed Multiplier = 1.15.
- Improved Grill پس از Level 3 فقط برای Burger اعمال شود: Cooking Duration را 10٪ کاهش دهد. این Upgrade نباید Perfect Zone را آن‌قدر بزرگ کند که Mini-game بی‌معنا شود.

## 8. Economy Values

### Payment
| Quality | Tip |
|---|---:|
| Perfect | +3 Coins |
| Good | +1 Coin |
| Normal | +0 |

Total Payment = Recipe Base Price + Tip.

### Purchase
هزینه Supply Pack هنگام خرید از Money کم و در Supply Expenses ثبت شود.

### Lost Customer
- Score Penalty: -50
- Money Penalty: -5
- No Revenue
- Satisfaction: 0
- Money Floor: 0

### Late Delivery
اگر Patience Remaining Ratio هنگام تحویل `<= 0.20` باشد:
- سفارش موفق باقی می‌ماند.
- Tip حذف می‌شود.
- Speed Bonus حذف می‌شود.
- Score Penalty: -20
- Satisfaction پایین‌تر محاسبه می‌شود.

## 9. Score Values

| Event | Score |
|---|---:|
| Successful Delivery | +100 |
| Perfect Cooking | +30 |
| Good Cooking | +15 |
| Normal Cooking | +0 |
| Fast Delivery Bonus (>75% patience left) | +30 |
| Medium Delivery Bonus (>50%) | +20 |
| Slow Delivery Bonus (>20%) | +10 |
| Late Delivery (<=20%) | -20 |
| Lost Customer | -50 |

فقط یکی از Speed Bonusها اعمال شود.

## 10. Satisfaction

Satisfaction برای هر Delivered Customer:
- Patience Remaining >75%: Base 90
- >50% تا 75%: Base 80
- >20% تا 50%: Base 65
- <=20%: Base 45

Quality Modifier:
- Perfect: +10
- Good: +5
- Normal: +0

Final Satisfaction:
`Clamp(Base + Quality Modifier, 0, 100)`

Customer Lost:
- Satisfaction = 0

Average Satisfaction:
مجموع Satisfaction تمام Customerهای پایان‌یافته تقسیم بر تعداد آن‌ها. اگر هیچ Customerی پایان نیافته بود، صفر نمایش داده شود.

## 11. Star Rating

Star Rating فقط پس از Success محاسبه شود:
- 1 Star: Target Orders تکمیل شده باشد.
- 2 Stars: Average Satisfaction >= 70 و Score >= TargetOrders × 120.
- 3 Stars: Average Satisfaction >= 85، هیچ Customer Lost نشده باشد و Score >= TargetOrders × 150.

اگر Level Failed شد، 0 Star.

## 12. Unlock Rewards

| After Level | Reward |
|---|---|
| Level 1 | Unlock Fryer + Fries Recipe؛ Starter Stock: Potato +4, Salt +2 |
| Level 2 | Unlock Soda Dispenser + Soda Recipe؛ Starter Stock: Cup +2, Syrup +2 |
| Level 3 | Unlock Improved Grill؛ Burger Cooking Duration -10% |
| Level 4 | Golden Grill Decoration / Trophy (Cosmetic) |

Starter Stock Reward فقط یک بار هنگام Unlock دریافت شود. Retry نباید Reward را دوباره اضافه کند.

## 13. Example Economy Run

این مثال صرفاً برای بررسی اولیه اقتصاد است، نه تضمین نتیجه Playtest.

- شروع: 25 Coins، دو Burger Kit
- Level 1: خرید Burger Pack به قیمت 18؛ سه سفارش Burger با درآمد پایه 45؛ موجودی پول تقریبی پس از Tipها: 52 یا بیشتر.
- Level 2: بازیکن در صورت نیاز Fries Pack و Burger Pack می‌خرد.
- Level 3: Soda باز می‌شود و بازیکن برای ادامه موجودی لازم را خریداری می‌کند.
- Level 4: Supply Cost افزایش می‌یابد.

اقتصاد باید طوری تست شود که بازیکن با اجرای معمولی و بدون شکست‌های پی‌درپی در مرحله بعدی به Softlock نرسد. اگر Softlock دیده شد، ابتدا Pack Cost یا Starter Stock را تنظیم کنید؛ سیستم Loan یا Currency جدید اضافه نکنید.

## 14. Runtime Snapshot

در شروع هر Level:
- Money Snapshot
- Inventory Snapshot
- Unlock State Snapshot
- Level Stats Reset

در Retry:
- Money به Snapshot ابتدای Level برگردد.
- Inventory به Snapshot ابتدای Level برگردد.
- Unlockهای به‌دست‌آمده پیش از Level حفظ شوند.
- آمار همان Level Reset شود.
- Customer و Orderهای قبلی پاک شوند.

در شروع New Run از Main Menu:
- Level 1
- Money = 25
- Starting Inventory = دو Burger Kit
- فقط Burger Unlock باشد.
