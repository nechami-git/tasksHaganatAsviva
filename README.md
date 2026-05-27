# מנהל משימות

אפליקציית ניהול משימות Full-Stack הבנויה עם Angular 21 (צד לקוח) ו-ASP.NET Core 8 (צד שרת).

## סקירה כללית

האפליקציה מציגה רשימת משימות פעילות (Pending / InProgress) הנשלפות ממאגר נתונים מבוסס JSON, המכיל 5,000 משימות שנוצרו אוטומטית.

> **שתי אסטרטגיות טעינה:**
> - **All** – שליפת כל המשימות הפעילות בבת אחת (`/api/tasks/all`). משתמשים בה **רק כשצריך להציג את כל 5,000 המשימות** — לכן מגובה בקאש בזיכרון כדי למנוע קריאת דיסק חוזרת.
> - **Lazy (Pagination)** – טעינה מדורגת של 20 משימות בכל פעם (`/api/tasks/paged`). משתמשים בה **כשאין צורך בכל הנתונים בבת אחת** — מהירה יותר, חוסכת רוחב פס ומתאימה לכמויות נתונים גדולות.

## מבנה הפרויקט

```
Tasks/
├── TasksBE/        # ASP.NET Core 8 Web API
└── TasksFE/        # Angular 21 SPA
```

## טכנולוגיות

| שכבה      | טכנולוגיה                         |
|-----------|-----------------------------------|
| צד לקוח   | Angular 21, Angular CDK, SSR      |
| צד שרת    | ASP.NET Core 8, Swagger           |
| נתונים    | קובץ JSON (`tasks.json`) + Bogus  |
| בדיקות    | Vitest (FE), xUnit (BE)           |

## Backend (TasksBE)

### ארכיטקטורה

ארכיטקטורה שכבתית: Controller → BLL → DAL

```
Controllers/   TasksController          – נקודות קצה REST
BLL/           TaskBLL                  – לוגיקה עסקית, סינון, מדידת זמן
DAL/           TaskRepository           – קריאה/כתיבה של tasks.json; יצירת 5,000 משימות בהרצה ראשונה
DTO/           TaskDTO                  – אובייקט העברת נתונים
Middleware/    ErrorLoggingMiddleware   – טיפול בשגיאות ורישום לוגים
```

### נקודות קצה (API)

| מתודה | נתיב                                  | תיאור                              |
|-------|---------------------------------------|------------------------------------|
| GET   | `/api/tasks/all`                      | כל המשימות הפעילות + זמן שרת       |
| GET   | `/api/tasks/paged?page=1&pageSize=20` | משימות פעילות עם Pagination        |

משימות פעילות = סטטוס `Pending` או `InProgress`.

### הרצת ה-Backend

```bash
cd TasksBE
dotnet run --project Tasks
```

- ממשק Swagger: `https://localhost:7167/swagger`
- HTTP: `http://localhost:5224`

בהרצה הראשונה, קובץ `tasks.json` נוצר אוטומטית עם 5,000 משימות.

## Frontend (TasksFE)

### ארכיטקטורה

```
src/app/
├── core/
│   ├── models/     task.model.ts
│   └── services/   task.ts (TaskService)
└── features/
    └── tasks/
        └── components/
            ├── task-list/      תצוגת רשימת המשימות הראשית
            └── task-summary/   תצוגת סיכום וסטטיסטיקות
```

### הרצת ה-Frontend

```bash
cd TasksFE
npm install
npm start
```

האפליקציה רצה בכתובת: `http://localhost:4200`

## מודל הנתונים

```ts
interface TaskDTO {
  taskID: number;
  title: string;
  status: 'Pending' | 'InProgress' | 'Completed';
  priority: 'Low' | 'Medium' | 'High';
}
```

## CORS

ה-Backend מאפשר בקשות מהכתובות הבאות:
- `http://localhost:4200`
- `http://localhost:8080`
- `http://localhost:3000`
