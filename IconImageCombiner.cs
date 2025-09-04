using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;

namespace SpriteMapCreator
{
    /// <summary>
    /// IconImageCombiner - Utility to create a png image file, with an Add method
    /// which adds an icon image to the combined image, as a horizontal strip,
    /// while creating a matching CSS definition
    /// </summary>
    internal class IconImageCombiner
    {
        private const int IconWidth = 20;   // Icons are 16x16 pixels, we will add 4 pixels of padding to the right
        private const int IconHeight = 16;

        private Bitmap combinedImage;
        private List<string> cssDefinitions;

        public IconImageCombiner()
        {
            // Start with a single blank icon (transparent)
            combinedImage = new Bitmap(IconWidth, IconHeight, PixelFormat.Format32bppArgb);
            cssDefinitions = new List<string>() { ".icon-blank { width: 20px; height: 20px; background-position: 0px 0px; }" };
        }

        public int Add(string iconFilePath, string iconName)
        {
            Bitmap iconImage;
            try
            {
                iconImage = new Bitmap(iconFilePath); // Loads with transparency
            }
            catch
            {
                return -1;
            }
            // TODO check the icon is 16x16 pixels, and add 4 pixels of padding to the right
            if (iconImage.Width != IconWidth - 4 || iconImage.Height != IconHeight)
            {
                iconImage.Dispose();
                return -1;
            }

            int iconIndex = cssDefinitions.Count;
            int newWidth = combinedImage.Width + IconWidth;
            int height = IconHeight;

            // Create a new bitmap with space for the new icon
            Bitmap newCombined = new Bitmap(newWidth, height, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(newCombined))
            {
                g.Clear(Color.Transparent);
                g.DrawImage(combinedImage, 0, 0);
                // Draw the icon at the start of its 20-pixel slot, leaving 4 pixels padding to the right
                g.DrawImage(iconImage, new Rectangle(combinedImage.Width, 0, 16, 16));
                // The remaining 4 pixels (from combinedImage.Width + 16 to combinedImage.Width + 19) remain transparent
            }

            combinedImage.Dispose();
            combinedImage = newCombined;
            iconImage.Dispose();

            string cssDefinition = $".icon-{iconName.ToLower()} {{ width: {IconWidth}px; height: {IconHeight}px; background-position: {-iconIndex * IconWidth}px 0px; }}";
            cssDefinitions.Add(cssDefinition);
            return iconIndex;
        }

        public void Save(string combinedImagePath, string cssFilePath)
        {
            combinedImage.Save(combinedImagePath, ImageFormat.Png); // Preserves transparency
            System.IO.File.WriteAllLines(cssFilePath, cssDefinitions);
        }
    }
}
