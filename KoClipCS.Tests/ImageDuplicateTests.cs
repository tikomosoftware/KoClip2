using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Runtime.CompilerServices;
using KoClipCS;

public class ImageDuplicateTests
{
    [Fact]
    public void SameSizedPngsWithSameEncodedLengthButDifferentPixelsHaveDifferentHashes()
    {
        using var first = new Bitmap(16, 16);
        using var second = new Bitmap(16, 16);
        var lengths = new Dictionary<long, Color>();
        Color firstColor = Color.Empty, secondColor = Color.Empty;
        for (int i = 0; i < 256; i++)
        {
            var color = Color.FromArgb(i, 255 - i, i / 2);
            using var candidate = new Bitmap(16, 16);
            using (var graphics = Graphics.FromImage(candidate)) graphics.Clear(color);
            using var encoded = new MemoryStream();
            candidate.Save(encoded, ImageFormat.Png);
            if (lengths.TryGetValue(encoded.Length, out firstColor)) { secondColor = color; break; }
            lengths[encoded.Length] = color;
        }
        Assert.False(secondColor.IsEmpty);
        using (var graphics = Graphics.FromImage(first)) graphics.Clear(firstColor);
        using (var graphics = Graphics.FromImage(second)) graphics.Clear(secondColor);
        using var a = new MemoryStream();
        using var b = new MemoryStream();
        first.Save(a, ImageFormat.Png);
        second.Save(b, ImageFormat.Png);
        Assert.Equal(a.Length, b.Length);
        var method = typeof(MainForm).GetMethod("GetImageHash", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var form = (MainForm)RuntimeHelpers.GetUninitializedObject(typeof(MainForm));
        Assert.NotEqual(method.Invoke(form, new object[] { first }), method.Invoke(form, new object[] { second }));
        Assert.Equal(method.Invoke(form, new object[] { first }), method.Invoke(form, new object[] { first }));
    }
}
