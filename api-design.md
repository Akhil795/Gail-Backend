# GAIL Asset Management — API Design
# Stack: ASP.NET Core Web API + MySQL (EF Core)
# Pattern: REST, JWT Auth, Soft Delete, Multipart file uploads

## Project Structure

```
GailAMS/
├── GailAMS.sln
├── GailAMS.API/               ← ASP.NET Core Web API (startup + controllers)
│   ├── Controllers/
│   ├── Middleware/            ← JWT auth, exception handler
│   └── Program.cs
├── GailAMS.Application/       ← Services, DTOs, Interfaces (no DB dependency)
│   ├── Services/
│   ├── DTOs/
│   └── Interfaces/
├── GailAMS.Domain/            ← Entity classes (mirrors schema tables)
│   └── Entities/
├── GailAMS.Infrastructure/    ← EF Core DbContext, Repositories, File Storage
│   ├── Data/
│   ├── Repositories/
│   └── FileStorage/
└── GailAMS.Web/               ← ASP.NET Core MVC (Razor Views, consumes API)
    ├── Controllers/
    ├── Views/
    └── wwwroot/
```

---

## Base URL
```
/api/v1
```

## Auth header (all protected routes)
```
Authorization: Bearer <jwt_token>
```

---

## 1. AUTH

| Method | Endpoint              | Description              |
|--------|-----------------------|--------------------------|
| POST   | /auth/login           | Login → returns JWT      |
| POST   | /auth/logout          | Invalidate token          |
| GET    | /auth/me              | Logged-in user profile   |
| POST   | /auth/change-password | Change own password      |

### POST /auth/login
```json
Request:  { "username": "admin", "password": "****" }
Response: { "token": "jwt...", "user": { "id", "name", "role", "permissions": [] } }
```

---

## 2. DASHBOARD

| Method | Endpoint          | Description                        |
|--------|-------------------|------------------------------------|
| GET    | /dashboard/stats  | All dashboard counters in one call |

### GET /dashboard/stats
```json
Response: {
  "totalAssets": 7859,
  "totalConsumables": 133,
  "preventiveMaintenance": 5,
  "buyback": 57,
  "availableConsumables": 101,
  "lowStockConsumables": 133,
  "totalUsers": 17,
  "totalEmployees": 1248
}
```

---

## 3. ADMIN MANAGEMENT

### 3.1 Departments
| Method | Endpoint              | Description        |
|--------|-----------------------|--------------------|
| GET    | /departments          | List (paged+search)|
| POST   | /departments          | Create             |
| PUT    | /departments/{id}     | Update             |
| DELETE | /departments/{id}     | Soft delete        |

**GET /departments** query params: `search`, `page`, `pageSize`

```json
POST/PUT body: { "name": "CGD-PROJECT" }
```

---

### 3.2 Roles
| Method | Endpoint                    | Description                       |
|--------|-----------------------------|-----------------------------------|
| GET    | /roles                      | List (paged+search)               |
| GET    | /roles/{id}                 | Detail with departments+locations |
| POST   | /roles                      | Create with dept+loc assignments  |
| PUT    | /roles/{id}                 | Update                            |
| DELETE | /roles/{id}                 | Soft delete                       |
| GET    | /roles/{id}/permissions     | Permissions assigned to role      |
| PUT    | /roles/{id}/permissions     | Set permissions for role          |

```json
POST /roles body:
{
  "name": "ASSET ENTRY UP",
  "departmentIds": [1, 2, 5],
  "locationIds": [3, 7, 12]
}

PUT /roles/{id}/permissions body:
{
  "permissionIds": [1, 5, 7, 12, 18]
}
```

---

### 3.3 Permissions
| Method | Endpoint      | Description         |
|--------|---------------|---------------------|
| GET    | /permissions  | List all (no paging)|

---

### 3.4 Users
| Method | Endpoint                      | Description             |
|--------|-------------------------------|-------------------------|
| GET    | /users                        | List (paged+search)     |
| GET    | /users/{id}                   | Detail                  |
| POST   | /users                        | Create                  |
| PUT    | /users/{id}                   | Update                  |
| DELETE | /users/{id}                   | Soft delete             |
| PATCH  | /users/{id}/toggle-status     | Enable/Disable          |
| GET    | /users/{id}/password          | View password (admin)   |

