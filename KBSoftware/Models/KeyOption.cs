using KBSoftware.Models.Enums;

namespace KBSoftware.Models;

public record KeyOption(KeyType KeyType, string KeyName, int Value, MouseType? MouseType = null, int? SpecialKeyCode = null );
