# 05 — TECHNICAL DESIGN DOCUMENT (TDD)

## 1. هدف معماری
معماری باید برای یک بازی کوچک Unity قابل فهم، قابل تست و قابل توسعه باشد.

الگوی پیشنهادی:
- Unity Component-Based Architecture
- مسئولیت مشخص برای هر MonoBehaviour
- ScriptableObject برای Configuration ثابت
- C# Events برای اطلاع‌رسانی تغییرات
- Referenceهای صریح در Inspector
- بدون Singleton عمومی یا Event Bus عمومی

## 2. Project Audit قبل از پیاده‌سازی
Codex ابتدا این موارد را از پروژه فعلی بخواند:
- `ProjectSettings/ProjectVersion.txt`
- Render Pipeline فعلی
- Input Handling فعلی
- Packageهای نصب‌شده
- Sceneهای موجود
- ساختار Assets
- تنظیمات Android Build در صورت وجود

قوانین:
- Unity Version را Upgrade نکند.
- Render Pipeline را عوض نکند.
- Package جدید نصب نکند مگر اینکه الزام واقعی وجود داشته باشد و قبل از آن گزارش دهد.
- فایل‌های موجود را بدون نیاز حذف یا بازنویسی نکند.
- اگر پروژه خالی است، فقط حداقل ساختار لازم را بسازد.

## 3. Scene Architecture
فقط دو Scene:

### MainMenu
- Main Camera
- Canvas
- MainMenuUI
- SettingsPanel
- AudioManager (در صورت نیاز)

### Restaurant
- Main Camera
- GameSystems
- World
- Actors
- UI Canvas
- AudioManager

### Restaurant Hierarchy پیشنهادی
```text
Restaurant
├── Main Camera
├── GameSystems
│   ├── GameFlowController
│   ├── LevelController
│   ├── CustomerSpawner
│   ├── SeatManager
│   ├── OrderManager
│   ├── KitchenController
│   ├── InventoryManager
│   └── EconomyManager
├── World
│   ├── Background
│   ├── Floor
│   ├── Walls
│   ├── Divider
│   ├── DiningArea
│   │   ├── Entrance
│   │   ├── Table_01
│   │   ├── Table_02
│   │   ├── Table_03
│   │   └── CashRegister
│   ├── KitchenArea
│   │   ├── IngredientStorage
│   │   ├── PrepCounter
│   │   ├── Grill
│   │   ├── Fryer
│   │   ├── SodaDispenser
│   │   └── PickupShelf
│   └── CustomerWaypoints
├── Actors
│   └── Player
└── UI
    └── Canvas
```

Customerها در Runtime زیر `CustomersRuntime` ساخته شوند.

## 4. Folder Structure
```text
Assets/
└── _Game/
    ├── Art/
    │   ├── Characters/
    │   ├── Environment/
    │   ├── Food/
    │   ├── Ingredients/
    │   ├── UI/
    │   └── VFX/
    ├── Audio/
    ├── Data/
    │   ├── Ingredients/
    │   ├── Recipes/
    │   ├── SupplyPacks/
    │   └── Levels/
    ├── Prefabs/
    │   ├── Player/
    │   ├── Customers/
    │   ├── Stations/
    │   └── UI/
    ├── Scenes/
    └── Scripts/
        ├── Core/
        ├── Player/
        ├── Interaction/
        ├── Customers/
        ├── Orders/
        ├── Kitchen/
        ├── Inventory/
        ├── Economy/
        ├── Stations/
        ├── UI/
        └── Audio/
```

اگر پروژه از قبل ساختار مناسبی دارد، آن را بی‌دلیل منتقل نکنید؛ ساختار فعلی را با همین تفکیک مسئولیت تطبیق دهید.

## 5. Core Classes

### GameFlowController
مسئول:
- نگهداری GameState
- Start Level
- Pause / Resume
- Level Complete / Failed
- Retry
- Next Level
- Return to Main Menu
- Final Game Complete

نباید منطق Customer، Inventory یا Cooking را داخل خود پیاده‌سازی کند.

### LevelController
مسئول:
- دریافت LevelConfigSO
- مدیریت Timer مرحله
- بررسی Target Orders
- اعلام Success یا Failure
- فعال‌کردن Spawn با توجه به وضعیت مرحله

### GameProgress
یک Runtime Data Class ساده:
- CurrentLevelIndex
- UnlockedLevelIndex
- UnlockedRecipes
- UnlockedEquipment
- TotalRunStats

Save دائمی ندارد؛ فقط در طول اجرای فعلی بازی نگهداری می‌شود.

