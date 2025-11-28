using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public static class Constants
    {
        public enum ImageExtensions
        {
            Jpg,
            Jpeg,
            Png
        }
        public static readonly string[] EXTENSION_FILE_ZIP = new string[] { ".rar", ".zip" };

        public static readonly string[] EXTENSION_FILE_DOCUMENTS = new string[] { ".docx", ".pdf", ".xls", ".xlsx", ".doc" };

        public static readonly string[] EXTENSION_FILE_IMAGES = new string[] { ".png", ".jpeg", ".jpg", ".bmp", ".gif", ".webp", ".svg" };

        public static readonly string[] EXTENSION_FILE_IMAGES_AVATAR = new string[] { ".png", ".jpeg", ".jpg"};

        public static readonly string[] EXTENSION_FILE_SOUNDS = new string[] { ".mp3", ".wav", ".flac", ".aac", ".ogg", ".wma", ".aiff", ".m4a", ".opus" };

        public static readonly string[] EXTENSION_FILE_3DS = new string[] { ".stl", ".obj", ".fbx", ".gltf", ".glb" };

        public static readonly string[] EXTENSION_FILE_VIDEOS = new string[] { ".m4a", ".mp4", ".avi", ".mkv", ".mov", ".wmv", ".flv", ".webm" };

        public static readonly int[] NUMBERS = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        public static readonly string[] WORDS = new string[] { "q", "w", "e", "r", "t", "y", "u", "i", "o", "p", "a", "s", "d", "f", "g", "h", "j", "k", "l", "z", "x", "c", "v", "b", "n", "m" };

        public static readonly string[] SPECIAL_CHARACTER_PASSWORDS = new string[] { "!", "@", "#", "$", "%", "^", "&", "*", "+" };

        public enum WEEKDAYS
        {
            MONDAY = 1,
            THUESDAY = 2,
            WEDNESDAY = 3,
            THURSDAY = 4,
            FRIDAY = 5,
            SATURDAY = 6,
            SUNDAY = 7
        }
    }
}
