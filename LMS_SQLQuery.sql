CREATE DATABASE LoanManagementDB
USE LoanManagementDB


CREATE TABLE TblRole
(
	RoleId INT IDENTITY (1,1) PRIMARY KEY,
	RoleName NVARCHAR(20) NOT NULL
);

CREATE TABLE TblLogin
(
	UserId INT IDENTITY (1,1) PRIMARY KEY,
	UserName NVARCHAR(20) NOT NULL,
	UserPassword NVARCHAR(10) NOT NULL,
	RoleId INT NOT NULL,
	IsActive BIT NULL,

	CONSTRAINT FK_Login_Role
	FOREIGN KEY (RoleId)
	REFERENCES TblRole(RoleId)
);

CREATE TABLE TblCustomer
(
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT UNIQUE,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    Email NVARCHAR(100),
    Phone NVARCHAR(15),
    Address NVARCHAR(255),
    Status NVARCHAR(20), -- Approved / Rejected / Pending

    CONSTRAINT FK_Customer_Login
    FOREIGN KEY (UserId)
    REFERENCES TblLogin(UserId)
);

CREATE TABLE TblLoanOfficer
(
    OfficerId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT UNIQUE,
    Name NVARCHAR(100),
    Email NVARCHAR(100),
    Phone NVARCHAR(15),
    Status NVARCHAR(20), -- Approved / Rejected / Pending

    CONSTRAINT FK_Officer_Login
    FOREIGN KEY (UserId)
    REFERENCES TblLogin(UserId)
);

CREATE TABLE TblLoan
(
    LoanId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT,
    LoanAmount DECIMAL(10,2),
    LoanType NVARCHAR(50),
    DurationMonths INT,
    InterestRate DECIMAL(5,2),
    Status NVARCHAR(20), -- Pending / Approved / Rejected
    CreatedDate DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Loan_Customer
    FOREIGN KEY (CustomerId)
    REFERENCES TblCustomer(CustomerId)
);

CREATE TABLE TblBackgroundVerification
(
    VerificationId INT IDENTITY(1,1) PRIMARY KEY,
    LoanId INT,
    OfficerId INT,
    Remarks NVARCHAR(255),
    Status NVARCHAR(20), -- Pending / Approved / Rejected
    VerifiedDate DATETIME,

    CONSTRAINT FK_Background_Loan
    FOREIGN KEY (LoanId)
    REFERENCES TblLoan(LoanId),

    CONSTRAINT FK_Background_Officer
    FOREIGN KEY (OfficerId)
    REFERENCES TblLoanOfficer(OfficerId)
);

CREATE TABLE TblLoanVerification
(
    LoanVerificationId INT IDENTITY(1,1) PRIMARY KEY,
    LoanId INT,
    OfficerId INT,
    Remarks NVARCHAR(255),
    Status NVARCHAR(20), -- Approved / Rejected
    VerifiedDate DATETIME,

    CONSTRAINT FK_LoanVerify_Loan
    FOREIGN KEY (LoanId)
    REFERENCES TblLoan(LoanId),

    CONSTRAINT FK_LoanVerify_Officer
    FOREIGN KEY (OfficerId)
    REFERENCES TblLoanOfficer(OfficerId)
);

CREATE TABLE TblHelp
(
    HelpId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT,
    Message NVARCHAR(255),
    Reply NVARCHAR(255),
    Status NVARCHAR(20), -- Open / Closed
    CreatedDate DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Help_Login
    FOREIGN KEY (UserId)
    REFERENCES TblLogin(UserId)
);

CREATE TABLE TblFeedbackQuestion
(
    QuestionId INT IDENTITY(1,1) PRIMARY KEY,
    Question NVARCHAR(255)
);

CREATE TABLE TblFeedback
(
    FeedbackId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT,
    QuestionId INT,
    Answer NVARCHAR(255),

    CONSTRAINT FK_Feedback_Customer
    FOREIGN KEY (CustomerId)
    REFERENCES TblCustomer(CustomerId),

    CONSTRAINT FK_Feedback_Question
    FOREIGN KEY (QuestionId)
    REFERENCES TblFeedbackQuestion(QuestionId)
);

-- -----Stored Procedure----
--APPROVE / REJECT CUSTOMER
CREATE OR ALTER PROCEDURE sp_Admin_UpdateCustomerStatus
    @CustomerId INT,
    @Status NVARCHAR(20) -- Approved / Rejected
