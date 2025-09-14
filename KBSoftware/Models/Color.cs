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
        
        public bool Equals(Color other) =>
            Red == other.Red && Green == other.Green && Blue == other.Blue && Alpha == other.Alpha;
        public override bool Equals(object? obj) => obj is Color other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Red, Green, Blue, Alpha);
        public static bool operator ==(Color left, Color right) => left.Equals(right);
    
        public static bool operator !=(Color left, Color right) =>!(left == right);
    
}