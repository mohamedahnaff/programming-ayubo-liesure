
SELECT * FROM Hire H JOIN Customer C ON H.Customer_ID = C.Customer_ID JOIN Vehicle V ON H.Vehicle_No = V.Vehicle_No JOIN Vehicle_Type VT ON V.Vehicle_Type_ID = VT.Vehicle_Type_ID JOIN Packages P ON H.Package_ID = P.Package_ID JOIN Driver D ON H.Driver_ID = D.Driver_ID WHERE Hire_ID = 5


SELECT * FROM hire

