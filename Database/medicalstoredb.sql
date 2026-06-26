-- Database: medicalstoredb
CREATE DATABASE IF NOT EXISTS medicalstoredb;
USE medicalstoredb;

-- Users table
CREATE TABLE IF NOT EXISTS Users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    role VARCHAR(50) NOT NULL,
    createdAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Insert default admin: admin / 1234
INSERT INTO Users (username, password, role) 
VALUES ('admin', '1234', 'Admin') 
ON DUPLICATE KEY UPDATE username=username;

-- Insert default employee: employee / 1234
INSERT INTO Users (username, password, role) 
VALUES ('employee', '1234', 'Employee') 
ON DUPLICATE KEY UPDATE username=username;


-- Medicines table
CREATE TABLE IF NOT EXISTS Medicines (
    id INT AUTO_INCREMENT PRIMARY KEY,
    medicineName VARCHAR(100) NOT NULL,
    category VARCHAR(50) NOT NULL,
    disease VARCHAR(100),
    company VARCHAR(100),
    batchNumber VARCHAR(50),
    manufactureDate DATE,
    expiryDate DATE,
    price DECIMAL(10,2) NOT NULL,
    quantity INT NOT NULL,
    description TEXT,
    barcode VARCHAR(100),
    image TEXT,
    createdAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

-- Sample medicines data (12 columns)
INSERT INTO Medicines (medicineName, category, disease, company, batchNumber, manufactureDate, expiryDate, price, quantity, description, barcode, image)
VALUES 
('Paracetamol 500mg', 'Tablet', 'Fever', 'GlaxoSmithKline', 'B101', '2026-01-01', '2028-12-31', 15.00, 150, 'Relief from mild to moderate pain and fever.', '8901058002014', ''),
('Amoxicillin 250mg', 'Capsule', 'Infection', 'Abbott Labs', 'B102', '2025-10-15', '2027-10-14', 45.50, 80, 'Antibiotic for bacterial infections.', '8901058002021', ''),
('Cough Syrup Benadryl', 'Syrup', 'Cough', 'Johnson & Johnson', 'B103', '2026-02-01', '2028-01-31', 110.00, 45, 'Soothing relief from wet and dry cough.', '8901058002038', ''),
('Cetirizine 10mg', 'Tablet', 'Allergy', 'Pfizer', 'B104', '2026-03-01', '2029-02-28', 12.00, 5, 'Antihistamine for seasonal allergy relief.', '8901058002045', ''), -- Low Stock
('Insulin Glargine', 'Injection', 'Diabetes', 'Sanofi', 'B105', '2025-12-01', '2026-06-30', 850.00, 20, 'Long-acting insulin analogue for diabetes.', '8901058002052', ''), -- Near Expiry
('Expired Aspirin', 'Tablet', 'Pain', 'Bayer', 'B106', '2023-01-01', '2025-12-31', 25.00, 50, 'Pain reliever.', '8901058002069', ''), -- Expired
('Out of Stock Vitamin C', 'Tablet', 'Immunity', 'Sandoz', 'B107', '2026-01-10', '2028-01-09', 50.00, 0, 'Vitamin C supplement.', '8901058002076', ''); -- Out of Stock

-- Bills table
CREATE TABLE IF NOT EXISTS Bills (
    id INT AUTO_INCREMENT PRIMARY KEY,
    customerName VARCHAR(100) NOT NULL,
    phone VARCHAR(20),
    doctorName VARCHAR(100),
    billDate DATETIME NOT NULL,
    total DECIMAL(10,2) NOT NULL,
    discount DECIMAL(10,2) DEFAULT 0.00,
    gst DECIMAL(10,2) DEFAULT 0.00,
    grandTotal DECIMAL(10,2) NOT NULL,
    paymentMethod VARCHAR(50) NOT NULL,
    createdAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- BillItems table
CREATE TABLE IF NOT EXISTS BillItems (
    id INT AUTO_INCREMENT PRIMARY KEY,
    billId INT NOT NULL,
    medicineId INT NOT NULL,
    quantity INT NOT NULL,
    price DECIMAL(10,2) NOT NULL,
    total DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (billId) REFERENCES Bills(id) ON DELETE CASCADE,
    FOREIGN KEY (medicineId) REFERENCES Medicines(id)
);
