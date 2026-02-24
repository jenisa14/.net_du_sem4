
CREATE TABLE MST_Users (

						   UserID			INT PRIMARY KEY IDENTITY(1,1), -- AutoIncrement
						   UserName			NVARCHAR(100) NOT NULL,
						   Password			NVARCHAR(100) NOT NULL,
						   Email			NVARCHAR(100) NOT NULL,
						   Mobile			NVARCHAR(100) NOT NULL,
						   IsActive			BIT NOT NULL,
						   IsAdmin			BIT NOT NULL,
						   Created			DATETIME DEFAULT GETDATE(),
						   Modified			DATETIME NOT NULL
);


--add a new user
CREATE PROCEDURE AddUser

							@UserName		NVARCHAR(100),
							@Password		NVARCHAR(100),
							@Email			NVARCHAR(100),
							@Mobile			NVARCHAR(100),
							@IsActive		BIT,
							@IsAdmin		BIT

AS

BEGIN

							INSERT INTO MST_Users(
													UserName,
													Password,
													Email,
													Mobile,
													IsActive,
													IsAdmin,
													Modified

												)

							VALUES (
													@UserName,
													@Password,
													@Email,
													@Mobile,
													@IsActive,
													@IsAdmin,
													GETDATE()
									);

END;

--Update an Existing User

CREATE PROCEDURE UpdateUser

													@UserID			INT,
													@UserName		NVARCHAR(100),
													@Password		NVARCHAR(100),
													@Email			NVARCHAR(100),
													@Mobile			NVARCHAR(100),
													@IsActive		BIT,
													@IsAdmin		BIT

AS

BEGIN

													UPDATE MST_Users

													SET UserName	=	@UserName,
														Password	=	@Password,
														Email		=	@Email,
														Mobile		=	@Mobile,
														IsActive	=	@IsActive,
														IsAdmin		=	@IsAdmin,
														Modified	=	GETDATE()
													WHERE UserID	=	@UserID;
END;

--Get User Details

CREATE PROCEDURE GetUserDetails

												    @UserID			INT
AS

BEGIN

													SELECT 
																UserID,
																UserName,
																Email,
																Mobile,
																IsActive,
																IsAdmin,
																Created,
																Modified

													FROM MST_Users

													WHERE		UserID	=	@UserID;

END;

--Delete a User

CREATE PROCEDURE DeleteUser

													 @UserID		INT

AS

BEGIN

													DELETE FROM MST_Users

													WHERE		UserID		=	@UserID;

END;

--List All Active Users

CREATE PROCEDURE GetActiveUsers

AS

BEGIN

													SELECT 
															UserID,
															UserName,
															Email, 
															Mobile,
															IsActive,
															IsAdmin,
															Created,
															Modified

													FROM	MST_Users

													WHERE	IsActive	=	 1;

END;