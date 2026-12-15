# שינויים: ביטול רך (Soft Delete) והיסטוריית הזמנות

## הרעיון
עד עכשיו ביטול הזמנה מחק אותה מהמסד (`Remove`), ולכן היא נעלמה גם מההיסטוריה.
עכשיו ביטול רק משנה את הסטטוס ל-`Cancelled` ושומר מתי ההזמנה בוטלה. ההזמנה נשארת במסד ומופיעה בהיסטוריה.

השרת מחזיר את **כל** ההזמנות של המשתמש ב-`GET api/users/{id}/history`, והסינון לשלושה טאבים נעשה באנגולר:

| טאב | תנאי |
|---|---|
| טיולים קרובים | `status === 'Active' && !isPast` |
| טיולים שעברו | `status === 'Active' && isPast` |
| טיולים שבוטלו | `status === 'Cancelled'` |

---

## הקבצים שהשתנו

### קובץ חדש: `Models/Enums/BookingStatus.cs`
```csharp
public enum BookingStatus { Active, Cancelled }
```

### `Models/Booking.cs`
נוספו שני שדות:
```csharp
public BookingStatus Status { get; set; } = BookingStatus.Active;
public DateTime? CancelledAt { get; set; }
```

### `Data/DataContext.cs`
- `Status` נשמר במסד כטקסט ("Active" / "Cancelled"), כמו `Role`. יש לו ערך ברירת מחדל `Active`, כדי שההזמנות שכבר קיימות במסד יקבלו אותו כשתיווסף העמודה.
- האינדקס הייחודי (`UserId` + `TripId`) חל עכשיו **רק על הזמנות פעילות** (`HasFilter("[Status] = 'Active'")`). כך משתמש שביטל יכול להירשם שוב לאותו טיול, אבל אי אפשר שיהיו לו שתי הזמנות פעילות לאותו טיול.

### `Controllers/BookingsController.cs`
- **`Delete`:** במקום `Remove`, ההזמנה מקבלת `Status = Cancelled` ו-`CancelledAt = DateTime.Now`. נוספה בדיקה: ביטול של הזמנה שכבר בוטלה מחזיר 400.
- **`Post`:** הבדיקה "כבר רשום" סופרת רק הזמנות פעילות. כך אפשר להירשם מחדש אחרי ביטול.
- **`Get` (רשימה):** מחזיר רק הזמנות פעילות, כמו שהתנהג קודם, כשהזמנות מבוטלות נמחקו.

### `Controllers/UsersController.cs`
- **`GetHistory`:** השאילתה לא השתנתה, והיא מחזירה את כל ההזמנות. נוספו לתשובה `Status` ו-`CancelledAt`.
- **`GetInactive`:** משתמש שכל ההזמנות שלו בוטלו נחשב לא פעיל.

### `Linq/UserHistoryDto.cs`
נוספו `Status` (מחרוזת) ו-`CancelledAt`.

### ספירות מקומות וסטטיסטיקות: רק הזמנות פעילות
בלי השינוי הזה, הזמנה מבוטלת הייתה ממשיכה לתפוס מקום בטיול.
- `Models/Trip.cs`: `RegisteredCount`
- `Controllers/TripsController.cs`: `Get`, `Get(id)`, `available` (ספירת המקומות) ו-`participants` (רק משתתפים פעילים)
- `Controllers/StatsController.cs`: `destinations`, `top-trips`, `revenue`

---

## מה לא השתנה, בכוונה
- **`TripsController.Put` / `Delete`:** הבדיקה "יש לטיול הזמנות" ממשיכה לספור **גם הזמנות מבוטלות**. הסיבה: אם הזמנות מבוטלות קשורות לטיול, מחיקה שלו תיכשל בגלל `Restrict`, ושינוי שלו ישנה את מה שמוצג בהיסטוריה.
- `BookingDto` ו-`Get(id)` של הזמנה בודדת לא שונו.

---

## מה צריך לעשות אחרי העתקת הקבצים
ב-Visual Studio: Tools ← NuGet Package Manager ← Package Manager Console:
```
Add-Migration AddBookingStatus
Update-Database
```
כדאי לבדוק במיגרציה שנוצרה שה-`AddColumn` של `Status` כולל `defaultValue: "Active"`.

## בדיקה ב-Swagger
1. `DELETE /api/Bookings/{id}?userId=...` על הזמנה עתידית: אמור לחזור 204.
2. `GET /api/Users/{id}/history`: ההזמנה מופיעה עם `"status": "Cancelled"`.
3. אותו `DELETE` שוב: אמור לחזור 400, "Booking is already cancelled".
4. `POST /api/Bookings` לאותו טיול: הרשמה מחדש מצליחה (201).
5. `GET /api/Trips/{id}`: מספר הרשומים לא כולל את ההזמנה המבוטלת.
