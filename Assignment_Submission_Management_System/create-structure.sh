#!/usr/bin/env bash

# Create directories
mkdir -p Controllers
mkdir -p DTOs/Auth
mkdir -p DTOs/Assignment
mkdir -p DTOs/Submission
mkdir -p DTOs/Class
mkdir -p DTOs/Subject
mkdir -p DTOs/User
mkdir -p Interfaces/Services
mkdir -p Interfaces/Repositories
mkdir -p Services
mkdir -p Repositories
mkdir -p Middleware
mkdir -p Helpers
mkdir -p Mappings
mkdir -p Validators
mkdir -p Filters
mkdir -p Extensions

# Create empty .cs files (no code)
touch Controllers/AuthController.cs
touch Controllers/AdminController.cs
touch Controllers/TeacherController.cs
touch Controllers/StudentController.cs

touch DTOs/Auth/LoginRequestDto.cs
touch DTOs/Auth/LoginResponseDto.cs
touch DTOs/Auth/RegisterRequestDto.cs

touch DTOs/Assignment/AssignmentCreateDto.cs
touch DTOs/Assignment/AssignmentUpdateDto.cs
touch DTOs/Assignment/AssignmentResponseDto.cs
touch DTOs/Assignment/AssignmentListResponseDto.cs

touch DTOs/Submission/SubmissionCreateDto.cs
touch DTOs/Submission/SubmissionUpdateDto.cs
touch DTOs/Submission/SubmissionResponseDto.cs
touch DTOs/Submission/SubmissionGradeDto.cs

touch DTOs/Class/ClassCreateDto.cs
touch DTOs/Class/ClassUpdateDto.cs
touch DTOs/Class/ClassResponseDto.cs

touch DTOs/Subject/SubjectCreateDto.cs
touch DTOs/Subject/SubjectUpdateDto.cs
touch DTOs/Subject/SubjectResponseDto.cs

touch DTOs/User/UserCreateDto.cs
touch DTOs/User/UserUpdateDto.cs
touch DTOs/User/UserResponseDto.cs

touch Interfaces/Services/IAuthService.cs
touch Interfaces/Services/IAssignmentService.cs
touch Interfaces/Services/ISubmissionService.cs
touch Interfaces/Services/IClassService.cs
touch Interfaces/Services/ISubjectService.cs
touch Interfaces/Services/IUserService.cs

touch Interfaces/Repositories/IGenericRepository.cs
touch Interfaces/Repositories/IAssignmentRepository.cs
touch Interfaces/Repositories/ISubmissionRepository.cs
touch Interfaces/Repositories/IUserRepository.cs

touch Services/AuthService.cs
touch Services/AssignmentService.cs
touch Services/SubmissionService.cs
touch Services/ClassService.cs
touch Services/SubjectService.cs
touch Services/UserService.cs

touch Repositories/GenericRepository.cs
touch Repositories/AssignmentRepository.cs
touch Repositories/SubmissionRepository.cs
touch Repositories/UserRepository.cs

touch Middleware/ExceptionHandlingMiddleware.cs
touch Middleware/RequestLoggingMiddleware.cs

touch Helpers/JwtHelper.cs
touch Helpers/PasswordHelper.cs

touch Mappings/AutoMapperProfile.cs

touch Validators/AssignmentValidator.cs
touch Validators/SubmissionValidator.cs

touch Filters/AuthorizeRoleAttribute.cs

touch Extensions/ServiceExtensions.cs

echo "✅ All folders and empty .cs files created successfully!"