```json
POST /users body:
{
  "name": "Shivank",
  "username": "shivank01",
  "email": "s@gail.co.in",
  "mobile": "9876543210",
  "roleId": 2,
  "password": "****"
}
```

---

## 4. LOCATION MANAGEMENT

### 4.1 Stores
| Method | Endpoint          | Description         |
|--------|-------------------|---------------------|
| GET    | /stores           | List (paged+search) |
| GET    | /stores/dropdown  | All for dropdowns   |
| POST   | /stores           | Create              |
| PUT    | /stores/{id}      | Update              |
| DELETE | /stores/{id}      | Soft delete         |

**GET /stores** query: `state`, `search`, `page`, `pageSize`

```json
POST/PUT body: { "state": "Jharkhand", "name": "RANCHI-IT STORE", "remarks": "" }
```

---

### 4.2 Locations
| Method | Endpoint              | Description         |
|--------|-----------------------|---------------------|
| GET    | /locations            | List (paged+search) |
| GET    | /locations/{id}       | Detail              |
| GET    | /locations/dropdown   | All for dropdowns   |
| POST   | /locations            | Create              |
| PUT    | /locations/{id}       | Update              |
| DELETE | /locations/{id}       | Soft delete         |

**GET /locations** query: `state`, `storeId`, `search`, `page`, `pageSize`

```json
POST/PUT body:
{
  "name": "GUWAHATI BGPL",
  "address": "...",
  "state": "Assam",
  "storeId": 4,
  "gstNo": "GSTIN...",
  "plantCode": "BGPL01",
  "glCode": "GL001",
  "contactPerson": "Rajan",
  "remarks": ""
}
```

---

### 4.3 Sub Locations
| Method | Endpoint                  | Description                  |
|--------|---------------------------|------------------------------|
| GET    | /sub-locations            | List (paged+search)          |
| GET    | /sub-locations/dropdown   | All (optionally by locationId)|
| POST   | /sub-locations            | Create                       |
| PUT    | /sub-locations/{id}       | Update                       |
| DELETE | /sub-locations/{id}       | Soft delete                  |

**GET /sub-locations** query: `locationId`, `search`, `page`, `pageSize`

```json
POST/PUT body: { "locationId": 3, "name": "OIC ROOM", "remarks": "" }
```

---

## 5. EMPLOYEE MANAGEMENT

### 5.1 Employment Types
| Method | Endpoint                       | Description         |
|--------|--------------------------------|---------------------|
| GET    | /employment-types              | List (paged+search) |
| GET    | /employment-types/dropdown     | All for dropdowns   |
| POST   | /employment-types              | Create              |
| PUT    | /employment-types/{id}         | Update              |
| DELETE | /employment-types/{id}         | Soft delete         |

---

### 5.2 Employees
| Method | Endpoint                 | Description              |
|--------|--------------------------|--------------------------|
| GET    | /employees               | List (paged+filtered)    |
| GET    | /employees/{id}          | Detail                   |
| GET    | /employees/search        | Search by name or CPF No |
| POST   | /employees               | Create                   |
| PUT    | /employees/{id}          | Update                   |
| DELETE | /employees/{id}          | Soft delete              |

**GET /employees** query: `employmentTypeId`, `locationId`, `subLocationId`, `departmentId`, `designation`, `grade`, `search`, `page`, `pageSize`

**GET /employees/search** query: `q` (name or CPF No) — used for typeahead in Issue Asset/Consumable forms

```json
POST/PUT body:
{
  "employmentTypeId": 1,
  "cpfNo": "00000374",
  "name": "RUPENDRA BASUMATARY",
  "contactNo": "9435358962",
  "email": "rupendra@GAIL.CO.IN",
  "designation": "MANAGER (CONSTRUCTION)",
  "departmentId": 5,
  "grade": "E3",
  "dateOfBirth": "1965-08-16",
  "joiningDate": "2010-10-10",
  "terminationDate": null,
  "locationId": 8,
  "subLocationId": 2,
  "hodEmployeeId": 14
}
```

---

## 6. ASSET MANAGEMENT

