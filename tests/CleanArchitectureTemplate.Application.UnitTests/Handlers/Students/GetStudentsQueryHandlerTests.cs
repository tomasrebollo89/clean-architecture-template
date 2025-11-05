using Moq;
using CleanArchitectureTemplate.Domain.Entities;
using CleanArchitectureTemplate.Domain.Persistence.Repositories;
using CleanArchitectureTemplate.Domain.Persistence;
using CleanArchitectureTemplate.Application.Handlers.Students;
using CleanArchitectureTemplate.Application.Queries;

namespace CleanArchitectureTemplate.Application.UnitTests.Handlers.Students
{
    public class GetStudentsQueryHandlerTests
    {
        [Fact] 
        public async Task Handle_ShouldReturnCorrectStudentDtos_WhenStudentsExist()
        {
            // ARRANGE
            
            var studentId = Guid.NewGuid();
            var classId = Guid.NewGuid();

            var mockStudents = new List<Student>
            {
                new Student 
                { 
                    Id = studentId, 
                    FirstName = "Juan", 
                    LastName = "Perez",
                    Classes = new List<Class> 
                    {
                        new Class { Id = classId, Name = "Math I" }
                    }
                }
            };

            var mockStudentRepo = new Mock<IStudentsRepository>();
            
            mockStudentRepo
                .Setup(repo => repo.GetPagedAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockStudents);
                
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            mockUnitOfWork.Setup(uow => uow.StudentsRepository).Returns(mockStudentRepo.Object);

            var handler = new GetStudentsQueryHandler(mockUnitOfWork.Object);
            var query = new GetStudentsQuery { PageNumber = 1, PageSize = 10, SearchTerm = "" };


            // ACT
            
            var result = await handler.Handle(query, CancellationToken.None);
            var firstStudent = result.FirstOrDefault();

            // ASSERT
            Assert.NotNull(result);
            Assert.Single(result);
            
            Assert.Equal(studentId, firstStudent?.Id);
            Assert.Equal("Juan", firstStudent?.FirstName);
            
            Assert.NotNull(firstStudent?.Classes);
            Assert.Single(firstStudent.Classes);
            Assert.Equal(classId, firstStudent.Classes.First().Id);
            
            mockStudentRepo.Verify(
                repo => repo.GetPagedAsync(10, 1, "", It.IsAny<CancellationToken>()), 
                Times.Once(),
                "GetPagedAsync method must be called exactly one time with the query parameters."
            );
        }
    }
}