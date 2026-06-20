-- ============================================================
-- GAIL (India) Limited - Asset Management System
-- MySQL Schema
-- Stack: .NET + MySQL
-- ============================================================

SET FOREIGN_KEY_CHECKS = 0;

-- ============================================================
-- ADMIN MANAGEMENT
-- ============================================================

CREATE TABLE departments (
    id         INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    name       VARCHAR(255) NOT NULL,
    created_at DATETIME     DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME     DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted TINYINT(1)   DEFAULT 0
);

-- Roles are created with many-to-many linkage to departments & locations.
-- A single role (e.g. ADMIN) can span many departments and many locations.
CREATE TABLE roles (
    id         INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    name       VARCHAR(100) NOT NULL,
    created_at DATETIME     DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME     DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted TINYINT(1)   DEFAULT 0
);

-- Module-level permission strings (seeded once, e.g. "Issue Asset", "Asset Report")
CREATE TABLE permissions (
    id     INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    name   VARCHAR(150) NOT NULL,
    module VARCHAR(100),
    UNIQUE KEY uq_permission_name (name)
);

CREATE TABLE role_permissions (
    id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    role_id       INT UNSIGNED NOT NULL,
    permission_id INT UNSIGNED NOT NULL,
    UNIQUE KEY uq_role_perm (role_id, permission_id),
    FOREIGN KEY (role_id)       REFERENCES roles(id),
    FOREIGN KEY (permission_id) REFERENCES permissions(id)
);

CREATE TABLE users (
    id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    name          VARCHAR(255) NOT NULL,
    username      VARCHAR(100) NOT NULL,
    email         VARCHAR(255),
    mobile        VARCHAR(20),
    password_hash VARCHAR(255) NOT NULL,
    role_id       INT UNSIGNED,
    created_at    DATETIME   DEFAULT CURRENT_TIMESTAMP,
    updated_at    DATETIME   DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_active     TINYINT(1) DEFAULT 1,
    is_deleted    TINYINT(1) DEFAULT 0,
    UNIQUE KEY uq_username (username),
    FOREIGN KEY (role_id) REFERENCES roles(id)
);

-- ============================================================
-- LOCATION MANAGEMENT
-- ============================================================

-- Stores are state-level IT stores (e.g. RANCHI-IT STORE in Jharkhand)
CREATE TABLE stores (
    id         INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    state      VARCHAR(100) NOT NULL,
    name       VARCHAR(255) NOT NULL,
    remarks    TEXT,
    created_at DATETIME   DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME   DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted TINYINT(1) DEFAULT 0
);

-- Physical offices/sites (e.g. GUWAHATI BGPL, RANCHI)
CREATE TABLE locations (
    id             INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    name           VARCHAR(255) NOT NULL,
    address        TEXT         NOT NULL,
    state          VARCHAR(100) NOT NULL,
    store_id       INT UNSIGNED,
    gst_no         VARCHAR(50),
    plant_code     VARCHAR(50)  NOT NULL,
    gl_code        VARCHAR(50),
    contact_person VARCHAR(255),
    remarks        TEXT,
    created_at     DATETIME   DEFAULT CURRENT_TIMESTAMP,
    updated_at     DATETIME   DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted     TINYINT(1) DEFAULT 0,
    FOREIGN KEY (store_id) REFERENCES stores(id)
);

-- Role ↔ Location mapping (done after locations is created)
CREATE TABLE role_locations (
    id          INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    role_id     INT UNSIGNED NOT NULL,
    location_id INT UNSIGNED NOT NULL,
    UNIQUE KEY uq_role_loc (role_id, location_id),
    FOREIGN KEY (role_id)     REFERENCES roles(id),
    FOREIGN KEY (location_id) REFERENCES locations(id)
);

-- Role ↔ Department mapping
CREATE TABLE role_departments (
    id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    role_id       INT UNSIGNED NOT NULL,
    department_id INT UNSIGNED NOT NULL,
    UNIQUE KEY uq_role_dept (role_id, department_id),
    FOREIGN KEY (role_id)       REFERENCES roles(id),
    FOREIGN KEY (department_id) REFERENCES departments(id)
);

-- Rooms / floors / sections within a location (e.g. OIC ROOM, Fourth Floor)
CREATE TABLE sub_locations (
    id          INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    location_id INT UNSIGNED NOT NULL,
    name        VARCHAR(255) NOT NULL,
    remarks     TEXT,
    created_at  DATETIME   DEFAULT CURRENT_TIMESTAMP,
    updated_at  DATETIME   DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted  TINYINT(1) DEFAULT 0,
    FOREIGN KEY (location_id) REFERENCES locations(id)
);

-- ============================================================
-- EMPLOYEE MANAGEMENT
-- ============================================================