### 6.1 Asset Types
| Method | Endpoint                       | Description                            |
|--------|--------------------------------|----------------------------------------|
| GET    | /asset-types                   | List (paged+search)                    |
| GET    | /asset-types/{id}              | Detail                                 |
| GET    | /asset-types/distinct-names    | Distinct type names (e.g. PC, DISPLAY) |
| GET    | /asset-types/distinct-makes    | Distinct makes filtered by type name   |
| GET    | /asset-types/distinct-models   | Distinct models filtered by type+make  |
| GET    | /asset-types/dropdown          | Full list for dropdowns (id+label)     |
| POST   | /asset-types                   | Create (multipart/form-data)           |
| PUT    | /asset-types/{id}              | Update (multipart/form-data)           |
| DELETE | /asset-types/{id}              | Soft delete                            |

**GET /asset-types/distinct-makes** query: `typeName`
**GET /asset-types/distinct-models** query: `typeName`, `make`

```
POST/PUT /asset-types  — multipart/form-data:
  image         (file, optional)
  document      (file, optional)
  name          string
  otherInfo     string
  make          string
  model         string
  specification string
  warrantyAmcStatus  enum
  warrantyAmcStartDate date
  warrantyAmcEndDate   date
  vendorName    string
  vendorAddress string
  vendorContractNo   string *
  vendorEmail   string
  vendorContactNo    string *
  purchased     enum *
  unitPurchasedValue decimal
  productiveLife     string *
  documentRemarks    string
  remarks       string
  locationId    int
```

---

### 6.2 Assets
| Method | Endpoint                        | Description                              |
|--------|---------------------------------|------------------------------------------|
| GET    | /assets                         | List (paged+filtered)                    |
| GET    | /assets/{id}                    | Detail                                   |
| GET    | /assets/available               | Available assets for issue dropdown      |
| POST   | /assets                         | Create (multipart/form-data)             |
| PUT    | /assets/{id}                    | Update                                   |
| DELETE | /assets/{id}                    | Soft delete                              |
| POST   | /assets/generate-barcode/{id}   | Generate & save barcode ID               |

**GET /assets** query: `assetTypeId`, `make`, `model`, `storeId`, `status`, `search`, `page`, `pageSize`
**GET /assets/available** query: `assetTypeId`, `make`, `model` — returns serial numbers for issue form

```
POST/PUT /assets — multipart/form-data:
  assetImage      (file)
  serialNoImage   (file)
  qrCodeImage     (file)
  assetTypeId     int *
  storeId         int *
  serialNo        string *
  companyCode     string *
  capitalizedPlantCode string *
  sapAssetId      string *
  acquisition     text
  remarks         text
```

---

### 6.3 Issue Assets
| Method | Endpoint                                   | Description                        |
|--------|--------------------------------------------|------------------------------------|
| GET    | /issue-assets                              | List (paged+filtered)              |
| GET    | /issue-assets/{id}                         | Detail with all line items         |
| POST   | /issue-assets                              | Create header + items in one call  |
| PUT    | /issue-assets/{id}/upload-requisition      | Upload requisition file            |
| PUT    | /issue-assets/{id}/upload-receipt          | Upload receipt file                |
| GET    | /issue-assets/{id}/print-receipt           | Print receipt (returns HTML/PDF)   |

**GET /issue-assets** query: `employmentTypeId`, `employeeId`, `fromDate`, `toDate`, `search`, `page`, `pageSize`

```json
POST /issue-assets body:
{
  "employmentTypeId": 1,
  "employeeId": 42,
  "hodEmployeeId": 14,
  "items": [
    {
      "assetId": 101,
      "standbyReplacement": "None",
      "isCommon": false,
      "remarks": ""
    },
    {
      "assetId": 102,
      "standbyReplacement": "Standby",
      "isCommon": false,
      "remarks": "spare unit"
    }
  ]
}
```

---

### 6.4 Return Assets
| Method | Endpoint                                  | Description                           |
|--------|-------------------------------------------|---------------------------------------|
| GET    | /return-assets                            | List (paged+filtered)                 |
| GET    | /return-assets/{id}                       | Detail                                |
| GET    | /return-assets/pending                    | Assets currently issued to employee   |
| POST   | /return-assets                            | Create return (marks items returned)  |
| PUT    | /return-assets/{id}/upload-receipt        | Upload return receipt                 |
| GET    | /return-assets/{id}/print-receipt         | Print receipt                         |

