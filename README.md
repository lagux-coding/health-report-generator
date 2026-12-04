# CTMEDTECH — One-Page Preventive Health Report (50+)

**Live Demo:** https://ctmedtech.kusl.io.vn/ *(uses fictional assessment data only)*

A lightweight web application for preventive-health clinics serving clients aged 50+. It imports blood-test CSV batches, classifies each lab record (`Ready`, `MissingData`, `NeedsReview`), provides a doctor review and approval step, and generates printable **one-page A4** client reports.

> All records in `resources/lab_batch.csv` and the live demo are fictional assessment data.

---

## 1. Tech Stack

- **Backend:** ASP.NET Core Web API (.NET 10), Entity Framework Core (PostgreSQL / Npgsql), AutoMapper, 3-layer architecture (`Controllers` → `Services` → `Repositories` + `UnitOfWork`).
- **Frontend:** React 19 + TypeScript + Vite.
- **Automated Tests:** xUnit (`CTMEDTECH.Tests`).

---

## 2. Environment Setup (`.env`)

Create a `.env` file in the repository root from `.env.example`:

```powershell
Copy-Item .env.example .env
```

Configure your PostgreSQL connection and ports in `.env`:

```env
DB_HOST=your-postgres-host
DB_PORT=5432
DB_NAME=ctmedtech_db
DB_USER=postgres
DB_PASSWORD=your_password
DB_SSL_MODE=Require

ASPNETCORE_ENVIRONMENT=Production
CORS_ALLOWED_ORIGINS=http://localhost:5173,http://127.0.0.1:5173,http://localhost:3080

BACKEND_HOST_PORT=5280
FRONTEND_HOST_PORT=3080

# Backend URL used by the Vite frontend:
VITE_API_BASE_URL=http://localhost:5280
```

*(EF Core migrations run automatically on application startup via `db.Database.Migrate()`.)*

---

## 3. One-Command Run (Docker Compose)

Requires Docker Desktop / Docker Engine:

```bash
docker compose up -d --build
```

Once running:
- Web UI: `http://localhost:3080`
- Backend API: `http://localhost:5280`

### Local Development (without Docker)

- **Terminal 1 — Backend** (set `VITE_API_BASE_URL=https://localhost:7037` in `.env`):
  ```bash
  dotnet run --project CTMEDTECH.api/CTMEDTECH.api/CTMEDTECH.api.csproj
  ```
- **Terminal 2 — Frontend**:
  ```bash
  npm --prefix client install && npm --prefix client run dev
  ```
  Open `http://localhost:5173` (Swagger UI in Development: `https://localhost:7037/swagger`).

---

## 4. Running Automated Tests

```bash
dotnet test CTMEDTECH.api/CTMEDTECH.api.slnx
```

The test suite includes **34 unit tests** covering:
- Unit normalization & conversions (`g/L ↔ g/dL`, `µmol/L` / `umol/L ↔ mg/dL`, `mmol/L ↔ mg/dL`, `mg/L ↔ mg/dL`, case-insensitive & trimmed matching, rejection of unsupported units).
- Exact chronological age (`(sample_date - dob).DayNumber / 365.25`) and biological age calculations verified against the brief's reference outputs (`BGT-001` and `BGT-002`).
- Record status classification (`Ready`, `MissingData`, `NeedsReview`), withholding biological age calculation for invalid/out-of-range records, handling non-numeric values (`<0.2`), missing fields/units, same-day duplicate conflicts, and cross-date demographic conflicts.
- Doctor-discussion flag thresholds (`Albumin < 35`, `Glucose >= 7.0`, `CRP > 5`, `RDW >= 14.5`) and AutoMapper configuration validation.

---

## 5. Usage Flow & Printing PDFs

1. Open the home page, select a `.csv` file (e.g. `resources/lab_batch.csv`), and click **Nhập tệp**.
2. Review the classified client table (**Sẵn sàng**, **Thiếu dữ liệu**, **Cần kiểm tra lại**) with detailed reasons.
3. Click **Bác sĩ xem** to inspect original CSV values/units alongside standardized values and clinical flags; for **Sẵn sàng** records, click **Duyệt báo cáo** and confirm.
4. Once approved, click **In báo cáo** → **In / Xuất PDF (A4)** from the browser (select paper size **A4**).

---

## 6. Project Structure

```text
├── CTMEDTECH.api/
│   ├── CTMEDTECH.api.slnx
│   ├── Dockerfile
│   ├── CTMEDTECH.api/        # ASP.NET Core API (Controllers, Services, Repositories, Domain, Migrations)
│   └── CTMEDTECH.Tests/      # xUnit test suite (34 tests)
├── client/                   # React + TypeScript + Vite frontend
├── resources/                # Assessment brief and sample lab_batch.csv
├── docker-compose.yml
├── .env.example
├── README.md
└── GHI-CHU.md
```
