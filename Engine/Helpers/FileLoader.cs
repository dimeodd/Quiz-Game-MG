using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Helpers
{
    public class FileLoader
    {
        private Assembly _assembly;
        private string _assemblyName;

        public FileLoader()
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