**GET /return-assets/pending** query: `employmentTypeId`, `employeeId`

```json
POST /return-assets body:
{
  "employmentTypeId": 1,
  "employeeId": 42,
  "hodEmployeeId": 14,
  "items": [
    { "issueAssetItemId": 55, "assetId": 101, "remarks": "" }
  ]
}
```

---

### 6.5 QR Code / Barcode
| Method | Endpoint              | Description                          |
|--------|-----------------------|--------------------------------------|
| POST   | /assets/print-codes   | Generate print page for QR/Barcode   |

```json
POST /assets/print-codes body:
{
  "option": "Barcode",   // or "QRCode"
  "assetIds": [101, 102, 103]
}
Response: PDF or HTML print page
```

---

## 7. CONSUMABLE MANAGEMENT

### 7.1 Consumables
| Method | Endpoint                           | Description                         |
|--------|------------------------------------|-------------------------------------|
| GET    | /consumables                       | List (paged+filtered)               |
| GET    | /consumables/{id}                  | Detail                              |
| GET    | /consumables/distinct-types        | Distinct consumable types by asset  |
| GET    | /consumables/distinct-makes        | Distinct makes by type              |
| GET    | /consumables/distinct-models       | Distinct models by type+make        |
| GET    | /consumables/stock-info            | Stock qty for issue form (auto-fill)|
| POST   | /consumables                       | Create                              |
| PUT    | /consumables/{id}                  | Update                              |
| DELETE | /consumables/{id}                  | Soft delete                         |

**GET /consumables** query: `assetTypeId`, `make`, `model`, `storeId`, `search`, `page`, `pageSize`
**GET /consumables/stock-info** query: `consumableId` → returns `{ stockQty }`
**GET /consumables/distinct-types** query: `assetTypeId`, `make`, `model`

```json
POST/PUT /consumables body:
{
  "assetTypeId": 3,
  "storeId": 2,
  "consumableType": "TONER",
  "consumableMake": "HP",
  "consumableModel": "CF226A",
  "contractNo": "GAIL/XXX/001",
  "warrantyStatus": "Warranty",
  "warrantyStartDate": "2024-01-01",
  "warrantyEndDate": "2025-01-01",
  "vendorName": "ABC Supplies",
  "vendorAddress": "...",
  "vendorEmail": "v@abc.com",
  "vendorContactNo": "9876543210",
  "contractQty": 50,
  "stockQty": 50,
  "lowStockThreshold": 10,
  "purchased": "Yes",
  "remarks": ""
}
```

---

### 7.2 Issue Consumables
| Method | Endpoint                                      | Description                     |
|--------|-----------------------------------------------|---------------------------------|
| GET    | /issue-consumables                            | List (paged+filtered)           |
| GET    | /issue-consumables/{id}                       | Detail with line items          |
| POST   | /issue-consumables                            | Create (decrements stock_qty)   |
| PUT    | /issue-consumables/{id}/upload-requisition    | Upload requisition              |
| PUT    | /issue-consumables/{id}/upload-receipt        | Upload receipt                  |
| GET    | /issue-consumables/{id}/print-receipt         | Print receipt                   |

**GET /issue-consumables** query: `employmentTypeId`, `employeeId`, `fromDate`, `toDate`, `search`, `page`, `pageSize`

```json
POST /issue-consumables body:
{
  "employmentTypeId": 1,
  "employeeId": 42,
  "hodEmployeeId": 14,
  "items": [
    {
      "consumableId": 7,
      "allotQty": 2,
      "consumableSn": "SN-001",
      "remarks": ""
    }
  ]
}
```

---

## 8. PREVENTIVE MAINTENANCE

### 8.1 PM Schedules
| Method | Endpoint                       | Description         |
|--------|--------------------------------|---------------------|
| GET    | /preventive-maintenances       | List (paged+search) |
| GET    | /preventive-maintenances/{id}  | Detail              |
| POST   | /preventive-maintenances       | Create              |
| PUT    | /preventive-maintenances/{id}  | Update              |
| DELETE | /preventive-maintenances/{id}  | Soft delete         |

