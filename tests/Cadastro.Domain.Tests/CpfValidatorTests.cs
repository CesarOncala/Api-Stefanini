using Cadastro.Domain.PessoaAggregate;

namespace Cadastro.Domain.Tests;

public sealed class CpfValidatorTests
{
    [Theory]
    [InlineData("52998224725")]
    [InlineData("529.982.247-25")]
    [InlineData("111.444.777-35")]
    [InlineData(" 11144477735 ")]
    public void IsValid_accepts_cpfs_with_correct_check_digits(string cpf) =>
        CpfValidator.IsValid(cpf).ShouldBeTrue();

    [Theory]
    [InlineData("52998224724")] // wrong second check digit
    [InlineData("52998224715")] // wrong first check digit
    [InlineData("5299822472")] // too short
    [InlineData("529982247250")] // too long
    [InlineData("5299822472a")] // not a digit: used to throw FormatException
    [InlineData("529 982 247 25")]
    public void IsValid_rejects_malformed_or_wrong_cpfs(string cpf) =>
        CpfValidator.IsValid(cpf).ShouldBeFalse();

    [Theory]
    [InlineData("00000000000")]
    [InlineData("11111111111")]
    [InlineData("999.999.999-99")]
    public void IsValid_rejects_repeated_digit_sequences_even_though_their_checksum_matches(string cpf) =>
        CpfValidator.IsValid(cpf).ShouldBeFalse();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void IsValid_rejects_empty_values(string? cpf) =>
        CpfValidator.IsValid(cpf).ShouldBeFalse();

    [Fact]
    public void Normalize_removes_punctuation_and_surrounding_spaces() =>
        CpfValidator.Normalize(" 529.982.247-25 ").ShouldBe("52998224725");
}
