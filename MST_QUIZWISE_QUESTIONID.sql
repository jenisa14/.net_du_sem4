CREATE TABLE MST_QuizWizeQuestion(

								    QuizWiseQuestionID		INT NOT NULL PRIMARY KEY, -- Primary Key
									QuizID					INT NOT NULL,
									QuestionID				INT NOT NULL,
   
									UserID					INT NOT NULL, 
									Created					DATETIME DEFAULT GETDATE(),
									Modified				DATETIME NOT NULL,
  
);

 --Add a New Record

 CREATE PROCEDURE AddQuizWiseQuestion

									@QuizID			INT,
									@QuestionID		INT,
									@UserID			INT

AS

BEGIN

		    INSERT INTO MST_QuizWizeQuestion(
												QuizID, 
												QuestionID, 
												UserID,
												Created, 
												Modified
											)

			VALUES (
												@QuizID,
												@QuestionID,
												@UserID,
												GETDATE(),
												GETDATE()
					);

END;

--Update an Existing Record

CREATE PROCEDURE UpdateQuizWiseQuestion

											@QuizWiseQuestionID		INT,
											@QuizID					INT,
											@QuestionID				INT

AS

BEGIN

											UPDATE MST_QuizWizeQuestion

											SET			QuizID			=	@QuizID,
														QuestionID		=	@QuestionID,
														Modified		=	GETDATE()

											WHERE QuizWiseQuestionID	= @QuizWiseQuestionID;

END;

--Get Details of a Quiz-Question Mapping

CREATE PROCEDURE GetQuizWiseQuestionDetails

														@QuizWiseQuestionID		INT

AS

BEGIN

											SELECT	
													QuizWiseQuestionID,
													QuizID,
													QuestionID,
													UserID,
													Created,
													Modified

											FROM	MST_QuizWizeQuestion

											WHERE	QuizWiseQuestionID	=	@QuizWiseQuestionID;

END;

--Delete a Quiz-Question Mapping

CREATE PROCEDURE DeleteQuizWiseQuestion

										 @QuizWiseQuestionID	INT
AS

BEGIN

										DELETE FROM MST_QuizWizeQuestion

										WHERE	QuizWiseQuestionID		=	@QuizWiseQuestionID;

END;

--List All Questions for a Quiz

CREATE PROCEDURE GetQuestionsByQuiz

										@QuizID		INT

AS

BEGIN

										SELECT 
												QWQ.QuizWiseQuestionID,
												QWQ.QuestionID,
												QWQ.Created,
												QWQ.Modified,
												Q.QuestionText,
												Q.OptionA,
												Q.OptionB,
												Q.OptionC,
												Q.OptionD,
												Q.CorrectOption

										FROM	MST_QuizWizeQuestion QWQ

										INNER JOIN MST_Question Q ON Q.QuestionID	=	QWQ.QuestionID

										WHERE						QWQ.QuizID		=	@QuizID;

END;