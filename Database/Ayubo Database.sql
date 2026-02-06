CREATE DATABASE Ayubo_Leisure_PVT_LTD

CREATE TABLE Payment_Type(Payment_Type_ID INT PRIMARY KEY, Payment_Type VARCHAR(20))

CREATE TABLE Customer(Customer_ID INT PRIMARY KEY, Name VARCHAR(20), Address VARCHAR (30), Contact_No INT, License_No VARCHAR(20), License_Exp_Date VARCHAR(10))

CREATE TABLE Packages(Package_ID INT PRIMARY KEY, Package_Name VARCHAR(30), Maximum_KM INT)

CREATE TABLE Fuel_Type(Fuel_Type_ID INT PRIMARY KEY, Type VARCHAR(20))

CREATE TABLE Driver(Driver_ID INT PRIMARY KEY, Name VARCHAR(20), Age INT, Address VARCHAR (30), Contact_No INT, License_No VARCHAR(20), License_Exp_Date VARCHAR(10), Overnight_Charge INT)

CREATE TABLE Rent_Rate(Rate_ID INT PRIMARY KEY, Rate_per_Day INT, Rate_per_Week INT, Rate_per_Month INT)

CREATE TABLE Vehicle_Type(Vehicle_Type_ID INT PRIMARY KEY, Vehicle_Type_Name VARCHAR(30), Rate_ID INT FOREIGN KEY REFERENCES Rent_Rate(Rate_ID))

CREATE TABLE Workshop(Workshop_ID INT PRIMARY KEY, Name VARCHAR(20), Address VARCHAR(30), Contact_No INT)

CREATE TABLE Vehicle(Vehicle_No VARCHAR(20) PRIMARY KEY, Name VARCHAR(20), Seats INT, Insurance_No VARCHAR(20), Insurance_Exp_Date VARCHAR(10), License_No VARCHAR(20), License_Exp_Date VARCHAR(10), Fuel_Type_ID INT FOREIGN KEY REFERENCES Fuel_Type(Fuel_Type_ID), Vehicle_Type_ID INT FOREIGN KEY REFERENCES Vehicle_Type(Vehicle_Type_ID), Workshop_ID INT FOREIGN KEY REFERENCES Workshop(Workshop_ID))

CREATE TABLE Hire_Payment(Hire_Payment_ID INT PRIMARY KEY, Basic_Hire_Charge INT, Extra_Hour_Charge INT, Extra_KM_Charge INT, Waiting_Charge INT, Vehicle_Night_Parking_Charge INT, Overnight_Stay_Charge INT, Total_Amount INT, Payment_Type_ID INT FOREIGN KEY REFERENCES Payment_Type(Payment_Type_ID))

CREATE TABLE Hire(Hire_ID INT PRIMARY KEY, Starting_KM_Reading INT, Ending_KM_Reading INT, Maximum_Hours INT, Start_Date VARCHAR(10), 
End_Date VARCHAR(10), Start_Time VARCHAR(10), End_Time VARCHAR(10), Extra_Charge_per_Hour INT, Extra_Charge_per_KM INT, 
Customer_ID INT FOREIGN KEY REFERENCES Customer(Customer_ID), Hire_Payment_ID INT FOREIGN KEY REFERENCES Hire_Payment(Hire_Payment_ID), 
Package_ID INT FOREIGN KEY REFERENCES Packages(Package_ID), Driver_ID INT FOREIGN KEY REFERENCES Driver(Driver_ID), 
Vehicle_No VARCHAR(20) FOREIGN KEY REFERENCES Vehicle(Vehicle_No))

CREATE TABLE Rental_Payment(Rental_Payment_ID INT PRIMARY KEY, Driver_Charge INT, Vehicle_Charge INT, Basic_Rental_Charge INT, Pay_Date VARCHAR(10), Total_Amount INT, Payment_Type_ID INT FOREIGN KEY REFERENCES Payment_Type(Payment_Type_ID))

CREATE TABLE Rental(Rental_ID INT PRIMARY KEY, Booking_Date VARCHAR(10), Start_Date VARCHAR(10), End_Date VARCHAR(10), Customer_ID INT FOREIGN KEY REFERENCES Customer(Customer_ID), Rental_Payment_ID INT FOREIGN KEY REFERENCES Rental_Payment(Rental_Payment_ID), Driver_ID INT FOREIGN KEY REFERENCES Driver(Driver_ID), Vehicle_No VARCHAR(20) FOREIGN KEY REFERENCES Vehicle(Vehicle_No))

select * from Driver
