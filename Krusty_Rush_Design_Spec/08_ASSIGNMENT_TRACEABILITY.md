# 08 — ASSIGNMENT REQUIREMENTS TRACEABILITY

این سند تضمین می‌کند که طراحی کوچک بازی، هیچ الزام اجباری استاد را حذف نکند.

## 1. الزام‌های اصلی صورت پروژه

| الزام استاد | محل پیاده‌سازی در طراحی | کلاس / بخش |
|---|---|---|
| Unity | پروژه Unity فعلی | Project |
| 2D Top-Down | Camera و World Layout | Main Camera |
| رستوران Krusty Krab | Art و محیط ثابت | Restaurant Scene |
| سالن و میز مشتریان | سه میز | Dining Area / SeatManager |
| آشپزخانه و آماده‌سازی | Prep Counter و Cooking Stations | Kitchen |
| صندوق پرداخت | Cash Register و Supply Shop | RegisterStation |
| پیشخوان تحویل | Pickup Shelf | PickupStation |
| محل ورود و خروج | Entrance / Exit | CustomerSpawner / CustomerController |
| بخش مدیریت مواد اولیه | Inventory Strip و Ingredient Storage | InventoryManager |
| حرکت آزاد بازیکن | Movement و Collision | PlayerController |
| ورود مشتری در بازه زمانی | SpawnInterval | CustomerSpawner |
| جست‌وجوی میز خالی | SeatManager | SeatManager |
| ثبت سفارش بعد از نشستن | Order Bubble و Interact | CustomerController / OrderManager |
| صبر مشتری | Patience Timer | CustomerController |
| ترک رستوران در تأخیر | LeavingAngry | CustomerController |
| پرداخت پس از دریافت غذا | Delivery Payment | EconomyManager |
| غذاهای مختلف | Burger, Fries, Soda | RecipeSO |
| انتخاب مواد اولیه | Prep Panel | KitchenController |
| آماده‌سازی قابل مشاهده و کنترل | Ingredient Selection + Timing Bar | Kitchen |
| زمان مشخص برای غذا | CookingDuration | RecipeSO |
| تحویل غذای درست به مشتری درست | CustomerId Validation | OrderManager |
| موجودی مواد اولیه | Ingredient Counts | InventoryManager |
| کم‌شدن موجودی پس از پخت | Atomic Consume | InventoryManager |
| خرید مواد اولیه | Supply Packs | RegisterStation |
| جلوگیری از پخت بدون موجودی | Ingredient Validation | KitchenController |
| کم‌شدن پول خرید | Purchase Transaction | EconomyManager |
| دریافت پول مشتری | Payment | EconomyManager |
| محاسبه درآمد و هزینه | Revenue / Supply Expenses | EconomyManager |
| نمایش پول | Top HUD | HUDController |
| امتیاز رضایت | Satisfaction | EconomyManager |
| جریمه تأخیر | Late Delivery Penalty | EconomyManager |
| محاسبه عملکرد پایان مرحله | Results Panel | ResultsPanelUI |
| چند مرحله با سختی متفاوت | چهار LevelConfig | LevelController |
| افزایش تعداد مشتری | LevelConfig | CustomerSpawner |
| سفارش متنوع‌تر | Recipe Unlock | Order Selector |
| مدیریت چند سفارش | حداکثر سه Ticket | OrderManager |
| محدودیت منابع و هزینه بیشتر | Level 4 | LevelConfigSO |
| Unlock تجهیزات | Fryer, Soda, Improved Grill, Trophy | GameProgress |
| نمایش Inventory | Bottom HUD | HUDController |
| نمایش Orderها | Ticket Slots | TicketPanelUI |
| نمایش Patience | World-Space Bar | CustomerController |
| نمایش Score و Satisfaction | HUD / Results | EconomyManager |
| Pause Menu | Pause Panel | PauseMenuUI |
| Start / End Screen | Main Menu / Results | MainMenuUI / ResultsPanelUI |

## 2. قابلیت‌های تکمیلی امتیازی

| قابلیت اختیاری استاد | تصمیم نسخه اول | توضیح |
|---|---|---|
| ارتقای تجهیزات برای کاهش زمان | بله، محدود | Improved Grill پس از Level 3 |
| خرید میز بیشتر | خیر | سه میز ثابت؛ Scope کوچک بماند |
| Daily Missions | خیر | خارج از Scope |
| Save / Load | خیر | برای نسخه اول لازم نیست |
| موسیقی و SFX | بله، ساده | یک BGM و چند SFX |
| Main Menu / Settings / Results | بله | منوی ساده |
| ثبت رکورد بهترین عملکرد | خیر | در صورت باقی‌ماندن زمان |
| شخصیت‌های مختلف | بله، محدود | Patrick, Sandy, Squidward با تفاوت Patience |

## 3. الزامات تحویل

| الزام استاد | وضعیت مورد انتظار |
|---|---|
| Upload پروژه در GitHub | اجباری |
| تکمیل Repository با چند Commit | اجباری |
| اضافه‌کردن ایمیل `fbghofrani@yahoo.com` به Collaborators | اجباری |
| اضافه‌کردن ایمیل `djAliCRT@gmail.com` به Collaborators | اجباری |
| ارسال ویدئوی اجرای بازی | اجباری |
| ارسال APK | اجباری |
| ارسال لینک GitHub به `fbgh208@gmail.com` | اجباری |
| CC کردن `djAliCRT@gmail.com` در ایمیل ارسال لینک | اجباری |
| انتشار در کافه‌بازار | اختیاری؛ امتیاز تشویقی 1 نمره |

مهلت طبق صورت پروژه: تا روز امتحان پایان ترم.

## 4. مواردی که نباید با الزام استاد اشتباه گرفته شوند
- Save/Load در فهرست قابلیت‌های تکمیلی است، نه الزام اصلی.
- Daily Mission در فهرست قابلیت‌های تکمیلی است، نه الزام اصلی.
- خرید میز بیشتر در فهرست قابلیت‌های تکمیلی است، نه الزام اصلی.
- پروژه طبق صورت استاد 2D Top-Down است؛ VR سه‌بعدی مطالبه نشده است.
- تعداد دقیق Levelها در PDF به‌صورت مثال چهار مرحله آمده است؛ این طراحی چهار مرحله را انتخاب کرده تا Progression واضح و قابل نمایش باشد.
