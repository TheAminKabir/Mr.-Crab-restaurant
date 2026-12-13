# 02 — WORLD LAYOUT & PIXEL ART SPECIFICATION

## 1. ابعاد کلی بازی

| مشخصه | مقدار |
|---|---:|
| Game Reference Resolution | 640×360 px |
| Aspect Ratio | 16:9 |
| Orientation | Landscape |
| Pixels Per Unit | 16 |
| Tilemap Base Tile | 16×16 px |
| Fine Grid | 8×8 px |
| Orthographic Camera Size | 11.25 units |
| Camera Movement | None |
| Camera Zoom | None |
| World View | Entire restaurant visible |

مختصات این سند برحسب Pixel و با مبدأ گوشه بالا-چپ صفحه تعریف شده است:
- X از چپ به راست زیاد می‌شود.
- Y از بالا به پایین زیاد می‌شود.
- تبدیل به Unity World Position:
  - `worldX = (pixelX - 320) / 16`
  - `worldY = (180 - pixelY) / 16`

ابعاد اتاق 640×360 پیکسل است. UI در نوار بالایی و پایینی روی تصویر قرار می‌گیرد؛ بخش اصلی حرکت در محدوده تقریبی Y=40 تا Y=304 است.

## 2. Camera و Display
- دوربین Orthographic و ثابت باشد.
- کل محیط در Reference Resolution دیده شود.
- هیچ Follow، Shake یا Zoom دوربین در نسخه اول لازم نیست.
- برای نسبت‌های تصویر متفاوت، محتوای 16:9 نباید کشیده یا Crop شود. از Letterbox/Pillarbox استفاده شود.
- روی Android، Landscape اجباری باشد.
- Canvas Scaler:
  - UI Scale Mode: Scale With Screen Size
  - Reference Resolution: 640×360
  - Match: 0.5
- Safe Area موبایل برای UI رعایت شود.
- Pixel Perfect Camera یا راهکار معادل سازگار با نسخه فعلی Unity تنظیم شود.

## 3. ساختار کلی نقشه

نقشه به دو بخش تقسیم می‌شود:
- Dining Area در سمت چپ
- Kitchen Area در سمت راست

بین این دو یک Divider وجود دارد که فقط در قسمت پایین یک راه عبور برای بازیکن دارد. مشتری‌ها وارد Kitchen نمی‌شوند.

### نقشه شماتیک

```text
640 x 360 px — TOP-DOWN

┌──────────────────────────────────────────────────────────────────┐
│ HUD: MONEY             LEVEL / TIMER             SCORE / PAUSE    │ 0-32
├──────────────────────────────────────────────────────────────────┤
│                                                                  │
│  ENTRANCE       TABLE 1          TABLE 2       STORAGE PREP GRILL │
│    [DOOR]         [T1]             [T2]          [S]   [P]  [G]   │
│                                                                  │
│                                                   SODA       FRYER│
│  DINING AREA                                      [SD]       [F]  │
│                                                                  │
│       TABLE 3                                                    │
│        [T3]                                  PICKUP SHELF         │
│                                                                  │
│  CASH REGISTER                 PLAYER PASSAGE                    │
│       [R]                         ||                             │
├──────────────────────────────────────────────────────────────────┤
│ ORDER TICKET 1 | ORDER TICKET 2 | ORDER TICKET 3 | INVENTORY      │ 312-360
└──────────────────────────────────────────────────────────────────┘
```

## 4. محدوده‌ها و موانع

| ناحیه | محدوده پیکسلی |
|---|---|
| Room Interior | X: 16–624, Y: 40–304 |
| Dining Area | X: 16–292, Y: 40–304 |
| Divider | X: 300–320 |
| Divider Solid Upper Part | Y: 40–240 |
| Player Passage | X: 300–320, Y: 240–304 |
| Divider Solid Lower Part | Y: 304–320 |
| Kitchen Area | X: 328–624, Y: 40–304 |
| HUD Top Overlay | Y: 0–32 |
| HUD Bottom Overlay | Y: 312–360 |

بازیکن می‌تواند از Passage عبور کند. مشتری‌ها اجازه ورود به Kitchen را ندارند.

## 5. مختصات و ابعاد اشیای محیط

