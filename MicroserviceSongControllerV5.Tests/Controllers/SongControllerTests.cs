using MicroserviceSongControllerV5.Controllers;
using MicroserviceSongControllerV5.DTOs;
using MicroserviceSongControllerV5.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace MicroserviceSongControllerV5.Tests.Controllers;

/// <summary>
/// Pruebas unitarias de <see cref="SongController"/> con <see cref="ISongService"/> simulado con Moq.
/// </summary>
public sealed class SongControllerTests
{
    private readonly Mock<ISongService> _songServiceMock = new(MockBehavior.Strict);

    private SongController CreateController()
    {
        var controller = new SongController(_songServiceMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };

        return controller;
    }

    private static SongResponseDto SampleSong(int id = 1) =>
        new()
        {
            IdSong = id,
            SongName = "Adventure",
            SongPath = "C:/Music/adventure.mp3",
            Plays = 5
        };

    [Fact]
    public async Task GetAll_ReturnsOkWithServiceResult()
    {
        var songs = new List<SongResponseDto> { SampleSong(1), SampleSong(2) };
        _songServiceMock
            .Setup(service => service.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(songs);
        var controller = CreateController();

        var result = await controller.GetAll(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(songs, okResult.Value);
        _songServiceMock.Verify(service => service.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetById_WhenExists_ReturnsOkWithSong()
    {
        var song = SampleSong(5);
        _songServiceMock
            .Setup(service => service.GetByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(song);
        var controller = CreateController();

        var result = await controller.GetById(5, CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(song, okResult.Value);
    }

    [Fact]
    public async Task GetById_WhenMissing_ReturnsNotFoundProblemDetails()
    {
        _songServiceMock
            .Setup(service => service.GetByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((SongResponseDto?)null);
        var controller = CreateController();

        var result = await controller.GetById(999, CancellationToken.None);

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        var problem = Assert.IsType<ProblemDetails>(notFoundResult.Value);
        Assert.Equal(StatusCodes.Status404NotFound, problem.Status);
        Assert.Contains("999", problem.Detail, StringComparison.Ordinal);
        Assert.True(problem.Extensions.ContainsKey("traceId"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetById_WithNonPositiveId_ReturnsBadRequestWithoutCallingService(int id)
    {
        var controller = CreateController();

        var result = await controller.GetById(id, CancellationToken.None);

        var objectResult = Assert.IsAssignableFrom<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
        var problem = Assert.IsType<ValidationProblemDetails>(objectResult.Value);
        Assert.True(problem.Errors.ContainsKey("id"));
        _songServiceMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Create_WithValidDto_ReturnsCreatedAtAction()
    {
        var request = new SongCreateDto
        {
            SongName = "New Song",
            SongPath = "C:/Music/new-song.mp3",
            Plays = 0
        };
        var created = SampleSong(13);
        _songServiceMock
            .Setup(service => service.CreateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);
        var controller = CreateController();

        var result = await controller.Create(request, CancellationToken.None);

        var createdAtResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(SongController.GetById), createdAtResult.ActionName);
        Assert.Equal(13, createdAtResult.RouteValues?["id"]);
        Assert.Same(created, createdAtResult.Value);
        _songServiceMock.Verify(service => service.CreateAsync(request, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_WhenExists_ReturnsOkWithUpdatedSong()
    {
        var request = new SongUpdateDto
        {
            SongName = "Updated",
            SongPath = "C:/Music/updated.mp3",
            Plays = 10
        };
        var updated = new SongResponseDto
        {
            IdSong = 3,
            SongName = request.SongName,
            SongPath = request.SongPath,
            Plays = request.Plays
        };
        _songServiceMock
            .Setup(service => service.UpdateAsync(3, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(updated);
        var controller = CreateController();

        var result = await controller.Update(3, request, CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(updated, okResult.Value);
    }

    [Fact]
    public async Task Update_WhenMissing_ReturnsNotFoundProblemDetails()
    {
        var request = new SongUpdateDto
        {
            SongName = "Updated",
            SongPath = "C:/Music/updated.mp3",
            Plays = 10
        };
        _songServiceMock
            .Setup(service => service.UpdateAsync(999, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync((SongResponseDto?)null);
        var controller = CreateController();

        var result = await controller.Update(999, request, CancellationToken.None);

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        var problem = Assert.IsType<ProblemDetails>(notFoundResult.Value);
        Assert.Equal(StatusCodes.Status404NotFound, problem.Status);
        Assert.Contains("999", problem.Detail, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Update_WithNonPositiveId_ReturnsBadRequestWithoutCallingService()
    {
        var request = new SongUpdateDto
        {
            SongName = "Updated",
            SongPath = "C:/Music/updated.mp3"
        };
        var controller = CreateController();

        var result = await controller.Update(0, request, CancellationToken.None);

        var objectResult = Assert.IsAssignableFrom<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
        Assert.IsType<ValidationProblemDetails>(objectResult.Value);
        _songServiceMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Delete_WhenExists_ReturnsNoContent()
    {
        _songServiceMock
            .Setup(service => service.DeleteAsync(4, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var controller = CreateController();

        var result = await controller.Delete(4, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        _songServiceMock.Verify(service => service.DeleteAsync(4, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_WhenMissing_ReturnsNotFoundProblemDetails()
    {
        _songServiceMock
            .Setup(service => service.DeleteAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        var controller = CreateController();

        var result = await controller.Delete(999, CancellationToken.None);

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        var problem = Assert.IsType<ProblemDetails>(notFoundResult.Value);
        Assert.Equal(StatusCodes.Status404NotFound, problem.Status);
    }

    [Fact]
    public async Task Delete_WithNonPositiveId_ReturnsBadRequestWithoutCallingService()
    {
        var controller = CreateController();

        var result = await controller.Delete(-5, CancellationToken.None);

        var objectResult = Assert.IsAssignableFrom<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
        Assert.IsType<ValidationProblemDetails>(objectResult.Value);
        _songServiceMock.VerifyNoOtherCalls();
    }
}
