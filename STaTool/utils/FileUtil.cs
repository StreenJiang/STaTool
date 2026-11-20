using log4net;
using Newtonsoft.Json;
using System.Drawing.Imaging;

namespace STaTool.utils {
    public static class FileUtil {
        private static ILog log = LogManager.GetLogger(typeof(FileUtil));
        private static string basePath = AppDomain.CurrentDomain.BaseDirectory;
        private static string CONFIG_FILE_PATH = Path.Combine(basePath, "config.json");
        private static string IMAGE_DIRECTORY = Path.Combine(basePath, "Button Images");

        public static void SaveConfig(Config config) {
            try {
                string configJson = JsonConvert.SerializeObject(config);
                File.WriteAllText(CONFIG_FILE_PATH, configJson);
            } catch (Exception ex) {
                log.Error($"保存配置失败: {ex.Message}", ex);
            }
        }

        public static bool ImageExists(string imageName) {
            if (Directory.Exists(IMAGE_DIRECTORY)) {
                string filePath = Path.Combine(IMAGE_DIRECTORY, $"{imageName}.png");
                return File.Exists(filePath);
            }

            return false;
        }

        public static void SaveImage(Image image, string imageName) {
            if (!Directory.Exists(IMAGE_DIRECTORY)) {
                Directory.CreateDirectory(IMAGE_DIRECTORY);
            }

            string filePath = Path.Combine(IMAGE_DIRECTORY, $"{imageName}.png");
            image.Save(filePath, ImageFormat.Png);
        }

        public static void DeleteImage(string imageName) {
            string filePath = Path.Combine(IMAGE_DIRECTORY, $"{imageName}.png");

            if (File.Exists(filePath)) {
                File.Delete(filePath);
            }
        }

        public static string GetImagePath(string imageName) {
            return Path.Combine(IMAGE_DIRECTORY, $"{imageName}.png");
        }

        public static string GetImageDirectory() {
            return IMAGE_DIRECTORY;
        }

        public static Config LoadConfig() {
            try {
                if (!File.Exists(CONFIG_FILE_PATH)) {
                    return new Config();
                }

                string configJson = File.ReadAllText(CONFIG_FILE_PATH);
                return JsonConvert.DeserializeObject<Config>(configJson) ?? new Config();
            } catch (Exception ex) {
                // 配置文件损坏或被占用时退回默认配置，避免启动即崩溃
                log.Error($"读取配置失败，使用默认配置: {ex.Message}", ex);
                return new Config();
            }
        }

        public static bool IsPathValid(string path) {
            bool isValid;
            try {
                if (string.IsNullOrWhiteSpace(path)) {
                    isValid = false;
                }

                Path.GetFullPath(path);
                string? root = Path.GetPathRoot(path);
                isValid = string.IsNullOrEmpty(root?.Trim(new char[] { '\\', '/' })) == false;

                if (!Directory.Exists(path)) {
                    Directory.CreateDirectory(path);
                }
            } catch (Exception) {
                isValid = false;
            }

            return isValid;
        }

        /// <summary>
        /// Checks if the specified file is currently locked by another process.
        /// </summary>
        /// <param name="filePath">The full path to the file.</param>
        /// <returns>True if the file is locked; otherwise, false.</returns>
        public static bool IsFileLocked(string filePath) {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentNullException(nameof(filePath));
            if (!File.Exists(filePath))
                return false;

            try {
                // Attempt to open the file in exclusive mode
                using FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);

                // If successful, the file is not locked
                return false;
            } catch (IOException) {
                // If an IOException occurs, the file is likely locked by another process
                return true;
            } catch (Exception ex) {
                // Log any unexpected exceptions
                log.Error("Unexpected error while checking file lock: ", ex);
                throw;
            }
        }

        public static string Year() => DateTime.Now.ToString("yyyy");

        public static string Month() => DateTime.Now.ToString("MM");

        public static string Day() => DateTime.Now.ToString("dd");

        public static void CheckAndCreateFolder(string path) {
            if (!Directory.Exists(path)) {
                Directory.CreateDirectory(path);
            }
        }
    }
}