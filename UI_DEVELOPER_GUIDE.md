# GAIL AMS — UI Developer Integration Guide

> **Stack:** ASP.NET Core 8 Web API · JWT Bearer Auth · MySQL  
> **Base URL (dev):** `http://localhost:5000`  
> **Content-Type:** `application/json` (unless noted as `multipart/form-data`)

---

## Table of Contents

1. [Authentication](#1-authentication)
2. [Universal Response Envelope](#2-universal-response-envelope)
3. [Pagination](#3-pagination)
4. [File Uploads](#4-file-uploads)
5. [Excel Export](#5-excel-export)
6. [Error Handling](#6-error-handling)
7. [Module: Admin Management](#7-module-admin-management)
8. [Module: Location Management](#8-module-location-management)
9. [Module: Employee Management](#9-module-employee-management)
10. [Module: Asset Types](#10-module-asset-types)
11. [Module: Assets](#11-module-assets)
12. [Module: Issue Assets](#12-module-issue-assets)
13. [Module: Return Assets](#13-module-return-assets)
14. [Module: Consumables](#14-module-consumables)
15. [Module: Issue Consumables](#15-module-issue-consumables)
16. [Module: Preventive Maintenance](#16-module-preventive-maintenance)
17. [Module: PM Activities](#17-module-pm-activities)
18. [Module: Reports](#18-module-reports)
19. [Module: Dashboard](#19-module-dashboard)
20. [UI Patterns & Recipes](#20-ui-patterns--recipes)

---

## 1. Authentication

### Login

```
POST /api/auth/login
Content-Type: application/json
```

**Request**
```json
{
  "username": "admin",
  "password": "secret123"
}
```

**Response `data`**
```json
{
  "token": "eyJhbGci...",
  "userId": 1,
  "name": "System Admin",
  "username": "admin",
  "role": "Super Admin",
  "permissions": ["departments.view", "departments.create", "assets.view"]
}
```

Save the `token` and `permissions` array in your app state (e.g. localStorage / React context). Every subsequent request must include:

```
Authorization: Bearer <token>
```

---

### Get Current User

```
GET /api/auth/me
Authorization: Bearer <token>
```

Returns the same shape as the login `data` above. Use this on app reload to rehydrate user state without a full re-login.

---

### Change Password

```
POST /api/auth/change-password
Authorization: Bearer <token>
Content-Type: application/json
```

```json
{
  "currentPassword": "old",
  "newPassword": "new123"
}
```

---

## 2. Universal Response Envelope

**Every** endpoint returns this shape:

```json
{
  "success": true,
  "data": <payload>,
  "message": "Optional human-readable message",
  "errors": null,
  "pagination": null
}
```

| Field | When present |
|---|---|
| `success` | Always. `true` = OK, `false` = error |
| `data` | On success |
| `message` | On success (create/update/delete actions) or error |
| `errors` | On validation failure — object with field-level details |
| `pagination` | On paged list endpoints only |

**Recommended axios wrapper:**

```js
async function api(method, url, data, params) {
  const res = await axios({ method, url: BASE_URL + url, data, params,
    headers: { Authorization: `Bearer ${getToken()}` }
  });
  if (!res.data.success) throw new Error(res.data.message);
  return res.data;   // { data, pagination, message }
}
```

---

## 3. Pagination

All list endpoints accept these query params:

| Param | Type | Default | Description |
|---|---|---|---|
| `page` | int | 1 | Page number (1-based) |
| `pageSize` | int | 10 | Records per page |
| `search` | string | — | Free-text search (fields vary per module) |

**Pagination meta** in the response:

```json
"pagination": {
  "page": 1,
  "pageSize": 10,
  "total": 143,
  "totalPages": 15
}
```

**Example — fetching page 2 with search:**

```
GET /api/employees?page=2&pageSize=25&search=sharma
```

---

## 4. File Uploads

Endpoints that accept files use `multipart/form-data`. All other fields are sent as form fields alongside the file.

**JS example (Asset Type create with image):**

```js
const form = new FormData();
form.append('name', 'Laptop');
form.append('make', 'Dell');
form.append('model', 'Latitude 5420');
form.append('warrantyAmcStatus', 'Available');
form.append('vendorContractNo', 'VC-001');
form.append('productiveLife', '5 Years');
form.append('purchased', 'Yes');
form.append('image', imageFile);       // optional
form.append('document', documentFile); // optional

await axios.post('/api/asset-types', form, {
  headers: { 'Content-Type': 'multipart/form-data', Authorization: `Bearer ${token}` }
});
```

File paths returned in DTOs (e.g. `imagePath`, `documentPath`, `reportFilePath`) are **relative server paths**. Prefix with the API base URL to display them:

```js
const src = `${BASE_URL}/${dto.imagePath}`;
```

---

## 5. Excel Export

Every report endpoint accepts an optional `?export=true` query parameter. When set, the server returns an `.xlsx` file instead of JSON.

```js
// Trigger browser download
const url = `${BASE_URL}/api/reports/assets?export=true&storeId=2`;
window.open(url); // or use a hidden <a download> trick
```

Without `?export=true` (or `?export=false`), the same endpoint returns the standard JSON envelope.

---

## 6. Error Handling

| HTTP Status | Meaning |
|---|---|
| `200` | Always returned — check `success` field |
| `401` | Token missing or expired — redirect to login |
| `403` | Authenticated but no permission |
| `500` | Server error — `message` will say "An unexpected error occurred." |

**Validation errors** arrive as `success: false` with `errors` populated:

```json
{
  "success": false,
  "message": "Validation failed",
  "errors": {
    "name": ["Name is required"],
    "email": ["Invalid email format"]
  }
}
```

**Global axios interceptor pattern:**

```js
axios.interceptors.response.use(
  res => res,
  err => {
    if (err.response?.status === 401) router.push('/login');
    return Promise.reject(err);
  }
);
```

---

## 7. Module: Admin Management

### 7.1 Departments

#### List (paged)
```
GET /api/departments?page=1&pageSize=10&search=
```
`data`: `DepartmentDto[]`

```json
{ "id": 1, "name": "IT", "createdAt": "2024-01-15T10:00:00Z" }
```

#### Dropdown (for `<select>` inputs)
```
GET /api/departments/dropdown
```
`data`: `DepartmentDto[]` — no pagination overhead.

#### Create
```
POST /api/departments
{ "name": "Finance" }
```

#### Update
```
PUT /api/departments/{id}
{ "name": "Finance & Accounts" }
```

#### Delete (soft)
```
DELETE /api/departments/{id}
```

---

### 7.2 Roles

#### List (paged)
```
GET /api/roles?page=1&pageSize=10
```
`data`: `RoleDto[]`

```json
{
  "id": 2,
  "name": "Store Manager",
  "departments": ["IT", "Operations"],
  "locations": ["Delhi HQ"],
  "createdAt": "2024-01-15T10:00:00Z"
}
```

#### Get by ID
```
GET /api/roles/{id}
```
`data`: `RoleDto`

#### Dropdown
```
GET /api/roles/dropdown
```

#### Create
```
POST /api/roles
{
  "name": "Store Manager",
  "departmentIds": [1, 3],
  "locationIds": [2]
}
```

#### Update
```
PUT /api/roles/{id}
{ "name": "Store Manager", "departmentIds": [1], "locationIds": [2] }
```

#### Delete
```
DELETE /api/roles/{id}
```

#### Get Role's Permissions
```
GET /api/roles/{id}/permissions
```
`data`: `PermissionDto[]`

```json
{ "id": 5, "name": "assets.view", "module": "Assets" }
```

#### Assign Permissions to Role
```
POST /api/roles/{id}/permissions
{ "permissionIds": [1, 2, 5, 8] }
```

> Replaces the full permission set for that role. Send all desired permission IDs each time.

---

### 7.3 Permissions

#### List all (for the "assign permissions" screen)
```
GET /api/permissions
```
`data`: `PermissionDto[]`

The 42 permissions are grouped by `module`. Use `module` to render permission groups in the UI:

| Module | Sample permissions |
|---|---|
| Departments | `departments.view`, `departments.create`, `departments.edit`, `departments.delete` |
| Roles | `roles.view`, `roles.create`, `roles.edit`, `roles.delete` |
| Users | `users.view`, `users.create`, `users.edit`, `users.delete` |
| Assets | `assets.view`, `assets.create`, `assets.edit`, `assets.delete` |
| Consumables | `consumables.view`, ... |
| Employees | `employees.view`, ... |
| Reports | `reports.view` |
| PM | `pm.view`, `pm.create` |

---

### 7.4 Users

#### List (paged)
```
GET /api/users?page=1&pageSize=10&search=
```
`data`: `UserDto[]`

```json
{
  "id": 1,
  "name": "Rahul Singh",
  "username": "rahul",
  "email": "rahul@gail.com",
  "mobile": "9876543210",
  "role": "Store Manager",
  "roleId": 2,
  "departments": ["IT"],
  "locations": ["Delhi HQ"],
  "isActive": true,
  "createdAt": "2024-01-15T10:00:00Z"
}
```

#### Get by ID
```
GET /api/users/{id}
```

#### Create
```
POST /api/users
{
  "name": "Rahul Singh",
  "username": "rahul",
  "email": "rahul@gail.com",
  "mobile": "9876543210",
  "roleId": 2,
  "password": "Welcome@123"
}
```

#### Update
```
PUT /api/users/{id}
{
  "name": "Rahul Singh",
  "email": "rahul@gail.com",
  "mobile": "9876543210",
  "roleId": 2
}
```

> Note: `username` and `password` are not in UpdateUserRequest — use change-password endpoint for password changes.

#### Delete
```
DELETE /api/users/{id}
```

#### Toggle Active/Inactive
```
POST /api/users/{id}/toggle-status
```
No body required. Flips `isActive`.

#### Get Generated Password
```
GET /api/users/{id}/password
```
Returns the plain-text generated password (only applicable for auto-generated passwords).

---

## 8. Module: Location Management

### 8.1 Stores

#### List (paged + filter by state)
```
GET /api/stores?page=1&pageSize=10&search=&state=Rajasthan
```
`data`: `StoreDto[]`

```json
{
  "id": 1,
  "state": "Rajasthan",
  "name": "Jaipur Central Warehouse",
  "remarks": null,
  "createdAt": "2024-01-15T10:00:00Z"
}
```

#### Dropdown
```
GET /api/stores/dropdown
```

#### Create
```
POST /api/stores
{ "state": "Rajasthan", "name": "Jaipur Central Warehouse", "remarks": null }
```

#### Update
```
PUT /api/stores/{id}
{ "state": "Rajasthan", "name": "Jaipur North Warehouse", "remarks": "Updated" }
```

#### Delete
```
DELETE /api/stores/{id}
```

---

### 8.2 Locations

#### List (paged + filter)
```
GET /api/locations?page=1&pageSize=10&state=Rajasthan&storeId=1
```
`data`: `LocationDto[]`

```json
{
  "id": 3,
  "name": "Jaipur Plant",
  "address": "RIICO Industrial Area",
  "state": "Rajasthan",
  "storeId": 1,
  "storeName": "Jaipur Central Warehouse",
  "gstNo": "08AACCC1234A1Z5",
  "plantCode": "JP01",
  "glCode": "GL001",
  "contactPerson": "Mr. Sharma",
  "remarks": null,
  "createdAt": "2024-01-15T10:00:00Z"
}
```

#### Get by ID
```
GET /api/locations/{id}
```

#### Dropdown
```
GET /api/locations/dropdown
```

#### Create
```
POST /api/locations
{
  "name": "Jaipur Plant",
  "address": "RIICO Industrial Area",
  "state": "Rajasthan",
  "storeId": 1,
  "gstNo": "08AACCC1234A1Z5",
  "plantCode": "JP01",
  "glCode": "GL001",
  "contactPerson": "Mr. Sharma",
  "remarks": null
}
```

#### Update / Delete
```
PUT /api/locations/{id}   (same body as create)
DELETE /api/locations/{id}
```

---

### 8.3 Sub-Locations

#### List (filter by location)
```
GET /api/sub-locations?page=1&pageSize=10&locationId=3
```
`data`: `SubLocationDto[]`

```json
{
  "id": 7,
  "locationId": 3,
  "locationName": "Jaipur Plant",
  "name": "Server Room A",
  "remarks": null,
  "createdAt": "2024-01-15T10:00:00Z"
}
```

#### Dropdown (filter by location)
```
GET /api/sub-locations/dropdown?locationId=3
```

#### Create
```
POST /api/sub-locations
{ "locationId": 3, "name": "Server Room A", "remarks": null }
```

#### Update / Delete
```
PUT /api/sub-locations/{id}
DELETE /api/sub-locations/{id}
```

---

## 9. Module: Employee Management

### 9.1 Employment Types

#### List / Dropdown / CRUD
```
GET  /api/employment-types?page=1&pageSize=10
GET  /api/employment-types/dropdown
POST /api/employment-types   { "name": "Contractual" }
PUT  /api/employment-types/{id}  { "name": "Third-Party Contractual" }
DELETE /api/employment-types/{id}
```
`data` item: `{ "id": 1, "name": "Regular", "createdAt": "..." }`

---

### 9.2 Employees

#### List (paged + multi-filter)
```
GET /api/employees?page=1&pageSize=10&search=sharma
         &employmentTypeId=1&locationId=3&departmentId=2
```
`data`: `EmployeeDto[]`

```json
{
  "id": 12,
  "employmentTypeId": 1,
  "employmentType": "Regular",
  "cpfNo": "CPF001",
  "name": "Amit Sharma",
  "contactNo": "9876543210",
  "email": "amit@gail.com",
  "designation": "Engineer",
  "departmentId": 2,
  "department": "Operations",
  "grade": "E2",
  "dateOfBirth": "1990-05-15",
  "joiningDate": "2015-08-01",
  "terminationDate": null,
  "locationId": 3,
  "location": "Jaipur Plant",
  "subLocationId": 7,
  "subLocation": "Server Room A",
  "hodEmployeeId": 5,
  "hodName": "Ravi Kumar",
  "hodCpfNo": "CPF005",
  "createdAt": "2024-01-15T10:00:00Z"
}
```

#### Get by ID
```
GET /api/employees/{id}
```

#### Search (typeahead — by name OR CPF No)
```
GET /api/employees/search?q=amit
```
`data`: `EmployeeSearchDto[]`

```json
{
  "id": 12,
  "name": "Amit Sharma",
  "cpfNo": "CPF001",
  "employmentType": "Regular",
  "designation": "Engineer",
  "department": "Operations"
}
```

> Use this on Issue/Return forms where the user types a name or CPF and picks from suggestions.

#### Create
```
POST /api/employees
{
  "employmentTypeId": 1,
  "cpfNo": "CPF012",
  "name": "Amit Sharma",
  "contactNo": "9876543210",
  "email": "amit@gail.com",
  "designation": "Engineer",
  "departmentId": 2,
  "grade": "E2",
  "dateOfBirth": "1990-05-15",
  "joiningDate": "2015-08-01",
  "terminationDate": null,
  "locationId": 3,
  "subLocationId": 7,
  "hodEmployeeId": 5
}
```

#### Update / Delete
```
PUT /api/employees/{id}   (same body as create)
DELETE /api/employees/{id}
```

---

## 10. Module: Asset Types

Asset types are the "template" (Laptop › Dell › Latitude 5420). Each type can have an image and a document attached.

#### List (paged)
```
GET /api/asset-types?page=1&pageSize=10&search=
```
`data`: `AssetTypeDto[]`

```json
{
  "id": 5,
  "imagePath": "uploads/asset-types/laptop-dell.jpg",
  "name": "Laptop",
  "otherInfo": null,
  "make": "Dell",
  "model": "Latitude 5420",
  "specification": "i5, 16GB RAM, 512GB SSD",
  "warrantyAmcStatus": "Available",
  "warrantyAmcStartDate": "2023-01-01",
  "warrantyAmcEndDate": "2026-01-01",
  "vendorName": "ABC Tech",
  "vendorAddress": "Delhi",
  "vendorContractNo": "VC-2023-001",
  "vendorEmail": "abc@tech.com",
  "vendorContactNo": "9911001100",
  "purchased": "Yes",
  "unitPurchasedValue": 85000.00,
  "productiveLife": "5 Years",
  "documentPath": "uploads/asset-types/docs/laptop-contract.pdf",
  "documentRemarks": "AMC Contract",
  "remarks": null,
  "locationId": 3,
  "locationName": "Jaipur Plant",
  "createdAt": "2024-01-15T10:00:00Z"
}
```

#### Get by ID
```
GET /api/asset-types/{id}
```

#### Dropdown
```
GET /api/asset-types/dropdown
```

#### Distinct values (for cascading dropdowns)
```
GET /api/asset-types/distinct-names
GET /api/asset-types/distinct-makes?name=Laptop
GET /api/asset-types/distinct-models?name=Laptop&make=Dell
```
Each returns `data`: `string[]`

#### Create (multipart/form-data)
```
POST /api/asset-types
Content-Type: multipart/form-data
```

| Field | Type | Required |
|---|---|---|
| `name` | string | Yes |
| `make` | string | Yes |
| `model` | string | Yes |
| `warrantyAmcStatus` | string | Yes (`Available` / `Not Available` / `Expired`) |
| `vendorContractNo` | string | Yes |
| `productiveLife` | string | Yes |
| `purchased` | string | Yes (`Yes` / `No`) |
| `specification` | string | No |
| `otherInfo` | string | No |
| `warrantyAmcStartDate` | date `YYYY-MM-DD` | No |
| `warrantyAmcEndDate` | date `YYYY-MM-DD` | No |
| `vendorName` | string | No |
| `vendorAddress` | string | No |
| `vendorEmail` | string | No |
| `vendorContactNo` | string | No |
| `unitPurchasedValue` | decimal | No |
| `documentRemarks` | string | No |
| `remarks` | string | No |
| `locationId` | int | No |
| `image` | File | No |
| `document` | File | No |

#### Update (multipart/form-data)
```
PUT /api/asset-types/{id}
```
Same fields as create.

#### Delete
```
DELETE /api/asset-types/{id}
```

---

## 11. Module: Assets

Individual physical assets tied to an Asset Type.

#### List (paged + filter)
```
GET /api/assets?page=1&pageSize=10&search=
         &assetTypeId=5&storeId=1&status=Available
```

**Status values:** `Available` · `Issued` · `Returned` · `Buyback` · `Disposed`

`data`: `AssetDto[]`

```json
{
  "id": 42,
  "assetImagePath": "uploads/assets/img/laptop-42.jpg",
  "serialNoImagePath": "uploads/assets/sn/sn-42.jpg",
  "assetTypeId": 5,
  "assetTypeName": "Laptop",
  "make": "Dell",
  "model": "Latitude 5420",
  "storeId": 1,
  "storeName": "Jaipur Central Warehouse",
  "serialNo": "DELL-SN-2024-001",
  "companyCode": "GAIL001",
  "capitalizedPlantCode": "JP01",
  "sapAssetId": "SAP-00042",
  "barcodeId": "BAR-00042",
  "acquisition": "Purchase",
  "remarks": null,
  "status": "Available",
  "createdAt": "2024-01-15T10:00:00Z"
}
```

#### Get by ID
```
GET /api/assets/{id}
```

#### Available assets (for Issue form dropdown)
```
GET /api/assets/available?assetTypeId=5
```
`data`: `AssetDto[]` filtered to `status = Available`.

#### Create (multipart/form-data)
```
POST /api/assets
Content-Type: multipart/form-data
```

| Field | Required |
|---|---|
| `assetTypeId` | Yes |
| `storeId` | Yes |
| `serialNo` | Yes |
| `companyCode` | Yes |
| `capitalizedPlantCode` | Yes |
| `sapAssetId` | Yes |
| `acquisition` | No |
| `remarks` | No |
| `assetImage` | No (file) |
| `serialNoImage` | No (file) |

#### Update / Delete
```
PUT /api/assets/{id}   (same multipart fields)
DELETE /api/assets/{id}
```

#### Generate Barcode
```
POST /api/assets/{id}/barcode
```
No body. Generates and stores a `barcodeId` for the asset. Returns updated `AssetDto`.

---

## 12. Module: Issue Assets

Issue one or more assets to an employee in a single transaction.

#### List (paged + filter)
```
GET /api/issue-assets?page=1&pageSize=10
         &employmentTypeId=1&employeeId=12
```

`data`: `IssueAssetDto[]`

```json
{
  "id": 101,
  "issuedOn": "2024-03-15T09:30:00Z",
  "employmentType": "Regular",
  "employeeId": 12,
  "employeeName": "Amit Sharma",
  "cpfNo": "CPF001",
  "hodCpfNo": "CPF005",
  "designation": "Engineer",
  "department": "Operations",
  "location": "Jaipur Plant",
  "subLocation": "Server Room A",
  "requisitionFilePath": null,
  "receiptFilePath": null,
  "items": [
    {
      "id": 201,
      "assetId": 42,
      "assetTypeName": "Laptop",
      "make": "Dell",
      "model": "Latitude 5420",
      "serialNo": "DELL-SN-2024-001",
      "barcodeId": "BAR-00042",
      "sapAssetId": "SAP-00042",
      "standbyReplacement": "None",
      "isCommon": false,
      "remarks": null,
      "isReturned": false
    }
  ]
}
```

#### Get by ID
```
GET /api/issue-assets/{id}
```

#### Get Pending (issued but not yet returned — for Return form)
```
GET /api/issue-assets/pending?employmentTypeId=1&employeeId=12
```
`data`: `PendingAssetDto[]`

```json
{
  "issueAssetItemId": 201,
  "assetId": 42,
  "assetTypeName": "Laptop",
  "make": "Dell",
  "model": "Latitude 5420",
  "serialNo": "DELL-SN-2024-001",
  "barcodeId": "BAR-00042",
  "sapAssetId": "SAP-00042",
  "issuedOn": "2024-03-15T09:30:00Z"
}
```

#### Create Issue
```
POST /api/issue-assets
Content-Type: application/json
```

```json
{
  "employmentTypeId": 1,
  "employeeId": 12,
  "hodEmployeeId": 5,
  "items": [
    { "assetId": 42, "standbyReplacement": "None", "isCommon": false, "remarks": null },
    { "assetId": 43, "standbyReplacement": "Standby", "isCommon": true, "remarks": "Shared device" }
  ]
}
```

> All assets in `items` must have `status = Available`. The API validates this and sets them to `Issued` on success.

**`standbyReplacement` values:** `None` · `Standby` · `Replacement`

#### Upload Requisition Document
```
POST /api/issue-assets/{id}/requisition
Content-Type: multipart/form-data

file: <File>
```

#### Upload Receipt Document
```
POST /api/issue-assets/{id}/receipt
Content-Type: multipart/form-data

file: <File>
```

#### Print Receipt (for receipt printing screen)
```
GET /api/issue-assets/{id}/print-receipt
```
Returns `IssueAssetDto` — same as Get by ID. Use the returned data to render the printable receipt template in the UI.

---

## 13. Module: Return Assets

#### List (paged + filter)
```
GET /api/return-assets?page=1&pageSize=10
         &employmentTypeId=1&employeeId=12
```
`data`: `ReturnAssetDto[]`

```json
{
  "id": 55,
  "returnedOn": "2024-06-01T11:00:00Z",
  "employmentType": "Regular",
  "employeeName": "Amit Sharma",
  "cpfNo": "CPF001",
  "hodCpfNo": "CPF005",
  "designation": "Engineer",
  "department": "Operations",
  "location": "Jaipur Plant",
  "subLocation": "Server Room A",
  "returnReceiptFilePath": null,
  "items": [
    {
      "id": 301,
      "assetId": 42,
      "assetTypeName": "Laptop",
      "make": "Dell",
      "model": "Latitude 5420",
      "serialNo": "DELL-SN-2024-001",
      "barcodeId": "BAR-00042",
      "sapAssetId": "SAP-00042",
      "isReturned": true
    }
  ]
}
```

#### Get by ID
```
GET /api/return-assets/{id}
```

#### Create Return

> **Workflow:** First call `GET /api/issue-assets/pending` to get the list of assets currently issued to the employee. Use `issueAssetItemId` and `assetId` from that response to build the return request.

```
POST /api/return-assets
Content-Type: application/json
```

```json
{
  "employmentTypeId": 1,
  "employeeId": 12,
  "hodEmployeeId": 5,
  "items": [
    { "issueAssetItemId": 201, "assetId": 42, "remarks": null }
  ]
}
```

The API marks each asset back to `Available` and flags `issueAssetItem.isReturned = true`.

#### Upload Receipt
```
POST /api/return-assets/{id}/receipt
Content-Type: multipart/form-data

file: <File>
```

#### Print Receipt
```
GET /api/return-assets/{id}/print-receipt
```
Returns `ReturnAssetDto` for rendering a printable return receipt.

---

## 14. Module: Consumables

#### List (paged + filter)
```
GET /api/consumables?page=1&pageSize=10
         &search=&assetTypeId=5&storeId=1
```
`data`: `ConsumableDto[]`

```json
{
  "id": 8,
  "assetTypeId": 5,
  "assetTypeName": "Laptop",
  "assetMake": "Dell",
  "assetModel": "Latitude 5420",
  "storeId": 1,
  "storeName": "Jaipur Central Warehouse",
  "consumableType": "Battery",
  "consumableMake": "Dell",
  "consumableModel": "6-Cell",
  "contractNo": "CN-2024-001",
  "warrantyStatus": "Available",
  "warrantyStartDate": "2024-01-01",
  "warrantyEndDate": "2027-01-01",
  "vendorName": "Dell India",
  "vendorContactNo": "1800-XYZ",
  "contractQty": 50,
  "stockQty": 18,
  "lowStockThreshold": 10,
  "isLowStock": false,
  "createdAt": "2024-01-15T10:00:00Z"
}
```

> `isLowStock = true` when `stockQty <= lowStockThreshold`. Use this to render a visual warning on the UI.

#### Get by ID
```
GET /api/consumables/{id}
```

#### Get Stock Info
```
GET /api/consumables/{id}/stock
```

#### Distinct values (cascading dropdowns)
```
GET /api/consumables/distinct-types
GET /api/consumables/distinct-makes?consumableType=Battery
GET /api/consumables/distinct-models?consumableType=Battery&make=Dell
```
Each returns `data`: `string[]`

#### Create
```
POST /api/consumables
{
  "assetTypeId": 5,
  "storeId": 1,
  "consumableType": "Battery",
  "consumableMake": "Dell",
  "consumableModel": "6-Cell",
  "contractNo": "CN-2024-001",
  "warrantyStatus": "Available",
  "warrantyStartDate": "2024-01-01",
  "warrantyEndDate": "2027-01-01",
  "vendorName": "Dell India",
  "vendorAddress": "Bangalore",
  "vendorEmail": "vendor@dell.com",
  "vendorContactNo": "1800-XYZ",
  "contractQty": 50,
  "stockQty": 50,
  "lowStockThreshold": 10,
  "purchased": "Yes",
  "remarks": null
}
```

#### Update / Delete
```
PUT /api/consumables/{id}
DELETE /api/consumables/{id}
```

---

## 15. Module: Issue Consumables

#### List (paged + filter)
```
GET /api/issue-consumables?page=1&pageSize=10
         &employmentTypeId=1&employeeId=12
```
`data`: `IssueConsumableDto[]`

```json
{
  "id": 77,
  "issuedOn": "2024-04-10T14:00:00Z",
  "employmentType": "Regular",
  "employeeName": "Amit Sharma",
  "cpfNo": "CPF001",
  "hodCpfNo": "CPF005",
  "designation": "Engineer",
  "department": "Operations",
  "location": "Jaipur Plant",
  "subLocation": "Server Room A",
  "requisitionFilePath": null,
  "receiptFilePath": null,
  "items": [
    {
      "id": 401,
      "consumableId": 8,
      "consumableType": "Battery",
      "consumableMake": "Dell",
      "consumableModel": "6-Cell",
      "assetTypeName": "Laptop",
      "assetMake": "Dell",
      "assetModel": "Latitude 5420",
      "allotQty": 2,
      "consumableSn": "BAT-SN-001",
      "remarks": null
    }
  ]
}
```

#### Get by ID
```
GET /api/issue-consumables/{id}
```

#### Create Issue
```
POST /api/issue-consumables
{
  "employmentTypeId": 1,
  "employeeId": 12,
  "hodEmployeeId": 5,
  "items": [
    { "consumableId": 8, "allotQty": 2, "consumableSn": "BAT-SN-001", "remarks": null }
  ]
}
```

> `stockQty` is automatically reduced by `allotQty` on success.

#### Upload Requisition / Receipt
```
POST /api/issue-consumables/{id}/requisition   (multipart: file)
POST /api/issue-consumables/{id}/receipt       (multipart: file)
```

---

## 16. Module: Preventive Maintenance

A PM schedule links an Asset Type to a maintenance frequency.

#### List (paged)
```
GET /api/preventive-maintenances?page=1&pageSize=10
```
`data`: `PreventiveMaintenanceDto[]`

```json
{
  "id": 3,
  "assetTypeId": 5,
  "assetTypeName": "Laptop",
  "make": "Dell",
  "model": "Latitude 5420",
  "contractNo": "VC-2023-001",
  "vendorName": "ABC Tech",
  "warrantyAmcStartDate": "2023-01-01",
  "warrantyAmcEndDate": "2026-01-01",
  "pmScheduleFrequencyMonths": 6,
  "createdAt": "2024-01-15T10:00:00Z"
}
```

#### Get by ID
```
GET /api/preventive-maintenances/{id}
```

#### Create
```
POST /api/preventive-maintenances
{ "assetTypeId": 5, "pmScheduleFrequencyMonths": 6 }
```

#### Update / Delete
```
PUT /api/preventive-maintenances/{id}
DELETE /api/preventive-maintenances/{id}
```

---

## 17. Module: PM Activities

Records an actual PM event against a schedule.

#### List (paged + filter)
```
GET /api/pm-activities?page=1&pageSize=10
         &employeeId=12&pmId=3
```
`data`: `PmActivityDto[]`

```json
{
  "id": 9,
  "preventiveMaintenanceId": 3,
  "assetTypeName": "Laptop",
  "make": "Dell",
  "model": "Latitude 5420",
  "employeeName": "Amit Sharma",
  "cpfNo": "CPF001",
  "pmDoneBy": "External Vendor ABC Tech",
  "pmReportFilePath": "uploads/pm/report-9.pdf",
  "pmDoneDate": "2024-06-15T00:00:00Z",
  "createdAt": "2024-06-15T10:00:00Z"
}
```

#### Create (multipart/form-data)
```
POST /api/pm-activities
Content-Type: multipart/form-data
```

| Field | Type | Required |
|---|---|---|
| `preventiveMaintenanceId` | int | Yes |
| `employeeId` | int | Yes |
| `pmDoneBy` | string | Yes |
| `pmDoneDate` | datetime | No (defaults to now) |
| `report` | File | No |

#### Print format (all activities for an employee)
```
GET /api/pm-activities/print/{employeeId}
```
`data`: `PmActivityDto[]` — use this to render a printable PM summary for an employee.

---

## 18. Module: Reports

All report endpoints:
- Accept filter params as query strings
- Return JSON by default
- Return `.xlsx` when `?export=true`

### 18.1 Users Report
```
GET /api/reports/users?locationId=3&departmentId=2&export=false
```
`data`: `UserReportRow[]`

```json
{
  "id": 1, "username": "rahul", "fullName": "Rahul Singh",
  "role": "Store Manager", "location": "Jaipur Plant",
  "department": "IT", "isActive": true, "createdAt": "..."
}
```

---

### 18.2 Employees Report
```
GET /api/reports/employees
    ?employmentTypeId=&locationId=&subLocationId=&departmentId=
    &grade=&designation=
    &joiningFrom=2020-01-01&joiningTo=2024-12-31
    &dobFrom=&dobTo=
    &reportType=Detail
```

`reportType`: `Detail` (default) or `Summary`

`data`: `EmployeeReportRow[]`

---

### 18.3 Assets Report
```
GET /api/reports/assets
    ?assetTypeId=&make=&model=&warrantyStatus=&storeId=&locationId=
    &allocation=&reportType=Detail
```

`allocation` filter values: `Issued` · `Available` · `Buyback` · `Disposed`

`data`: `AssetReportRow[]`

```json
{
  "id": 42, "assetTypeName": "Laptop", "make": "Dell", "model": "Latitude 5420",
  "serialNo": "DELL-SN-2024-001", "sapAssetId": "SAP-00042", "barcodeId": "BAR-00042",
  "storeName": "Jaipur Central Warehouse", "status": "Issued",
  "warrantyAmcStatus": "Available", "warrantyAmcEndDate": "2026-01-01",
  "acquisition": "Purchase", "createdAt": "...",
  "issuedToEmployee": "Amit Sharma", "issuedToCpfNo": "CPF001", "issuedOn": "2024-03-15T09:30:00Z"
}
```

---

### 18.4 Asset Transfers Report
```
GET /api/reports/asset-transfers
    ?employeeId=&assetTypeId=&fromDate=2024-01-01&toDate=2024-12-31
```
`data`: `AssetTransferRow[]` — `transferType` is `Issue` or `Return`

---

### 18.5 Issue Assets Report
```
GET /api/reports/issue-assets
    ?employmentTypeId=&employeeId=&assetTypeId=&fromDate=&toDate=
```
`data`: `IssueAssetReportRow[]`

---

### 18.6 Consumables Report
```
GET /api/reports/consumables
    ?assetTypeId=&make=&model=&storeId=
```
`data`: `ConsumableReportRow[]`

---

### 18.7 Consumable Issues Report
```
GET /api/reports/consumable-issues
    ?employmentTypeId=&employeeId=&fromDate=&toDate=
```
`data`: `ConsumableIssueReportRow[]`

---

### 18.8 Consumable Availability Report
```
GET /api/reports/consumable-availability?storeId=&assetTypeId=
```
`data`: `ConsumableAvailabilityRow[]` — highlights `isLowStock` rows

---

### 18.9 PM Activity Report
```
GET /api/reports/pm-activity
    ?assetTypeId=&make=&model=&warrantyStatus=&serialNo=&barcodeId=
    &sapAssetId=&storeId=&pmFrequency=6&engineer=
```
`data`: `PmActivityReportRow[]`

---

### 18.10 AMC / Warranty Due Report
```
GET /api/reports/amc-warranty-due
    ?assetTypeId=&make=&model=&warrantyStatus=
```
`data`: `AmcWarrantyDueRow[]`

```json
{
  "assetTypeId": 5, "assetTypeName": "Laptop", "make": "Dell", "model": "Latitude 5420",
  "warrantyAmcStatus": "Available",
  "warrantyAmcStartDate": "2023-01-01", "warrantyAmcEndDate": "2026-01-01",
  "daysRemaining": 200,
  "vendorName": "ABC Tech", "vendorContactNo": "9911001100"
}
```

---

### 18.11 Buyback Report
```
GET /api/reports/buyback?assetTypeId=&make=&model=
```
`data`: `BuybackReportRow[]`

---

## 19. Module: Dashboard

```
GET /api/dashboard/stats
```

`data`:

```json
{
  "totalAssets": 320,
  "totalConsumables": 85,
  "preventiveMaintenance": 12,
  "buyback": 8,
  "availableConsumables": 60,
  "lowStockConsumables": 5,
  "totalUsers": 24,
  "totalEmployees": 148
}
```

Call this once on dashboard load. No filters.

---

## 20. UI Patterns & Recipes

### Pattern 1 — Cascading Dropdowns (Asset Type → Make → Model)

```js
// Step 1: Load distinct names
const { data: names } = await api('get', '/api/asset-types/distinct-names');

// Step 2: User picks a name → load makes for that name
const { data: makes } = await api('get', `/api/asset-types/distinct-makes?name=${name}`);

// Step 3: User picks a make → load models for name + make
const { data: models } = await api('get', `/api/asset-types/distinct-models?name=${name}&make=${make}`);
```

Same pattern applies to consumables using `/api/consumables/distinct-types`, `/distinct-makes`, `/distinct-models`.

---

### Pattern 2 — Employee Typeahead (Issue / Return forms)

```js
// Debounce this — fire after 300ms of no typing
async function searchEmployees(q) {
  const { data } = await api('get', `/api/employees/search?q=${q}`);
  return data; // EmployeeSearchDto[]
}
```

Display `name (cpfNo)` in the suggestion list. On select, populate `employeeId` and `employmentTypeId` on the form.

---

### Pattern 3 — Issue Asset Workflow

```
1. User selects Employment Type → populates employee search
2. User searches & selects Employee (typeahead)
3. User selects Asset Type → loads /api/assets/available?assetTypeId=X
4. User picks one or more available assets from the list
5. User sets standbyReplacement, isCommon per item
6. POST /api/issue-assets
7. After success → optionally upload requisition and receipt documents
8. Print receipt button → GET /api/issue-assets/{id}/print-receipt → render print template
```

---

### Pattern 4 — Return Asset Workflow

```
1. User selects Employment Type + Employee (same as issue)
2. GET /api/issue-assets/pending?employmentTypeId=X&employeeId=Y
   → shows all currently-issued unreturned assets for that employee
3. User selects which assets to return
4. POST /api/return-assets  (send issueAssetItemId + assetId per item)
5. Upload return receipt if needed
6. Print return receipt → GET /api/return-assets/{id}/print-receipt
```

---

### Pattern 5 — Excel Export Button

```js
function exportReport(path, params) {
  const qs = new URLSearchParams({ ...params, export: 'true' }).toString();
  window.open(`${BASE_URL}${path}?${qs}`);
}

// Usage
exportReport('/api/reports/assets', { storeId: 1, status: 'Issued' });
```

---

### Pattern 6 — Permission-Based UI Guards

After login, store the `permissions` array. Use it to show/hide buttons and routes:

```js
const can = (perm) => userPermissions.includes(perm);

// In template
{can('assets.create') && <button>Add Asset</button>}
{can('reports.view') && <NavLink to="/reports">Reports</NavLink>}
```

Full permission name list is available from `GET /api/permissions` grouped by `module`.

---

### Pattern 7 — Low Stock Visual Warning

```js
// Consumables list table row
<tr style={{ background: row.isLowStock ? '#fff3cd' : 'transparent' }}>
  <td>{row.consumableType}</td>
  <td>{row.stockQty} {row.isLowStock && <Badge color="warning">Low Stock</Badge>}</td>
</tr>
```

---

### Pattern 8 — DataTables Integration (Paged Lists)

Most list endpoints use `page` + `pageSize`. To wire up a server-side DataTable:

```js
// On table draw / sort / page change
async function loadTable({ page, pageSize, search }) {
  const res = await api('get', '/api/assets', null, { page, pageSize, search });
  return {
    data: res.data,
    recordsTotal: res.pagination.total,
    recordsFiltered: res.pagination.total,
  };
}
```

---

*Guide generated from source code — GailAMS.Application DTOs, GailAMS.API Controllers, GailAMS.Infrastructure Services.*