تمام مختصات زیر Center Position برحسب Pixel هستند. اندازه‌ها تقریبی‌اند و Art نهایی می‌تواند چند پیکسل تفاوت داشته باشد، اما Interaction Point و مسیر حرکت باید حفظ شوند.

### Dining Area

| Object | Center (X,Y) | Sprite Size | Interaction / Seat Point |
|---|---:|---:|---:|
| Entrance Door | (44,56) | 32×32 | Customer Spawn: (44,56) |
| Table 1 | (100,116) | 48×32 | Seat: (100,140), Interact: (100,160) |
| Table 2 | (216,116) | 48×32 | Seat: (216,140), Interact: (216,160) |
| Table 3 | (100,220) | 48×32 | Seat: (100,244), Interact: (100,264) |
| Cash Register | (252,260) | 32×32 | Interact: (252,284) |
| Player Spawn | (268,280) | 24×32 | — |

هر Table فقط یک Customer می‌پذیرد. صندلی بخشی از میز است و Collider جداگانه‌ای که راه مشتری را ببندد نداشته باشد.

### Kitchen Area

| Station | Center (X,Y) | Sprite Size | Interaction Point |
|---|---:|---:|---:|
| Ingredient Storage | (360,72) | 32×32 | (360,96) |
| Prep Counter | (440,72) | 48×32 | (440,96) |
| Grill | (560,72) | 32×32 | (560,96) |
| Soda Dispenser | (440,160) | 32×32 | (440,184) |
| Fryer | (560,160) | 32×32 | (560,184) |
| Pickup Shelf | (360,240) | 48×24 | (360,264) |

Ingredient Storage محل بصری نگهداری مواد اولیه است. مدیریت انتخاب Ingredient در پنل Prep Counter انجام می‌شود. Cash Register هم محل خرید Supply Pack است و هم محل ثبت پرداخت‌های مشتریان؛ پرداخت مشتری پس از تحویل صحیح غذا به‌صورت خودکار ثبت می‌شود و یک افکت سکه به سمت صندوق نمایش داده می‌شود. بازیکن برای دریافت پول به تعامل دوم نیاز ندارد.

## 6. Customer Waypoints

از Pathfinding عمومی استفاده نشود. مسیرهای ثابت و دستی برای سه میز کافی است.

### Seat 1 Route
`(44,56) → (44,88) → (64,88) → (64,140) → (100,140)`

### Seat 2 Route
`(44,56) → (44,88) → (180,88) → (180,140) → (216,140)`

### Seat 3 Route
`(44,56) → (44,180) → (64,180) → (64,244) → (100,244)`

برای خروج، مسیر مربوط به همان Seat به‌صورت معکوس اجرا شود و در انتها Customer به Exit برسد.

SeatManager باید Seat آزاد را انتخاب کند. انتخاب می‌تواند بر اساس اولین Seat آزاد یا کوتاه‌ترین Route باشد. اگر هیچ Seat آزادی وجود ندارد، Spawn تا آزادشدن یک Seat به تعویق بیفتد؛ Customer اضافی ساخته نشود.

## 7. ابعاد و Collision

| Asset / Actor | Visual Size | Collision Recommendation |
|---|---:|---|
| Player | 24×32 | Foot Box حدود 12×8 |
| Customer | 24×32 | Foot Box حدود 12×8 |
| Table | 48×32 | Collider مطابق بدنه میز |
| Chair | 16×16 | در صورت نیاز Collider کوچک |
| Register | 32×32 | 24×16 |
| Storage | 32×32 | 24×16 |
| Prep Counter | 48×32 | 40×16 |
| Grill | 32×32 | 24×16 |
| Fryer | 32×32 | 24×16 |
| Soda Dispenser | 32×32 | 24×16 |
| Pickup Shelf | 48×24 | 40×12 |
| Wall / Divider | بر اساس Tile | Static Collider |

Collider شخصیت‌ها باید نزدیک پاها باشد، نه کل Sprite؛ این کار اجازه می‌دهد شخصیت کنار میزها حرکت کند و حس Top-Down طبیعی‌تری داشته باشد.

## 8. Art Direction
- Pixel Art تمیز و بدون Blur.
- پیکسل‌ها باید اندازه یکسان و Grid منظم داشته باشند.
- از Anti-Aliasing و Bilinear Filtering استفاده نشود.
- محیط روشن، رنگارنگ و خوانا باشد.
- Dining و Kitchen باید از نظر رنگ و شکل قابل تشخیص باشند.
- مشتری، غذا و Interactableها باید از کف محیط Contrast کافی داشته باشند.
- افکت‌ها کوچک و خوانا باشند؛ VFX نباید جزئیات Pixel Art را محو کند.

