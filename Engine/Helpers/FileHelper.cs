using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Helpers
{
    public class FileHelper
    {
        private Assembly _assembly;
        private string _assemblyName;

        public string AppDataFolder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), _assemblyName);

        public FileHelper()
        {
            _assembly = Assembly.GetExecutingAssembly();
            _assemblyName = _assembly.GetName().Name;
        }

        public string LoadEmbeddedText(string filePath)
        {
            var fileName = $"{_assemblyName}.{filePath}";

            var text = string.Empty;
            using (var stream = _assembly.GetManifestResourceStream(fileName))
            using (var reader = new StreamReader(stream))
            {
                text = reader.ReadToEnd();
            }

            return text;
        }
    }
}