-- e.g. GAIL EMPLOYEE, RANCHI-COMMON, BOKARO COMMON
CREATE TABLE employment_types (
    id         INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    name       VARCHAR(255) NOT NULL,
    created_at DATETIME   DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME   DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted TINYINT(1) DEFAULT 0
);

CREATE TABLE employees (
    id                 INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    employment_type_id INT UNSIGNED NOT NULL,
    cpf_no             VARCHAR(20),              -- GAIL employee ID (e.g. 00000374)
    name               VARCHAR(255) NOT NULL,
    contact_no         VARCHAR(20),
    email              VARCHAR(255),
    designation        VARCHAR(255),
    department_id      INT UNSIGNED,
    grade              VARCHAR(20),             -- e.g. E3, E8, E6
    date_of_birth      DATE,
    joining_date       DATE,
    termination_date   DATE,
    location_id        INT UNSIGNED,
    sub_location_id    INT UNSIGNED,
    hod_employee_id    INT UNSIGNED,            -- points to HOD employee (self-ref)
    created_at         DATETIME   DEFAULT CURRENT_TIMESTAMP,
    updated_at         DATETIME   DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted         TINYINT(1) DEFAULT 0,
    FOREIGN KEY (employment_type_id) REFERENCES employment_types(id),
    FOREIGN KEY (department_id)      REFERENCES departments(id),
    FOREIGN KEY (location_id)        REFERENCES locations(id),
    FOREIGN KEY (sub_location_id)    REFERENCES sub_locations(id),
    FOREIGN KEY (hod_employee_id)    REFERENCES employees(id)
);

-- ============================================================
-- ASSET MANAGEMENT
-- ============================================================

-- Represents a type+make+model combination with vendor/warranty details.
-- e.g. PC / DELL / OPTIPLEX 5050 with AMC from TRANSTEK.
CREATE TABLE asset_types (
    id                     INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    image_path             VARCHAR(500),
    name                   VARCHAR(255) NOT NULL,   -- e.g. PC, DISPLAY, LAPTOP
    other_info             TEXT,
    make                   VARCHAR(255) NOT NULL,   -- e.g. DELL, HP, ACER
    model                  VARCHAR(255) NOT NULL,   -- e.g. OPTIPLEX 5050
    specification          TEXT,
    warranty_amc_status    ENUM('Warranty','AMC','Not Available') NOT NULL DEFAULT 'Not Available',
    warranty_amc_start_date DATE,
    warranty_amc_end_date  DATE,
    vendor_name            VARCHAR(255),
    vendor_address         TEXT,
    vendor_contract_no     VARCHAR(255) NOT NULL,
    vendor_email           VARCHAR(255),
    vendor_contact_no      VARCHAR(20)  NOT NULL,
    purchased              ENUM('Yes','No') NOT NULL DEFAULT 'Yes',
    unit_purchased_value   DECIMAL(15,2),           -- base amount
    productive_life        VARCHAR(50)  NOT NULL,   -- e.g. "4 Years", "3 Years"
    document_path          VARCHAR(500),
    document_remarks       TEXT,
    remarks                TEXT,
    location_id            INT UNSIGNED,
    created_at             DATETIME   DEFAULT CURRENT_TIMESTAMP,
    updated_at             DATETIME   DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted             TINYINT(1) DEFAULT 0,
    FOREIGN KEY (location_id) REFERENCES locations(id)
);

-- Individual physical asset instances (each has a unique serial number)
CREATE TABLE assets (
    id                       INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    asset_image_path         VARCHAR(500),
    serial_no_image_path     VARCHAR(500),
    qr_code_image_path       VARCHAR(500),
    asset_type_id            INT UNSIGNED NOT NULL,
    store_id                 INT UNSIGNED NOT NULL,
    serial_no                VARCHAR(255) NOT NULL,
    company_code             VARCHAR(100) NOT NULL,
    capitalized_plant_code   VARCHAR(100) NOT NULL,
    sap_asset_id             VARCHAR(100) NOT NULL,
    barcode_id               VARCHAR(100),           -- auto-generated for QR/barcode print
    acquisition              TEXT,
    remarks                  TEXT,
    -- Available = in store, Issued = with employee, Returned = back from employee, Buyback = beyond productive life
    status                   ENUM('Available','Issued','Returned','Buyback','Disposed') DEFAULT 'Available',
    created_at               DATETIME   DEFAULT CURRENT_TIMESTAMP,
    updated_at               DATETIME   DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted               TINYINT(1) DEFAULT 0,
    FOREIGN KEY (asset_type_id) REFERENCES asset_types(id),
    FOREIGN KEY (store_id)      REFERENCES stores(id)
);