AS
BEGIN
    UPDATE TblCustomer
    SET Status = @Status
    WHERE CustomerId = @CustomerId
END;

--View Customers
CREATE OR ALTER PROCEDURE sp_Admin_ViewCustomers
AS
BEGIN
    SELECT * FROM TblCustomer
END;

-- APPROVE / REJECT LOAN OFFICER
CREATE OR ALTER PROCEDURE sp_Admin_UpdateOfficerStatus
    @OfficerId INT,
    @Status NVARCHAR(20)
AS
BEGIN
    UPDATE TblLoanOfficer
    SET Status = @Status
    WHERE OfficerId = @OfficerId
END;

-- VIEW LOAN OFFICERS
CREATE OR ALTER PROCEDURE sp_Admin_ViewLoanOfficers
AS
BEGIN
    SELECT * FROM TblLoanOfficer
END;

-- ASSIGN BACKGROUND VERIFICATION
CREATE OR ALTER PROCEDURE sp_Admin_AssignBackgroundVerification
    @LoanId INT,
    @OfficerId INT
AS
BEGIN
    INSERT INTO TblBackgroundVerification
    (LoanId, OfficerId, Status)
    VALUES
    (@LoanId, @OfficerId, 'Pending')
END;

--VIEW LOAN REQUESTS
CREATE OR ALTER PROCEDURE sp_Admin_ViewLoanRequests
AS
BEGIN
    SELECT l.*, 
           c.FirstName + ' ' + c.LastName AS CustomerName
    FROM TblLoan l
    INNER JOIN TblCustomer c ON l.CustomerId = c.CustomerId
END;

-- VIEW BACKGROUND VERIFICATION LIST
CREATE OR ALTER PROCEDURE sp_Admin_ViewBackgroundVerification
AS
BEGIN
    SELECT bv.*, lo.Name AS OfficerName
    FROM TblBackgroundVerification bv
    INNER JOIN TblLoanOfficer lo ON bv.OfficerId = lo.OfficerId
END;

EXEC sp_Admin_ViewBackgroundVerification

--UPDATE BACKGROUND VERIFICATION
CREATE OR ALTER PROCEDURE sp_Admin_UpdateBackgroundVerification
    @VerificationId INT,
    @Remarks NVARCHAR(255),
    @Status NVARCHAR(20)
AS
BEGIN
    UPDATE TblBackgroundVerification
    SET Remarks = @Remarks,
        Status = @Status
    WHERE VerificationId = @VerificationId
END;

EXEC sp_Admin_UpdateBackgroundVerification

-- DELETE BACKGROUND VERIFICATION
CREATE OR ALTER PROCEDURE sp_Admin_DeleteBackgroundVerification
    @VerificationId INT
AS
BEGIN
    DELETE FROM TblBackgroundVerification
    WHERE VerificationId = @VerificationId
END;

-- ASSIGN LOAN VERIFICATION
CREATE OR ALTER PROCEDURE sp_Admin_AssignLoanVerification
    @LoanId INT,
    @OfficerId INT
AS
BEGIN
    INSERT INTO TblLoanVerification
    (LoanId, OfficerId, Status)
    VALUES
    (@LoanId, @OfficerId, 'Pending')
END;

--VIEW LOAN VERIFICATION
CREATE OR ALTER PROCEDURE sp_Admin_ViewLoanVerification
AS
BEGIN
    SELECT lv.*, lo.Name AS OfficerName
    FROM TblLoanVerification lv
    INNER JOIN TblLoanOfficer lo ON lv.OfficerId = lo.OfficerId
END;

--UPDATE LOAN VERIFICATION
CREATE OR ALTER PROCEDURE sp_Admin_UpdateLoanVerification
    @LoanVerificationId INT,
    @Remarks NVARCHAR(255),
    @Status NVARCHAR(20)
AS
BEGIN
    UPDATE TblLoanVerification
    SET Remarks = @Remarks,
        Status = @Status
    WHERE LoanVerificationId = @LoanVerificationId
END;

-- DELETE LOAN VERIFICATION
CREATE OR ALTER PROCEDURE sp_Admin_DeleteLoanVerification
    @LoanVerificationId INT
AS
BEGIN
    DELETE FROM TblLoanVerification
    WHERE LoanVerificationId = @LoanVerificationId
