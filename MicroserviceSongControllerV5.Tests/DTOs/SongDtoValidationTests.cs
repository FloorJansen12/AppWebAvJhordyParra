using System.ComponentModel.DataAnnotations;
using MicroserviceSongControllerV5.DTOs;

namespace MicroserviceSongControllerV5.Tests.DTOs;

/// <summary>
/// Pruebas de las reglas de validación declaradas en los DTOs de entrada.
/// </summary>
public sealed class SongDtoValidationTests
{
    private static List<ValidationResult> Validate(object instance)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(instance, new ValidationContext(instance), results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void SongCreateDto_WithValidValues_IsValid()
    {
        var dto = new SongCreateDto
        {
            SongName = "Example Song",
            SongPath = "C:/Music/example.mp3",
            Plays = 0
        };

        Assert.Empty(Validate(dto));
    }

    [Fact]
    public void SongCreateDto_WithoutOptionalPlays_IsValid()
    {
        var dto = new SongCreateDto
        {
            SongName = "Example Song",
            SongPath = "C:/Music/example.mp3",
            Plays = null
        };

        Assert.Empty(Validate(dto));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SongCreateDto_WithBlankSongName_IsInvalid(string songName)
    {
        var dto = new SongCreateDto
        {
            SongName = songName,
            SongPath = "C:/Music/example.mp3"
        };

        var errors = Validate(dto);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(SongCreateDto.SongName)));
    }

    [Fact]
    public void SongCreateDto_WithTooLongSongName_IsInvalid()
    {
        var dto = new SongCreateDto
        {
            SongName = new string('a', 51),
            SongPath = "C:/Music/example.mp3"
        };

        var errors = Validate(dto);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(SongCreateDto.SongName)));
    }

    [Fact]
    public void SongCreateDto_WithTooLongSongPath_IsInvalid()
    {
        var dto = new SongCreateDto
        {
            SongName = "Example Song",
            SongPath = new string('a', 256)
        };

        var errors = Validate(dto);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(SongCreateDto.SongPath)));
    }

    [Fact]
    public void SongCreateDto_WithNegativePlays_IsInvalid()
    {
        var dto = new SongCreateDto
        {
            SongName = "Example Song",
            SongPath = "C:/Music/example.mp3",
            Plays = -1
        };

        var errors = Validate(dto);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(SongCreateDto.Plays)));
    }

    [Fact]
    public void SongUpdateDto_WithValidValues_IsValid()
    {
        var dto = new SongUpdateDto
        {
            SongName = "Updated Song",
            SongPath = "C:/Music/updated.mp3",
            Plays = 12
        };

        Assert.Empty(Validate(dto));
    }

    [Fact]
    public void SongUpdateDto_WithBlankSongPath_IsInvalid()
    {
        var dto = new SongUpdateDto
        {
            SongName = "Updated Song",
            SongPath = " "
        };

        var errors = Validate(dto);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(SongUpdateDto.SongPath)));
    }
}