-- Issue transaction header (one header can carry multiple assets)
CREATE TABLE issue_assets (
    id                   INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    issued_on            DATETIME     DEFAULT CURRENT_TIMESTAMP,
    employment_type_id   INT UNSIGNED NOT NULL,
    employee_id          INT UNSIGNED NOT NULL,
    hod_employee_id      INT UNSIGNED,              -- HOD CPF at time of issue
    requisition_file_path VARCHAR(500),
    receipt_file_path    VARCHAR(500),
    created_by           INT UNSIGNED,
    created_at           DATETIME   DEFAULT CURRENT_TIMESTAMP,
    updated_at           DATETIME   DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted           TINYINT(1) DEFAULT 0,
    FOREIGN KEY (employment_type_id) REFERENCES employment_types(id),
    FOREIGN KEY (employee_id)        REFERENCES employees(id),
    FOREIGN KEY (hod_employee_id)    REFERENCES employees(id),
    FOREIGN KEY (created_by)         REFERENCES users(id)
);

-- Each row = one asset line in an issue transaction
CREATE TABLE issue_asset_items (
    id                  INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    issue_asset_id      INT UNSIGNED NOT NULL,
    asset_id            INT UNSIGNED NOT NULL,
    standby_replacement ENUM('Standby','Replacement','None') DEFAULT 'None',
    is_common           TINYINT(1) DEFAULT 0,
    remarks             TEXT,
    is_returned         TINYINT(1) DEFAULT 0,
    FOREIGN KEY (issue_asset_id) REFERENCES issue_assets(id),
    FOREIGN KEY (asset_id)       REFERENCES assets(id)
);

-- Return transaction header
CREATE TABLE return_assets (
    id                     INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    returned_on            DATETIME     DEFAULT CURRENT_TIMESTAMP,
    employment_type_id     INT UNSIGNED NOT NULL,
    employee_id            INT UNSIGNED NOT NULL,
    hod_employee_id        INT UNSIGNED,
    return_receipt_file_path VARCHAR(500),
    created_by             INT UNSIGNED,
    created_at             DATETIME   DEFAULT CURRENT_TIMESTAMP,
    updated_at             DATETIME   DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (employment_type_id) REFERENCES employment_types(id),
    FOREIGN KEY (employee_id)        REFERENCES employees(id),
    FOREIGN KEY (hod_employee_id)    REFERENCES employees(id),
    FOREIGN KEY (created_by)         REFERENCES users(id)
);

-- Each row = one asset being returned, linked to original issue line
CREATE TABLE return_asset_items (
    id                   INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    return_asset_id      INT UNSIGNED NOT NULL,
    issue_asset_item_id  INT UNSIGNED NOT NULL,
    asset_id             INT UNSIGNED NOT NULL,
    remarks              TEXT,
    FOREIGN KEY (return_asset_id)     REFERENCES return_assets(id),
    FOREIGN KEY (issue_asset_item_id) REFERENCES issue_asset_items(id),
    FOREIGN KEY (asset_id)            REFERENCES assets(id)
);

-- ============================================================
-- CONSUMABLE MANAGEMENT
-- ============================================================

-- A consumable is tied to an asset_type (the parent IT asset it serves).
-- e.g. a toner cartridge consumable tied to a PRINTER asset_type.
CREATE TABLE consumables (
    id                  INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    asset_type_id       INT UNSIGNED,              -- linked IT asset type
    store_id            INT UNSIGNED NOT NULL,
    consumable_type     VARCHAR(255) NOT NULL,
    consumable_make     VARCHAR(255) NOT NULL,
    consumable_model    VARCHAR(255) NOT NULL,
    contract_no         VARCHAR(255),
    warranty_status     ENUM('Warranty','AMC','Not Available') NOT NULL DEFAULT 'Not Available',
    warranty_start_date DATE,
    warranty_end_date   DATE,
    vendor_name         VARCHAR(255),
    vendor_address      TEXT,
    vendor_email        VARCHAR(255),
    vendor_contact_no   VARCHAR(20),
    contract_qty        INT     NOT NULL DEFAULT 0,
    stock_qty           INT     NOT NULL DEFAULT 0,  -- decremented on each issue
    low_stock_threshold INT     NOT NULL DEFAULT 0,  -- alert when stock_qty <= this
    purchased           ENUM('Yes','No'),
    remarks             TEXT,
    created_at          DATETIME   DEFAULT CURRENT_TIMESTAMP,
    updated_at          DATETIME   DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted          TINYINT(1) DEFAULT 0,
    FOREIGN KEY (asset_type_id) REFERENCES asset_types(id),
    FOREIGN KEY (store_id)      REFERENCES stores(id)
);