### LevelSession
Runtime Snapshot و آمار مرحله:
- StartingMoney
- StartingInventory Snapshot
- Revenue
- SupplyExpenses
- OrdersServed
- CustomersLost
- Score
- Satisfaction Sum / Count

در شروع Level Snapshot گرفته شود. Retry آن Snapshot را Restore کند.

## 6. Player Classes

### PlayerController
- دریافت Movement Vector
- Normalize حرکت مورب
- اعمال حرکت روی Rigidbody2D
- مدیریت Facing Direction
- اعلام حرکت/توقف برای Animator

### PlayerInputReader
- خواندن WASD / Arrow Keys
- خواندن Virtual D-Pad یا Joystick
- خواندن Interact
- خواندن Pause
- یک Interface یکسان به PlayerController بدهد.

اگر پروژه Input System جدید دارد، با همان سازگار شوید. اگر Legacy Input فعال است، آن را حفظ کنید. برای این Feature به‌تنهایی Package نصب نکنید.

### PlayerInteractor
- تشخیص Interactableهای نزدیک
- انتخاب نزدیک‌ترین مورد
- نمایش Interaction Prompt
- اجرای Interact روی یک هدف

### PlayerCarryController
- نگهداری OrderId حمل‌شده
- نمایش Food Icon حمل‌شده
- جلوگیری از برداشتن غذای دوم
- پاک‌کردن Carry در Delivery یا Cancel

## 7. Interaction
Interface پیشنهادی:
```csharp
public interface IInteractable
{
    string GetInteractionPrompt();
    bool CanInteract(PlayerInteractionContext context);
    void Interact(PlayerInteractionContext context);
}
```

Interactableهای اصلی:
- CustomerController
- RegisterStation
- PrepStation
- CookingStation
- PickupStation

## 8. Customer Classes

### CustomerSpawner
- خواندن SpawnInterval و MaxActiveCustomers
- درخواست Seat آزاد از SeatManager
- Spawn Prefab مناسب
- توقف Spawn در زمان Pause یا پایان Level
- انتخاب Customer Archetype و Recipe طبق وزن‌های LevelConfig

### SeatManager
- سه Seat ثابت
- Reserve / Release
- جلوگیری از رزرو تکراری
- ارائه Seat آزاد به Spawner

### CustomerController
- Customer State Machine
- حرکت روی Waypointها
- نمایش Order Bubble
- Patience Timer
- Interaction برای Accept Order
- دریافت نتیجه Delivery
- خروج Happy یا Angry
- آزادسازی Seat فقط یک بار

CustomerController نباید مستقیماً قیمت یا Score را محاسبه کند.

## 9. Order Classes

### OrderManager
- ساخت Pending Order
- Accept Order
- نگهداری Orderها
- تغییر Status
- انتخاب Order برای Kitchen
- Mark IngredientsSelected
- Mark Cooking
- Mark Ready
- Mark Carried
- Deliver
- Cancel
- بررسی CustomerId در زمان Delivery

### OrderData
یک C# class ساده، نه MonoBehaviour. داده‌های آن مطابق `03_GAMEPLAY_SYSTEMS.md` باشد.

## 10. Kitchen Classes

### KitchenController
- نگهداری Current Kitchen Order
- دریافت Ingredient Selection
- اعتبارسنجی Recipe
- تأیید مواد اولیه
- انتخاب Station مناسب
- شروع Cooking
- دریافت Cooking Result
- انتقال Order به Ready

فقط یک Order در مرحله آماده‌سازی/پخت فعال باشد.

### CookingTimingController
- مدیریت Timing Bar
- حرکت Marker
- تشخیص Perfect / Good / Normal
- متوقف‌کردن Timer هنگام Pause
- اعلام نتیجه به KitchenController

### CookingStation
- نوع Station را نگهداری کند.
- بررسی کند آیا Recipe فعال با این Station سازگار است.
- در صورت سازگاری، Cooking را شروع کند.

## 11. Inventory & Economy Classes

### InventoryManager
- نگهداری Count هر Ingredient
- Get Count
- Has Ingredients
- TryConsume Ingredients به‌صورت Atomic
- Add Ingredients
- Snapshot / Restore

### EconomyManager
- Money
- Revenue
- Supply Expenses
- Score
- Customer Satisfaction
- TryPurchasePack
- ApplyCustomerPayment
- ApplyLostCustomerPenalty
- محاسبه Net Profit / Net Change

EconomyManager نباید UI را مستقیم کنترل کند.

### SupplyPackSO
داده ثابت هر Pack:
- PackId
- DisplayName
- Icon
- Cost
- Ingredient Quantities
- Required Unlock