END;

-- VIEW & UPDATE HELP REPORT
--View
CREATE OR ALTER PROCEDURE sp_Admin_ViewHelp
AS
BEGIN
    SELECT * FROM TblHelp
END;

--Update (Reply)
CREATE OR ALTER PROCEDURE sp_Admin_UpdateHelp
    @HelpId INT,
    @Reply NVARCHAR(255),
    @Status NVARCHAR(20)
AS
BEGIN
    UPDATE TblHelp
    SET Reply = @Reply,
        Status = @Status
    WHERE HelpId = @HelpId
END;

-- FEEDBACK QUESTIONS (CRUD)
--Add
CREATE OR ALTER PROCEDURE sp_Admin_AddFeedbackQuestion
    @Question NVARCHAR(255)
AS
BEGIN
    INSERT INTO TblFeedbackQuestion (Question)
    VALUES (@Question)
END;

--View
CREATE OR ALTER PROCEDURE sp_Admin_ViewFeedbackQuestions
AS
BEGIN
    SELECT * FROM TblFeedbackQuestion
END;

--Update
CREATE OR ALTER PROCEDURE sp_Admin_UpdateFeedbackQuestion
    @QuestionId INT,
    @Question NVARCHAR(255)
AS
BEGIN
    UPDATE TblFeedbackQuestion
    SET Question = @Question
    WHERE QuestionId = @QuestionId
END;

-- VIEW CUSTOMER FEEDBACK
CREATE OR ALTER PROCEDURE sp_Admin_ViewFeedback
AS
BEGIN
    SELECT f.*, 
           c.FirstName + ' ' + c.LastName AS CustomerName,
           q.Question
    FROM TblFeedback f
    INNER JOIN TblCustomer c ON f.CustomerId = c.CustomerId
    INNER JOIN TblFeedbackQuestion q ON f.QuestionId = q.QuestionId
END;

----CUSTOMER STORED PROCEDURES
-- APPLY LOAN
CREATE OR ALTER PROCEDURE sp_Customer_ApplyLoan
    @CustomerId INT,
    @LoanAmount DECIMAL(10,2),
    @LoanType NVARCHAR(50),
    @DurationMonths INT
AS
BEGIN
    INSERT INTO TblLoan
    (CustomerId, LoanAmount, LoanType, DurationMonths, Status)
    VALUES
    (@CustomerId, @LoanAmount, @LoanType, @DurationMonths, 'Pending')
END;

-- VIEW OWN LOANS
CREATE OR ALTER PROCEDURE sp_Customer_ViewLoans
    @CustomerId INT
AS
BEGIN
    SELECT * FROM TblLoan
    WHERE CustomerId = @CustomerId
END;

-- VIEW HELP
CREATE OR ALTER PROCEDURE sp_Customer_ViewHelp
AS
BEGIN
    SELECT * FROM TblHelp
END;

-- ADD FEEDBACK
CREATE OR ALTER PROCEDURE sp_Customer_AddFeedback
    @CustomerId INT,
    @QuestionId INT,
    @Answer NVARCHAR(255)
AS
BEGIN
    INSERT INTO TblFeedback (CustomerId, QuestionId, Answer)
    VALUES (@CustomerId, @QuestionId, @Answer)
END;

---- LOAN OFFICER STORED PROCEDURES
-- VIEW ASSIGNED LOANS
CREATE OR ALTER PROCEDURE sp_Officer_ViewAssignedLoans
    @OfficerId INT
AS
BEGIN
    SELECT l.*
    FROM TblLoan l
    INNER JOIN TblLoanVerification lv 
        ON l.LoanId = lv.LoanId
    WHERE lv.OfficerId = @OfficerId
END;

-- UPDATE LOAN VERIFICATION
CREATE OR ALTER PROCEDURE sp_Officer_UpdateLoanVerification
    @LoanVerificationId INT,
    @Remarks NVARCHAR(255),
    @Status NVARCHAR(20)
AS
BEGIN
    UPDATE TblLoanVerification
    SET Remarks = @Remarks,
        Status = @Status,
        VerifiedDate = GETDATE()
    WHERE LoanVerificationId = @LoanVerificationId
END;

-- VIEW HELP REPORT
CREATE OR ALTER PROCEDURE sp_Officer_ViewHelp
AS
BEGIN
    SELECT * FROM TblHelp
END;