-- Issue consumable transaction header
CREATE TABLE issue_consumables (
    id                    INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    issued_on             DATETIME     DEFAULT CURRENT_TIMESTAMP,
    employment_type_id    INT UNSIGNED NOT NULL,
    employee_id           INT UNSIGNED NOT NULL,
    hod_employee_id       INT UNSIGNED,
    requisition_file_path VARCHAR(500),
    receipt_file_path     VARCHAR(500),
    created_by            INT UNSIGNED,
    created_at            DATETIME   DEFAULT CURRENT_TIMESTAMP,
    updated_at            DATETIME   DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted            TINYINT(1) DEFAULT 0,
    FOREIGN KEY (employment_type_id) REFERENCES employment_types(id),
    FOREIGN KEY (employee_id)        REFERENCES employees(id),
    FOREIGN KEY (hod_employee_id)    REFERENCES employees(id),
    FOREIGN KEY (created_by)         REFERENCES users(id)
);

-- Each row = one consumable line in an issue transaction
CREATE TABLE issue_consumable_items (
    id                   INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    issue_consumable_id  INT UNSIGNED NOT NULL,
    consumable_id        INT UNSIGNED NOT NULL,
    allot_qty            INT          NOT NULL,
    consumable_sn        VARCHAR(255),
    remarks              TEXT,
    FOREIGN KEY (issue_consumable_id) REFERENCES issue_consumables(id),
    FOREIGN KEY (consumable_id)       REFERENCES consumables(id)
);

-- ============================================================
-- PREVENTIVE MAINTENANCE
-- ============================================================

-- PM schedule: defines how often an asset_type needs maintenance
CREATE TABLE preventive_maintenances (
    id                            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    asset_type_id                 INT UNSIGNED NOT NULL,
    pm_schedule_frequency_months  INT          NOT NULL DEFAULT 0,
    created_at                    DATETIME   DEFAULT CURRENT_TIMESTAMP,
    updated_at                    DATETIME   DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted                    TINYINT(1) DEFAULT 0,
    FOREIGN KEY (asset_type_id) REFERENCES asset_types(id)
);

-- PM activity log: records each completed maintenance event
-- Select Employee -> gets their issued assets of the scheduled type
-- pm_done_by is the engineer/vendor who performed the work
CREATE TABLE pm_activities (
    id                         INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    preventive_maintenance_id  INT UNSIGNED NOT NULL,
    employee_id                INT UNSIGNED NOT NULL,   -- employee whose assets were serviced
    pm_done_by                 VARCHAR(255) NOT NULL,   -- engineer name (free text)
    pm_report_file_path        VARCHAR(500),
    pm_done_date               DATETIME   DEFAULT CURRENT_TIMESTAMP,
    created_by                 INT UNSIGNED,
    created_at                 DATETIME   DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (preventive_maintenance_id) REFERENCES preventive_maintenances(id),
    FOREIGN KEY (employee_id)               REFERENCES employees(id),
    FOREIGN KEY (created_by)                REFERENCES users(id)
);

SET FOREIGN_KEY_CHECKS = 1;

-- ============================================================
-- SEED: Permission names (module access tokens)
-- ============================================================

INSERT INTO permissions (name, module) VALUES
('Dashboard',                  'Dashboard'),
('Admin Management',           'Admin'),
('Department',                 'Admin'),
('Role',                       'Admin'),
('Permission',                 'Admin'),
('Create Users',               'Admin'),
('User List',                  'Admin'),
('Location Management',        'Location'),
('Location',                   'Location'),
('Sub Location',               'Location'),
('Store',                      'Location'),
('Employee Management',        'Employee'),
('Employment Type',            'Employee'),
('Employee',                   'Employee'),
('Asset Management',           'Asset'),
('Asset Type',                 'Asset'),
('Asset',                      'Asset'),
('Issue Asset',                'Asset'),
('Issue Asset List',           'Asset'),
('Return Asset',               'Asset'),
('Return Asset List',          'Asset'),
('Print QR Code Barcode',      'Asset'),
('Consumable Management',      'Consumable'),
('Consumable',                 'Consumable'),
('Issue Consumable',           'Consumable'),
('Issue Consumable List',      'Consumable'),
('Preventive Maintenance Manag.', 'PM'),
('Preventive Maintenance',     'PM'),
('Print P.M. Formate',         'PM'),
('Update P.M. Activity',       'PM'),
('Reports',                    'Reports'),
('User Report',                'Reports'),
('Employee Report',            'Reports'),
('Asset Report',               'Reports'),
('Asset Transfer Report',      'Reports'),
('Issue Asset Report',         'Reports'),
('Consumable Report',          'Reports'),
('Consumable Issue Report',    'Reports'),
('Consumable Availability Report', 'Reports'),
('P.M. Activity report',       'Reports'),
('AMC warranty Due Report',    'Reports'),
('BuyBack',                    'Reports');
