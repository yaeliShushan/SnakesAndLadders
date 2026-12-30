# Snakes and Ladders

משחק קונסול C# מבוסס לוח 10×10. כל שחקן גולל שני קוביות, סכום התוצאות קובע את תנועתו, ומשבצות מיוחדות עשויות להעביר אותו למעלה או למטה.

## חוקי המשחק

- השחקן מתחיל במשבצת 0 והמשחק מסתיים כאשר אחד השחקנים מגיע למשבצת 100 או עובר אותה.
- תור אחד כולל גלגול של שני אובייקטים מסוג `Dice`, שסכום תוצאותיהם מחושב יחד.
- נחיתה על משבצת Ladder מעבירה את השחקן לראשו; נחיתה על משבצת Snak ממחזירה אותו לזנב הנחש`.
- גלישה מעבר למשבצת 100 מקדמת את השחקן למשבצת 100 וגורמת לו לנצח.
- תורות מתחלפים בין השחקנים עד הכרזת מנצח.

## משימה 1 — לוח וקביעות בסיסיות

`Board` יוצר לוח קבוע של 10×10 המשבצות ממוספרות מ־1 עד 100, בשורות מתחלפות בכיוון ימני ושמאלי. `Game` תומך בשני שחקנים ובשני קוביות. רשימת הנחשים והמדרגות, כמו גם שיעורי ההתחלה והסיום, מוגדרת מראש. מנצח הוא השחקן שמיקומו הסופי מגיע ל־100 לפחות.

![לוח Task 1](docs/images/task1-board.png)

## משימה 2 — לוח אקראי ומספר שחקנים

בחירת **Custom game** מאפשרת לבחור מספר שחקנים, מספר נחשים ומספר מדרגות. מספר הנחשים והמדרגות הכולל מוגבל ל־50, וה־UI מגביל את סכום הבחירות לפי מקום פנוי בלוח; גם למספרי שחקנים נדרשים לפחות שניים.

![משחק מותאם אישית](docs/images/task2-custom-game.png)

### אלגוריתם יצירת זוגות אקראיים

`GenerateRandomPairs` בונה רשימה של 10 שורות, שבכל אחת ערכי המשבצות שלה. לכל זוג נבחרים ערכים משתי שורות שונות: תחילה השורות ממוינות לפי כמות המשבצות שנותרה, ולאחר מכן אחת משתי השורות הארוכות נבחרת אקראית בשוויון. מתוך כל שורה נבחר ערך אקראי והערכים הנבחרים מוסרים מהרשימות כדי למנוע שימוש חוזר באותה משבצת באותה זוגיות.

לאחר מכן מספר הזוגות המתאים למספר הנחשים והמדרגות מחולק לשניים: הזוג בעל הערך הגדול מבין השניים משמש לראש נחש והקטן לזנב; בזוגות מדרגות הערך הקטן משמש ל־Start והגדול ל־End. `InitializeSnake` ו־`InitializeLadder` מאמתים שסדר הגובה נכון, ו־`Square.HasSpecialFeature` מונעת הצבת תכונה מיוחדת נוספת על משבצת שכבר תפוסה.

## תרשים מחלקות

| מחלקה | אחריות |
|---|---|
| `Program` | נקודת כניסה ומפעילה את `ConsoleUI`. |
| `ConsoleUI` | מאפשרת בחירת Task 1/2, קליטת שמות ושחקנים והצגת תוצאות תור. |
| `Game` | מנהלת תור, שחקנים נוכחי, שתי קוביות, ניצחון וסיום משחק. |
| `Board` | בונה לוח 10×10 ומקים נחשים ומדרגות קבועים או אקראיים. |
| `Square` | אוגרת ערך משבצת, תכונה מיוחדת ומיקום יעד. |
| `Player` | אוגר שם ומיקום שחקן ומבצע `MoveTo`. |
| `Dice` | מחזיר תוצאה אקראית בין 1 ל־6. |
| `Snake` / `Ladder` | מאגרי ראש/זנב או Start/End. |
| `SpecialFeatureType` | ממנה את סוגי המשבצת המיוחדת. |
| `GoldSquare` | מחלקה קיימת, שאינה משויכת כרגע ללוח (`SpecialFeatureType.Gold` אף הוא אינו בשימוש ב־Board הנוכחי). |

```mermaid
classDiagram
	Program --> ConsoleUI
	ConsoleUI --> Game
	ConsoleUI --> Player
	Game --> Board
	Game --> Dice : dice1
	Game --> Dice : dice2
	Game *-- Player
	Board *-- Square
	Square o-- Snake
	Square o-- Ladder

	class Program {
	}
	class ConsoleUI {
		+InitializeGame()
		-ReadInt()
		-PlayGame()
	}
	class Game {
		-Board board
		-Player[] players
		-Dice dice1
		-Dice dice2
		+PlayTurn() TurnResult
		+GetPlayersPositions()
	}
	class Board {
		+const Size = 10
		+GetDestinationSquare(int)
		+GetSpecialFeature(int)
	}
	class Square {
		+Value
		+GetDestinationSquare()
		+SetSnake(Snake)
		+SetLadder(Ladder)
	}
	class Player {
		+Name
		+Position
		+MoveTo(int)
	}
	class Dice {
		+Roll() int
	}
	class Snake {
		+Head
		+Tail
	}
	class Ladder {
		+Start
		+End
	}
```

## הרצה

דרישות: Visual Studio או `.NET 10 SDK` ומערכת Windows/Linux/macOS הנתמכת ב־SDK.

```bash
dotnet run --project SnakesAndLadders/SnakesAndLadders.csproj
```

בחלון הקונסול בחרו 1 למשחק ברירת המחדל או 2 למשחק מותאם, הזינו שמות שחקנים ולחצו Enter בעת תורם.
