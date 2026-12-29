# Βάση δεδομένων – Tailored

Οδηγίες για το στήσιμο και την ενημέρωση της βάσης της εφαρμογής.

- **Βάση:** MySQL 8.0 (η εφαρμογή είναι ρυθμισμένη για την έκδοση 8.0.46)
- **Όνομα βάσης:** `Tailored`
- **Πρόσβαση από τον κώδικα:** Entity Framework Core 8.0.1 με Pomelo.EntityFrameworkCore.MySql 8.0.1
- **DbContext:** `Tailored/Views/Data/AppDbContext.cs`
- **Migrations:** `Tailored/Migrations`

Οι πίνακες δεν δημιουργούνται με το χέρι. Τους φτιάχνουν τα migrations με την εντολή `Update-Database`.

## 1. Τι χρειάζεται

- MySQL Server 8.0, να τρέχει στη θύρα 3306
- .NET 8 SDK
- Visual Studio 2022
- MySQL Workbench (προαιρετικό, για αντίγραφα και ελέγχους)

## 2. Σύνδεση με τη βάση

Το `Tailored/appsettings.json` περιέχει κωδικό και γι' αυτό δεν υπάρχει στο GitHub. Αν κατέβασες το project από εκεί, φτιάξε το αρχείο δίπλα στο `Tailored.csproj` με αυτό το περιεχόμενο και βάλε τον χρήστη και τον κωδικό της δικής σου MySQL:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "MySqlConn": "Server=localhost;Port=3306;Database=Tailored;User=root;Password=Ο_ΚΩΔΙΚΟΣ_ΣΟΥ;SslMode=None;AllowPublicKeyRetrieval=True;"
  }
}
```

## 3. Πρώτη εγκατάσταση (δεν υπάρχει βάση)

1. Άνοιξε το `Tailored.sln` στο Visual Studio.
2. **Build > Rebuild Solution**.
3. **Tools > NuGet Package Manager > Package Manager Console**.
4. Στο **Default project** διάλεξε `Tailored`.
5. Τρέξε:

```powershell
Update-Database
```

Η εντολή δημιουργεί τη βάση `Tailored` και όλους τους πίνακες. Ο χρήστης της MySQL πρέπει να έχει δικαίωμα δημιουργίας βάσης.

Η βάση ξεκινά άδεια. Για να δοκιμάσεις την εφαρμογή:

1. Κάνε εγγραφή με επιλεγμένο το **Register as a Hotelier** και πρόσθεσε ξενοδοχείο και δωμάτιο με διαθέσιμες ημερομηνίες.
2. Κάνε εγγραφή ως απλός χρήστης, συμπλήρωσε το ερωτηματολόγιο και κάνε αναζήτηση.

## 4. Ενημέρωση βάσης που υπάρχει ήδη

**Πρώτα αντίγραφο ασφαλείας.** Στο MySQL Workbench: **Server > Data Export**, επίλεξε `Tailored`, **Export to Self-Contained File**, **Start Export**.

Ή από γραμμή εντολών (αν δεν βρίσκεται η εντολή, είναι συνήθως στο `C:\Program Files\MySQL\MySQL Server 8.0\bin`):

```powershell
mysqldump -u root -p --result-file=tailored_backup.sql Tailored
```

Οι φωτογραφίες των δωματίων δεν είναι μέσα στη βάση. Βρίσκονται στο `Tailored/wwwroot/uploads` και χρειάζονται ξεχωριστό αντίγραφο.

**Μετά η ενημέρωση:**

1. Σταμάτησε την εφαρμογή.
2. **Build > Rebuild Solution**.
3. Στο Package Manager Console:

```powershell
Get-Migration
Update-Database
```

Το `Get-Migration` δείχνει ποια migrations έχουν εφαρμοστεί. Το `Update-Database` τρέχει μόνο όσα λείπουν.

### Τι αλλάζει το τελευταίο migration

Το `20261229120000_RemoveVerifyPassword` αφαιρεί τη στήλη `VerifyPassword` από τον πίνακα `User`. Η στήλη κρατούσε την επιβεβαίωση του κωδικού όπως την πληκτρολογούσε ο χρήστης, ενώ χρειάζεται μόνο για τον έλεγχο της φόρμας εγγραφής.

- Τα περιεχόμενα της στήλης διαγράφονται οριστικά.
- Οι χρήστες και οι κωδικοί τους (στήλη `Password`, αποθηκευμένη ως hash) δεν επηρεάζονται.
- Αν δεν εφαρμοστεί, η εγγραφή νέων χρηστών αποτυγχάνει, γιατί η βάση περιμένει τιμή στη στήλη.

## 5. Έλεγχος ότι πέτυχε

Στο MySQL Workbench:

```sql
USE Tailored;
SHOW TABLES;
SELECT COUNT(*) FROM __EFMigrationsHistory;
SHOW COLUMNS FROM `User`;
```

Πρέπει να δεις:

- 7 πίνακες της εφαρμογής και τον `__EFMigrationsHistory`
- 18 migrations
- στον `User` να μην υπάρχει η στήλη `VerifyPassword`

Μετά τρέξε την εφαρμογή και κάνε μια δοκιμαστική εγγραφή και σύνδεση.

## 6. Πίνακες

| Πίνακας | Τι κρατάει |
|---|---|
| `User` | Χρήστες και ξενοδόχοι (`IsHotelier`) |
| `Preference` | Οι απαντήσεις κάθε χρήστη στο ερωτηματολόγιο |
| `Hotel` | Τα ξενοδοχεία και ο ξενοδόχος στον οποίο ανήκουν |
| `Room` | Τα δωμάτια, τα χαρακτηριστικά και η τιμή τους |
| `RoomAvailabilities` | Πότε είναι διαθέσιμο κάθε δωμάτιο |
| `RoomImages` | Οι διαδρομές των φωτογραφιών |
| `Booking` | Οι κρατήσεις |

Ο `__EFMigrationsHistory` ανήκει στο Entity Framework. Μην τον αλλάζεις με το χέρι.

## 7. Συχνά προβλήματα

| Μήνυμα | Τι να κάνεις |
|---|---|
| `Unable to connect to any of the specified MySQL hosts` | Έλεγξε ότι τρέχει η υπηρεσία της MySQL και ότι η θύρα είναι 3306 |
| `Access denied for user` | Λάθος χρήστης ή κωδικός στο `appsettings.json` |
| `Build failed` | Σταμάτησε την εφαρμογή, κάνε Rebuild και διόρθωσε τα λάθη στο Error List |
| `The term 'Update-Database' is not recognized` | Τρέξε την εντολή στο Package Manager Console και όχι σε απλό terminal. Αν επιμένει, κάνε Restore NuGet Packages |
| `Table '...' already exists` | Η βάση έχει πίνακες που δεν έγιναν με αυτά τα migrations. Κράτα αντίγραφο και δοκίμασε με νέο όνομα βάσης στο `appsettings.json` |
| `Field 'VerifyPassword' doesn't have a default value` | Δεν έχει εφαρμοστεί το τελευταίο migration. Τρέξε `Update-Database` |

## 8. Επαναφορά

Από το αντίγραφο: στο MySQL Workbench **Server > Data Import**, **Import from Self-Contained File**, με προορισμό τη βάση `Tailored`.

Αναίρεση μόνο του τελευταίου migration:

```powershell
Update-Database RemoveEthnicityAddIsHotelier
```

Η στήλη `VerifyPassword` επιστρέφει κενή, και ο τωρινός κώδικας δεν μπορεί να κάνει εγγραφές μέχρι να ξανατρέξει το `Update-Database`.

## Χωρίς Visual Studio

Από τον φάκελο που έχει το `Tailored.csproj`:

```powershell
dotnet tool install --global dotnet-ef --version 8.0.1
dotnet ef database update
dotnet run
```