## 12. Station Classes
- `RegisterStation`: پنل خرید را باز کند و درخواست خرید را به EconomyManager و InventoryManager بدهد.
- `PrepStation`: پنل انتخاب Order و Ingredient را باز کند.
- `CookingStation`: نوع Station را مشخص و Cooking را آغاز کند.
- `PickupStation`: Ready Orderها را نمایش دهد و امکان Carry یک Order را فراهم کند.

## 13. UI Classes

| Class | Responsibility |
|---|---|
| MainMenuUI | Play, Settings, Quit |
| HUDController | Money, Timer, Score, Orders, Inventory |
| TicketPanelUI | نمایش Ticketهای فعال |
| PrepPanelUI | انتخاب Order و Ingredient |
| RegisterPanelUI | خرید Supply Pack |
| CookingPanelUI | Timing Bar و Result |
| PickupPanelUI | انتخاب غذای آماده |
| PauseMenuUI | Resume, Retry, Settings, Main Menu |
| ResultsPanelUI | نتیجه Level و Final Result |
| InteractionPromptUI | نمایش Prompt |
| TouchControlsUI | ورودی Android |

UI فقط نمایش و دریافت Input را انجام دهد. محاسبات Economy، Order و Inventory در UI نوشته نشود.

## 14. ScriptableObjects

### IngredientSO
- IngredientId
- DisplayName
- Icon

### RecipeSO
- RecipeId
- DisplayName
- FoodIcon
- RequiredIngredients (IngredientSO + Quantity)
- CookingStationType
- CookingDuration
- BaseSellPrice
- UnlockLevel

### SupplyPackSO
- PackId
- DisplayName
- Icon
- Cost
- Ingredient Quantities
- UnlockLevel

### LevelConfigSO
- LevelNumber
- TimeLimit
- TargetOrders
- MaxActiveCustomers
- SpawnInterval
- BasePatience
- AvailableRecipes
- Recipe Weights
- SupplyCostMultiplier
- TimingSpeedMultiplier

Runtime Count، Money و Order Status نباید داخل ScriptableObject تغییر داده شوند.

## 15. Event Communication
از C# Events ساده استفاده شود.

Eventهای پیشنهادی:
- OnMoneyChanged
- OnInventoryChanged
- OnOrderCreated
- OnOrderStatusChanged
- OnCustomerPatienceChanged
- OnCustomerLeft
- OnOrderDelivered
- OnLevelTimerChanged
- OnLevelCompleted
- OnLevelFailed
- OnGameStateChanged

قوانین:
- Eventها فقط برای اطلاع‌رسانی تغییرات باشند.
- UI در OnEnable Subscribe و در OnDisable Unsubscribe کند.
- Event Bus عمومی ساخته نشود.
- Eventها جایگزین تمام Referenceهای صریح نشوند.
- از Circular Dependency اجتناب شود.

## 16. Dependency Wiring
- Referenceهای اصلی با `[SerializeField]` و Inspector متصل شوند.
- از Singleton برای تمام Managerها استفاده نشود.
- از `FindObjectOfType` در Update استفاده نشود.
- Runtime Instantiate فقط برای Customerها و موارد ضروری باشد.
- برای حداکثر سه Customer، Object Pooling لازم نیست.
- تمام Prefab Referenceها و ScriptableObjectها در Inspector قابل مشاهده باشند.

## 17. Game State
```csharp
public enum GameState
{
    MainMenu,
    Playing,
    Paused,
    LevelComplete,
    LevelFailed,
    GameComplete
}
```
State تغییر باید فقط از مسیر GameFlowController انجام شود.

## 18. Error Handling
- Null Referenceها در Inspector به‌وضوح گزارش شوند.
- Missing Recipe / Ingredient Data باعث Crash نشود.
- خرید ناموفق Inventory را تغییر ندهد.
- Consume ناموفق نباید بخشی از Ingredientها را کم کند.
- Payment فقط یک بار انجام شود.
- Customer Seat فقط یک بار آزاد شود.
- Order Cancel شده دوباره Deliver نشود.

## 19. Performance
- حداکثر 3 Customer فعال
- حداکثر 3 Ticket
- حداکثر 3 Ready Food
- یک Cooking Job
- نیازی به ECS، DOTS، Addressables، Pooling Framework یا Optimization پیچیده نیست.

## 20. Definition of Done
- تمام Scriptها Compile شوند.
- Sceneها بدون Missing Reference اجرا شوند.
- تمام Prefabها Reference معتبر داشته باشند.
- Game Flow از Main Menu تا Final Results کار کند.
- Pause تمام Gameplay Timerها را متوقف کند.
- هیچ Runtime Error در Console وجود نداشته باشد.
