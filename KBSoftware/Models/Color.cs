namespace KBSoftware.Models;

public readonly struct Color
{
        public byte Red { get; }
        public byte Green { get; }
        public byte Blue { get; }
        public byte Alpha { get; }
   
        public Color(int red, int green, int blue, int alpha = 255)
        { 
            Red = Convert.ToByte(red);
            Green = Convert.ToByte(green);
            Blue = Convert.ToByte(blue);
            Alpha = Convert.ToByte(alpha);
       }
        public Color(byte red, byte green, byte blue, byte alpha = 255)
        {
            Red = red;
            Green = green;
            Blue = blue;
            Alpha = alpha;
        }
        public Color(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex))
                throw new ArgumentException("Hex string cannot be null or empty", nameof(hex));

            hex = hex.TrimStart('#');

            if (hex.Length != 6 && hex.Length != 8)
                throw new ArgumentException("Hex string must be 6 (RGB) or 8 (RGBA) characters long", nameof(hex));

            Red = Convert.ToByte(hex[..2], 16);
            Green = Convert.ToByte(hex.Substring(2, 2), 16);
            Blue = Convert.ToByte(hex.Substring(4, 2), 16);

            Alpha = hex.Length == 8 ? Convert.ToByte(hex.Substring(6, 2), 16) : (byte)255;
        }
        public string ToHex()
        {
            return $"#{Red:X2}{Green:X2}{Blue:X2}";
        }
        
        public bool Equals(Color other) =>
            Red == other.Red && Green == other.Green && Blue == other.Blue && Alpha == other.Alpha;
        
        public override bool Equals(object? obj) => obj is Color other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Red, Green, Blue, Alpha);
        public static bool operator ==(Color left, Color right) => left.Equals(right);
    
        public static bool operator !=(Color left, Color right) =>!(left == right);
    
}