using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Frontend;

public class ConfirmModalTests
{
    private readonly string _componentPath;
    private readonly string _content;

    public ConfirmModalTests()
    {
        var srcRoot = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..",
                "frontend", "src"));
        _componentPath = Path.Combine(srcRoot, "lib", "components", "admin",
            "ConfirmModal.svelte");
        _content = File.Exists(_componentPath) ? File.ReadAllText(_componentPath) : string.Empty;
    }

    [Fact]
    public void ConfirmModal_FileExists()
    {
        File.Exists(_componentPath).Should().BeTrue(
            because: "ConfirmModal.svelte must exist in lib/components/admin/");
    }

    [Fact]
    public void ConfirmModal_UsesRunesMode()
    {
        _content.Should().Contain("runes={true}",
            because: "Component must use Svelte 5 runes mode");
    }

    [Fact]
    public void ConfirmModal_HasTitleProp()
    {
        _content.Should().Contain("title",
            because: "title prop is required per PRD §6.7");
    }

    [Fact]
    public void ConfirmModal_HasMessageProp()
    {
        _content.Should().Contain("message",
            because: "message prop is required per PRD §6.7");
    }

    [Fact]
    public void ConfirmModal_HasVariantProp()
    {
        _content.Should().Contain("variant",
            because: "variant prop must support danger|warning per PRD §6.7");
    }

    [Fact]
    public void ConfirmModal_HasOnconfirmCallback()
    {
        _content.Should().Contain("onconfirm",
            because: "onconfirm callback fires AFTER user clicks confirm — no fetch until then");
    }

    [Fact]
    public void ConfirmModal_HasOncancelCallback()
    {
        _content.Should().Contain("oncancel",
            because: "oncancel callback required to close the modal");
    }

    [Fact]
    public void ConfirmModal_HasRoleDialog()
    {
        _content.Should().Contain("role=\"dialog\"",
            because: "ARIA role=dialog required for screen reader accessibility");
    }

    [Fact]
    public void ConfirmModal_HasAriaModal()
    {
        _content.Should().Contain("aria-modal=\"true\"",
            because: "aria-modal traps screen reader focus inside the dialog");
    }

    [Fact]
    public void ConfirmModal_HandlesEscapeKey()
    {
        _content.Should().Contain("Escape",
            because: "Pressing Escape must cancel the modal per PRD §6.7");
    }

    [Fact]
    public void ConfirmModal_IsFixedOverlay()
    {
        _content.Should().Contain("position: fixed",
            because: "Overlay must cover the full viewport");
    }

    [Fact]
    public void ConfirmModal_UsesPfcRedForDanger()
    {
        _content.Should().Contain("var(--pfc-red",
            because: "Danger variant must use brand token, not a hardcoded hex");
    }
}
