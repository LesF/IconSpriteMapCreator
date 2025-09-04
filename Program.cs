using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SpriteMapCreator
{
    internal class Program
    {
        /// <summary>
        /// Where to retrieve individual icon images from
        /// </summary>
        static string iconBasePath = "d:\\Projects\\Misc\\IconSpriteMapCreator\\Sources\\Icons";

        /// <summary>
        /// File to write the combined images to
        /// </summary>
        static string iconImagePath = "d:\\Projects\\Misc\\IconSpriteMapCreator\\Generated\\TreeIconPack.png";

        /// <summary>
        /// Icon name list, txt file?
        /// </summary>
        static string iconNameList = "d:\\Projects\\Misc\\IconSpriteMapCreator\\Sources\\TreeIcons.txt";

        /// <summary>
        /// File to write the JSON dictionary, which maps original icon file names to the CSS icon names.
        /// The dictionary will allow a web page to look up the CSS icon name for a given original file name,
        /// or determine that the original image should be used if not found in the dictionary.
        /// </summary>
        static string iconDictionary = "d:\\Projects\\Misc\\IconSpriteMapCreator\\Generated\\TreeIcons.json";

        /// <summary>
        /// File to write a CSS definition of the icon names.  The original file names are used,
        /// with the .png suffix removed, and the prefix 'icon-' added to them, then switched
        /// to lowercase.
        /// </summary>
        static string iconCSS = "d:\\Projects\\Misc\\IconSpriteMapCreator\\Generated\\TreeIcons.css";

        /// <summary>
        /// Utility to retrieve a named list if icon images and combine them into
        /// one file, as a horizontal strip, while creating a matching CSS definition
        /// for displaying each icon by name, as well as a JSON dictionary which maps
        /// original file names to the CSS icon names.
        /// </summary>
        /// <param name="args">An array of command-line arguments passed to the application.</param>
        static void Main(string[] args)
        {
            DirectoryInfo dirInfo = new DirectoryInfo(iconBasePath);
            if (!dirInfo.Exists)
            {
                Console.WriteLine("Icon base path " + iconBasePath + " does not exist");
                return;
            }
            List<string> iconList = GetIconList();
            if (iconList.Count == 0)
            {
                Console.WriteLine("No icon names found in " + iconBasePath);
                return;
            }
            /* A perfect first debug session!
             * TODO : Complete the CSS definition file, ready for use in a web page.
             */

            // Create a mapping of original file names to CSS icon names
            List<string> missingIcons = new List<string>();
            Dictionary<string, string> iconMap = new Dictionary<string, string>();
            IconImageCombiner combiner = new IconImageCombiner();
            foreach(string iconFile in iconList)
            {
                string iconPath = Path.Combine(iconBasePath, iconFile);
                if (File.Exists(iconPath))
                {
                    string cssIconName = GetCssName(iconFile);
                    int idx = combiner.Add(iconPath, cssIconName);
                    if (idx < 0)
                    {
                        Console.WriteLine("Failed to add " + iconPath);
                    }
                    else
                    {
                        Console.WriteLine("Added " + iconPath + " as " + cssIconName + " at index " + idx);
                        iconMap[iconFile] = cssIconName;
                    }
                }
                else
                {
                    Console.WriteLine("Icon file " + iconPath + " not found");
                    missingIcons.Add(iconFile);
                }
            }

            // Write out the missing icons to a file
            if (missingIcons.Count > 0)
            {
                string missingFile = Path.Combine(Path.GetDirectoryName(iconNameList), "MissingIcons.txt");
                File.WriteAllLines(missingFile, missingIcons);
                Console.WriteLine("Wrote " + missingIcons.Count + " missing icon names to " + missingFile);
            }
            // Save the combined image and CSS definition
            Console.WriteLine("Saving combined image to " + iconImagePath);
            combiner.Save(iconImagePath, iconCSS);
            // Save the JSON dictionary
            Console.WriteLine("Saving icon dictionary to " + iconDictionary);
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("{");
            int count = 0;
            foreach(var kvp in iconMap)
            {
                sb.Append("  \"");
                sb.Append(kvp.Key.Replace("\\", "/")); // Use forward slashes in JSON
                sb.Append("\": \"");
                sb.Append(kvp.Value);
                sb.Append("\"");
                count++;
                if (count < iconMap.Count)
                    sb.Append(",");
                sb.AppendLine();
            }
            sb.AppendLine("}");
            File.WriteAllText(iconDictionary, sb.ToString());
            Console.WriteLine("Wrote " + iconMap.Count + " icon mappings to " + iconDictionary);
            Console.WriteLine("Done");
        }

        /// <summary>
        /// Expect user to provide a text file with a list of icon file names, one per line.
        /// </summary>
        /// <returns></returns>
        static List<string> GetIconList()
        {
            var list = new List<string>();
            // Read the file names from iconNameList.  Lets assume its a single file name per line.
            FileInfo fileInfo = new FileInfo(iconNameList);
            if (fileInfo.Exists)
            {
                using (var reader = fileInfo.OpenText())
                {
                    // Read each line, trim it, and if not empty, add to list
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine().Trim();
                        if (line.Length > 0)
                            list.Add(line);
                    }
                }
                Console.WriteLine("Read " + list.Count + " icon names from " + iconNameList);
            }
            else
            {
                Console.WriteLine(iconNameList + " not found");
            }
            return list;
        }

        static string GetCssName(string fileName)
        {
            string cssIconName = "";
            /* fileName may be a file in iconBasePath, or a file in a subdirectory of that location.
             * If in a subdirectory, the subdirectory name should be retained as part of the icon name,
             * with the separator (forward slash or backslash) replaced with an underscore.
             * We will drop the suffix from the filename, then prefix with 'icon-' to get the final CSS icon name.
             * 
             * Example names:
             * _StopWatch.png, Assessment.png, Customer/ClinicianTransfer.png, Groups/_scroll4.png, Groups/PageYellow.png
             * 
             * Note that some filenames also start with an underscore, so 'Groups/_scroll4.png' will become 'icon-groups__scroll4'
             */
            int idx = fileName.IndexOf('.');
            if (idx > 0)
                fileName = fileName.Substring(0, idx);
            cssIconName = fileName.Replace("\\", "_").Replace("/","_").Trim();
            return "icon-" + cssIconName.ToLower();
        }

    }
}