## 9. Sprite Asset List

### Characters
| Asset | Frame Size | Minimum Animation |
|---|---:|---|
| Player | 24×32 | Idle + Walk در چهار جهت؛ Walk حداقل 2 فریم برای هر جهت |
| Patrick | 24×32 | چهار جهت؛ در نسخه اول فریم حرکتی محدود |
| Sandy | 24×32 | چهار جهت؛ در نسخه اول فریم حرکتی محدود |
| Squidward | 24×32 | چهار جهت؛ در نسخه اول فریم حرکتی محدود |

اگر زمان Art محدود بود، اولویت با Player چهارجهته و Customerهای ساده با یک فریم در هر جهت است. Animation اضافه بعد از کامل‌شدن Gameplay ساخته شود.

### Environment
- Floor Tile: 16×16
- Wall Tile: 16×16
- Divider / Counter Tile: 16×16
- Door: 32×32
- Table: 48×32
- Chair: 16×16
- Register: 32×32
- Storage Shelf: 32×32
- Prep Counter: 48×32
- Grill: 32×32
- Fryer: 32×32
- Soda Dispenser: 32×32
- Pickup Shelf: 48×24

### Food & Ingredients
- Food Icon: 16×16 یا 24×24
- Ingredient Icon: 16×16
- Ingredient Icons: Bun, Patty, Lettuce, Potato, Salt, Cup, Syrup
- Food Icons: Krabby Patty, Kelp Fries, Kelp Soda

### UI
- Panel Border / 9-Slice
- Button Normal / Hover / Pressed / Disabled
- Coin Icon
- Clock Icon
- Star Icon
- Pause Icon
- Order Ticket Background
- Patience Bar: Background + Fill
- Timing Bar: Background + Good Zone + Perfect Zone + Marker

## 10. Unity Import Settings

برای تمام Spriteها:
- Texture Type: Sprite (2D and UI)
- Sprite Mode: Single یا Multiple متناسب با فایل
- Pixels Per Unit: 16
- Filter Mode: Point (no filter)
- Compression: None
- Generate Mip Maps: Off
- Wrap Mode: Clamp
- Mesh Type: Full Rect برای Spriteهای UI و مواردی که نیاز به مرز دقیق دارند
- Sprite Atlas فقط در صورت نیاز واقعی؛ اجباری نیست.

برای Sprite Sheet:
- Sprite Mode: Multiple
- Slice بر اساس اندازه Frame واقعی
- Pivot شخصیت‌ها: Bottom Center
- Pivot اشیای محیط: Bottom Center یا Center متناسب با نوع Object
- هیچ Resize یا Recompression خودکار روی Art انجام نشود.

## 11. Sorting

Sorting Layers:
1. Background
2. Floor
3. FloorDecoration
4. Furniture
5. Characters
6. FrontOcclusion
7. VFX
8. UI

Player و Customer با Y-Sorting ساده مرتب شوند تا هرچه پایین‌تر روی صفحه هستند، جلوی اشیای بالاتر دیده شوند. برای قسمت جلویی میز/کانتر که باید روی شخصیت بیاید، Sprite را به Back و Front تقسیم کنید یا FrontOcclusion جدا داشته باشید.

## 12. Art Production Priority

### P0 — برای اولین نسخه قابل بازی
- Floor و Wall
- Player ساده
- سه Table
- تمام Stationها
- سه Customer ساده
- سه Food Icon
- هفت Ingredient Icon

### P1 — برای نسخه قابل ارائه
- Walk Animation بازیکن
- Customer Animation ساده
- انیمیشن Grill / Fryer / Soda
- Coin Feedback
- Perfect Feedback
- Patience Bar
- UI Pixel Art

### P2 — فقط اگر وقت باقی ماند
- ذرات کوچک
- تزئینات دیوار
- انیمیشن‌های اضافی
- جزئیات محیطی غیرتعاملی

Codex باید Placeholderها را به شکلی بسازد که بعداً با Spriteهای نهایی قابل جایگزینی باشند و هیچ Asset نهایی را در کد Hardcode نکند.
