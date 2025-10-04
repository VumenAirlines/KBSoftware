using KBSoftware.Models.Enums;

namespace KBSoftware.Models;

public record KeyOption(KeyType KeyType, string Description, int Value, MouseType? MouseType = null, int? SpecialKeyCode = null, string? Label = null );
