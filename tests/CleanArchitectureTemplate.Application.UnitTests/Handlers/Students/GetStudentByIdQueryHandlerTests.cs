using Moq;
using CleanArchitectureTemplate.Domain.Persistence.Repositories;
using CleanArchitectureTemplate.Application.Handlers.Students;
using CleanArchitectureTemplate.Domain.Persistence;
using CleanArchitectureTemplate.Domain.Entities;
using CleanArchitectureTemplate.Application.Queries;
using CleanArchitectureTemplate.Application.Dtos;

namespace CleanArchitectureTemplate.Application.UnitTests.Handlers.Students
{
    public class GetStudentByIdQueryHandlerTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IStudentsRepository> _mockStudentRepo;
        private readonly GetStudentByIdQueryHandler _handler;

        // Constructor/Setup: Prepara las dependencias mockeadas una vez
        public GetStudentByIdQueryHandlerTests()
        {
            // Inicializar Mocks
            _mockStudentRepo = new Mock<IStudentsRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();

            // Configurar el UoW para que devuelva el repositorio mockeado
            _mockUnitOfWork.Setup(uow => uow.StudentsRepository).Returns(_mockStudentRepo.Object);

            // Inicializar el Handler con las dependencias mockeadas
            _handler = new GetStudentByIdQueryHandler(_mockUnitOfWork.Object);
        }
        
        [Fact]
        public async Task Handle_ExistingStudent_ShouldReturnMappedStudentDto()
        {
            // ARRANGE
            var studentId = Guid.NewGuid();
            var classId = Guid.NewGuid();
            
            var studentEntity = new Student
            {
                Id = studentId,
                FirstName = "Alice",
                LastName = "Smith",
                Classes = new List<Class> 
                {
                    new Class { Id = classId, Name = "History II" }
                }
            };
            
            _mockStudentRepo
                .Setup(repo => repo.GetByIdAsync(studentId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(studentEntity);

            var query = new GetStudentByIdQuery { Id = studentId };

            // ACT
            var result = await _handler.Handle(query, CancellationToken.None);

            // ASSERT
            Assert.NotNull(result);
            Assert.IsType<StudentDto>(result);

            Assert.Equal(studentId, result.Id);
            Assert.Equal("Alice", result.FirstName);

            Assert.NotNull(result.Classes);
            Assert.Single(result.Classes);
            Assert.Equal("History II", result.Classes.First().Name);
            
            _mockStudentRepo.Verify(
                repo => repo.GetByIdAsync(studentId, It.IsAny<CancellationToken>()), 
                Times.Once(),
                "GetByIdAsync must be called exactly one time with the correct Id."
            );
        }

        [Fact]
        public async Task Handle_NonExistingStudent_ShouldReturnNull()
        {
            // ARRANGE
            var nonExistentId = Guid.NewGuid();
            
            _mockStudentRepo
                .Setup(repo => repo.GetByIdAsync(nonExistentId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Student)null);

            var query = new GetStudentByIdQuery { Id = nonExistentId };

            // ACT
            var result = await _handler.Handle(query, CancellationToken.None);

            // ASSERT
            Assert.Null(result); 

            _mockStudentRepo.Verify(
                repo => repo.GetByIdAsync(nonExistentId, It.IsAny<CancellationToken>()), 
                Times.Once(),
                "GetByIdAsync must be called exactly one time."
            );
        }
    }
}