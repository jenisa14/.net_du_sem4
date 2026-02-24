--Create Quiz Table
CREATE TABLE MST_QuizWizeQuestion(

								    QuizWiseQuestionID			INT NOT NULL PRIMARY KEY, -- Primary Key
									QuizID						INT NOT NULL,
									QuestionID					INT NOT NULL,
   
								    UserID						INT NOT NULL, 
									Created						DATETIME DEFAULT GETDATE(),
								    Modified					DATETIME NOT NULL,
  
);

--add new quiz

CREATE PROCEDURE AddQuiz

									@QuizName					NVARCHAR(100),
									@TotalQuestions				INT,
									@QuizDate					DATETIME,
									@UserID						INT
AS

BEGIN

    INSERT INTO MST_Quiz(
									QuizName,
									TotalQuestions,
									QuizDate,
									UserID,
									Modified
									
						)

    VALUES (
									@QuizName,
									@TotalQuestions,
									@QuizDate,
									@UserID, 
									GETDATE());

END;

--update quiz details

CREATE PROCEDURE UpdateQuiz
							      @QuizID				INT,
								  @QuizName				NVARCHAR(100),
								  @TotalQuestions		INT,
								  @QuizDate				DATETIME
AS

BEGIN

								UPDATE MST_Quiz

								SET QuizName		=		@QuizName,
									TotalQuestions	=		@TotalQuestions,
									QuizDate		=		@QuizDate,
									Modified		=		GETDATE()

								WHERE QuizID		=		@QuizID;
END;

--get quiz details

CREATE PROCEDURE GetQuizDetails

								    @QuizID			INT
AS

BEGIN

								SELECT 
											QuizID,
											QuizName,
											TotalQuestions,
											QuizDate,
											UserID,
											Created,
											Modified

								FROM MST_Quiz

								WHERE		QuizID		=	@QuizID;

END;

--delete quiz

CREATE PROCEDURE DeleteQuiz

										    @QuizID			INT
AS

BEGIN

								DELETE FROM		MST_Quiz
								WHERE			QuizID		=	@QuizID;

END;

--List All Quizzes by a User

CREATE PROCEDURE GetQuizzesByUser

										    @UserID		INT
AS

BEGIN

								SELECT 
											QuizID,
											QuizName,
											TotalQuestions,
											QuizDate,
											Created,
											Modified

								FROM		MST_Quiz

								WHERE		UserID = @UserID;

END;

