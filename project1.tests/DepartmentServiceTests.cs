using Xunit;
using Moq;
using project1.Interfaces;
using project1.Models;
using project1.Services;

namespace project1.tests;

public class DepartmentServiceTests
{
    [Fact]
    public void All_ReturnsDepartments()
    {
        var repo = new Mock<IDepartmentRepository>();
        var expected = new List<Department> { new(1, "ECE"), new(2, "CSE") };
        repo.Setup(r => r.All()).Returns(expected);
        var service = new DepartmentService(repo.Object);
        Assert.Equal(expected, service.All());
        repo.Verify(r => r.All(), Times.Once);
    }

    [Fact]
    public void All_RepositoryException_PropagatesException()
    {
        var repo = new Mock<IDepartmentRepository>();
        repo.Setup(r => r.All()).Throws(new InvalidOperationException("Simulated repository failure"));
        var service = new DepartmentService(repo.Object);
        var error = Assert.Throws<InvalidOperationException>(() => service.All());
        Assert.Equal("Simulated repository failure", error.Message);
    }
}
