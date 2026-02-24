CREATE TABLE MST_QuestionLevel (

							QuestionLevelID			INT NOT NULL PRIMARY KEY, -- Primary Key AND -- FOREIGN  KEY
							QuesionLevel			NVARCHAR(100) NOT NULL,
  
						    UserID					INT NOT NULL, -- Foreign Key
							DateTime				DATETIME NOT NULL,
							Modified				DATETIME NOT NULL,
   
);

--Add a New Question Level

CREATE PROCEDURE AddQuestionLevel

						    @QuestionLevel			NVARCHAR(100),
						    @UserID					INT
AS

BEGIN

		    INSERT INTO MST_QuestionLevel (
												QuestionLevel,
												UserID,
												DateTime, 
												Modified
										  )

			VALUES (	
												@QuestionLevel,
												@UserID,
												GETDATE(),
												GETDATE()
											);

END;

--Update an Existing Question Level

CREATE PROCEDURE UpdateQuestionLevel
											@QuestionLevelID			INT,
											@QuestionLevel				NVARCHAR(100)
AS

BEGIN

											UPDATE MST_QuestionLevel
											SET QuestionLevel			=	@QuestionLevel,
											Modified					=	GETDATE()
											WHERE QuestionLevelID		=	@QuestionLevelID;

END;

--Get Question Level Details

CREATE PROCEDURE GetQuestionLevelDetails

	    @QuestionLevelID		INT
AS

BEGIN

											SELECT	
													QuestionLevelID,
													QuestionLevel,
													UserID, 
													DateTime,
													Modified

											FROM MST_QuestionLevel

											WHERE QuestionLevelID	=	@QuestionLevelID;

END;

--Delete a Question Level

CREATE PROCEDURE DeleteQuestionLevel

											@QuestionLevelID	INT

AS

BEGIN

											DELETE FROM MST_QuestionLevel

											WHERE QuestionLevelID	=	@QuestionLevelID;

END;

--List All Question Levels Created by a User

CREATE PROCEDURE GetQuestionLevelsByUser

				    @UserID		INT
AS

BEGIN

											SELECT	QuestionLevelID,
													QuestionLevel,
													DateTime, 
													Modified

											FROM MST_QuestionLevel

											WHERE		UserID	=	@UserID;

END;

