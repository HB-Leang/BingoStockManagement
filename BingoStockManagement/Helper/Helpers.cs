using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BingoStockManagement.Helper;

public class Helpers
{

    public static Image ByteArrayToImage(byte[] bytes)
    {
        if (bytes == null || bytes.Length == 0) return null;

        try
        {
            using (var ms = new MemoryStream(bytes))
            {
                using (var image = Image.FromStream(ms, true)) // Dispose original
                {
                    return new Bitmap(image); // Independent copy
                } 
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Invalid image data: {ex.Message}");
            return null;
        }
        catch (OutOfMemoryException ex)
        {
            Console.WriteLine($"Insufficient memory to load image: {ex.Message}");
            return null;
        }
    }

    public static byte[]? ImageToByteArray(Image? img)
    {
        if (img == null) return null;
        using (var ms = new MemoryStream())
        {
            img.Save(ms, ImageFormat.Png);
            return ms.ToArray();
        }
    }

    public static void LoadImageToPictureBox(byte[]? imageBytes, PictureBox pictureBox)
    {
        if (pictureBox == null) return;

        // Dispose of the existing image to free memory
        if (pictureBox.Image != null)
        {
            pictureBox.Image.Dispose();
            pictureBox.Image = null;
        }

        // Convert byte array to image
        Image newImage = ByteArrayToImage(imageBytes);
        if (newImage != null)
        {
            pictureBox.Image = newImage;
        }
        else
        {
            pictureBox.Image = null; // Ensure PictureBox is cleared on failure
        }
    }
}
