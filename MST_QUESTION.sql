CREATE TABLE MST_Question
(
    QuestionID							INT PRIMARY KEY IDENTITY(1,1), -- Auto Increment
    QuestionText						NVARCHAR(100) NOT NULL,
	QuestionLevelID						INT NOT NULL,
    OptionA								NVARCHAR(100) NOT NULL,
    OptionB								NVARCHAR(100) NOT NULL,
    OptionC								NVARCHAR(100) NOT NULL,
    OptionD								NVARCHAR(100) NOT NULL,
    CorrectOption						NVARCHAR(100) NOT NULL,
	QuestionMarks						INT NOT NULL,
	Isactive							BIT NOT NULL,
    
    UserID								INT NOT NULL, -- Foreign Key
    Created								DATETIME DEFAULT GETDATE(),
    Modified							DATETIME NOT NULL,
    --CONSTRAINT FK_Quiz FOREIGN KEY (QuizID) REFERENCES Quiz(QuizID), -- Foreign Key Constraint
    --CONSTRAINT FK_User_quz FOREIGN KEY (UserID) REFERENCES Users(UserID) -- Foreign Key Constraint
);
--add a new question
---done-----
CREATE PROCEDURE Sp_MST_Question_NewQuestion

    @QuestionText			NVARCHAR(100),
    @QuestionLevelID		INT,
    @OptionA				NVARCHAR(100),
    @OptionB				NVARCHAR(100),
    @OptionC				NVARCHAR(100),
    @OptionD				NVARCHAR(100),
    @CorrectOption			NVARCHAR(100),
    @QuestionMarks			INT,
    @IsActive				BIT,
    @UserID					INT
AS
BEGIN
    INSERT INTO MST_Question 

							(
								QuestionText,
								QuestionLevelID,
								OptionA,
								OptionB,
								OptionC,
								OptionD,
								CorrectOption,
								QuestionMarks,
								IsActive,
								UserID,
								Modified
							)
    VALUES 

							(
								@QuestionText,
								@QuestionLevelID,
								@OptionA,
								@OptionB,
								@OptionC,
								@OptionD,
								@CorrectOption,
								@QuestionMarks,
								@IsActive,
								@UserID,
								GETDATE()
							);
END;

--Update an Existing Question

CREATE PROCEDURE Sp_MST_Question_UpdateQuestion
								@QuestionID			INT,
							    @QuestionText		NVARCHAR(255),
								@QuestionLevelID	INT,
							    @OptionA			NVARCHAR(255),
								@OptionB			NVARCHAR(255),
								@OptionC			NVARCHAR(255),
								@OptionD			NVARCHAR(255),
								@CorrectOption		NVARCHAR(10),
								@QuestionMarks		INT,
								@IsActive			BIT
AS
BEGIN
    UPDATE MST_Question
    SET 
								QuestionText	=		@QuestionText,
								QuestionLevelID =		@QuestionLevelID,
								OptionA			=		@OptionA,
								OptionB			=		@OptionB,
								OptionC			=		@OptionC,
							    OptionD			=		@OptionD,
								CorrectOption	=		@CorrectOption,
								QuestionMarks	=		@QuestionMarks,
								IsActive		=		@IsActive,
								Modified		=		GETDATE()

    WHERE						QuestionID		=		@QuestionID;
END;

--Get Question Details

CREATE PROCEDURE Sp_MST_Question_GetQuestionDetails

							    @QuestionID		INT
AS
BEGIN
								SELECT 
										QuestionID,
										QuestionText,
										QuestionLevelID, 
										OptionA,
										OptionB,
										OptionC,
										OptionD,
										CorrectOption, 
										QuestionMarks,
										IsActive,
										UserID,
										Created,
										Modified

    FROM MST_Question

    WHERE								QuestionID	=	@QuestionID;

END;

--Delete a Question

CREATE PROCEDURE Sp_MST_Question_DeleteQuestion

									    @QuestionID		INT
AS

BEGIN

    DELETE FROM MST_Question

    WHERE		
										QuestionID	=	@QuestionID;
END;

--List All Active Questions by User

CREATE PROCEDURE Sp_MST_Question_GetActiveQuestionsByUser
    @UserID INT
AS
BEGIN
    SELECT 
										QuestionID,
										QuestionText,
										QuestionLevelID,
										OptionA, 
										OptionB,
										OptionC,
										OptionD,
										CorrectOption,
										QuestionMarks, Created, Modified
    FROM MST_Question
    WHERE UserID = @UserID AND IsActive = 1;
END;