```json
POST/PUT body:
{
  "assetTypeId": 5,
  "pmScheduleFrequencyMonths": 3
}
```

---

### 8.2 PM Activities
| Method | Endpoint                              | Description                           |
|--------|---------------------------------------|---------------------------------------|
| GET    | /pm-activities                        | List (paged+filtered)                 |
| POST   | /pm-activities                        | Log a PM activity (multipart)         |
| GET    | /pm-activities/print-format           | Generate PM format for employee       |

**GET /pm-activities** query: `employeeId`, `pmId`, `engineer`, `fromDate`, `toDate`, `page`, `pageSize`
**GET /pm-activities/print-format** query: `employeeId`

```
POST /pm-activities — multipart/form-data:
  preventiveMaintenanceId  int *
  employeeId               int *
  pmDoneBy                 string * (engineer name)
  pmDoneDate               datetime
  pmReport                 file *
```

---

## 9. REPORTS

All report endpoints support `?export=excel` to download as `.xlsx`

| Method | Endpoint                               | Filters                                                             |
|--------|----------------------------------------|---------------------------------------------------------------------|
| GET    | /reports/users                         | `locationId`, `departmentId`                                        |
| GET    | /reports/employees                     | `employmentTypeId`, `locationId`, `subLocationId`, `grade`, `departmentId`, `designation`, `joiningFrom`, `joiningTo`, `dobFrom`, `dobTo`, `reportType` (Summary/Detail) |
| GET    | /reports/assets                        | `assetTypeId`, `make`, `model`, `warrantyStatus`, `storeId`, `locationId`, `reportType`, `allocation` (All/Issued/Available) |
| GET    | /reports/asset-transfers               | `employeeId`, `assetTypeId`, `fromDate`, `toDate`                  |
| GET    | /reports/issue-assets                  | `employmentTypeId`, `employeeId`, `assetTypeId`, `fromDate`, `toDate` |
| GET    | /reports/consumables                   | `assetTypeId`, `make`, `model`, `storeId`                          |
| GET    | /reports/consumable-issues             | `employmentTypeId`, `employeeId`, `fromDate`, `toDate`             |
| GET    | /reports/consumable-availability       | `storeId`, `assetTypeId`                                           |
| GET    | /reports/pm-activity                   | `assetTypeId`, `make`, `model`, `warrantyStatus`, `serialNo`, `barcodeId`, `sapAssetId`, `storeId`, `pmFrequency`, `engineer` |
| GET    | /reports/amc-warranty-due              | `assetTypeId`, `make`, `model`, `warrantyStatus`                   |
| GET    | /reports/buyback                       | `assetTypeId`, `make`, `model` — assets past productive life        |

---

## Standard Response Envelope

```json
// Success
{
  "success": true,
  "data": { ... } or [ ... ],
  "message": "Created successfully"
}

// Paged list
{
  "success": true,
  "data": [ ... ],
  "pagination": {
    "page": 1,
    "pageSize": 10,
    "total": 245,
    "totalPages": 25
  }
}

// Error
{
  "success": false,
  "message": "Validation failed",
  "errors": { "name": ["Name is required"] }
}
```

---

## HTTP Status Codes

| Situation            | Code |
|----------------------|------|
| Success GET          | 200  |
| Created              | 201  |
| Updated / Action OK  | 200  |
| Soft deleted         | 200  |
| Validation error     | 422  |
| Unauthorized         | 401  |
| Forbidden            | 403  |
| Not found            | 404  |
| Server error         | 500  |

---

## Controller Summary (API project)

```
Controllers/
├── AuthController.cs
├── DashboardController.cs
├── DepartmentsController.cs
├── RolesController.cs
├── PermissionsController.cs
├── UsersController.cs
├── StoresController.cs
├── LocationsController.cs
├── SubLocationsController.cs
├── EmploymentTypesController.cs
├── EmployeesController.cs
├── AssetTypesController.cs
├── AssetsController.cs
├── IssueAssetsController.cs
├── ReturnAssetsController.cs
├── ConsumablesController.cs
├── IssueConsumablesController.cs
├── PreventiveMaintenancesController.cs
├── PmActivitiesController.cs
└── ReportsController.cs
```

---

## Total API Endpoints: ~95
